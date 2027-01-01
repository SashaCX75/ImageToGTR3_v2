using ImageMagick;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using ZeppOS_Converter_VB_;

namespace ImageToZeppOS
{
    /// <summary>Конвертирование одного файла. Не обращается к форме, поэтому может работать в фоновом потоке.
    /// Для каждого файла нужен свой экземпляр</summary>
    class ImageConverter
    {
        // ZeppOS_Converter(VB) хранит данные в общем модуле, одновременно работать с ним может только один поток
        private static readonly object _externalConverterLock = new object();

        private readonly ConversionSettings _settings;
        private readonly Action<ConversionError> _reportError;
        private readonly Func<string, bool> _askSaveImage;
        private string _sourceFile;

        /// <param name="settings">Параметры конвертирования</param>
        /// <param name="reportError">Вызывается при ошибке конвертирования</param>
        /// <param name="askSaveImage">Спрашивает, сохранять ли файл неизвестного формата (передается имя файла)</param>
        public ImageConverter(ConversionSettings settings, Action<ConversionError> reportError, Func<string, bool> askSaveImage)
        {
            _settings = settings;
            _reportError = reportError;
            _askSaveImage = askSaveImage;
        }

        private void ReportError(string text, Exception exception)
        {
            _reportError(new ConversionError(_sourceFile, text, exception));
        }

        private bool AskSaveImage()
        {
            return _askSaveImage(Path.GetFileName(_sourceFile));
        }

        #region Из циферблата в Png

        /// <summary>Преобразуем изображение из циферблата в Png</summary>
        /// <returns>Папка с результатом или пустая строка</returns>
        public string ImageAutoDetectReadFormat(string fileNameFull)
        {
            _sourceFile = fileNameFull;
            int fix_color = _settings.FixColor;
            if (!File.Exists(fileNameFull)) return "";
            try
            {
                string targetFolder = Path.GetDirectoryName(fileNameFull);
                string targetFileName = fileNameFull + "_temp";
                if (_settings.NewFolder)
                {
                    targetFolder = Path.Combine(targetFolder, "Png");
                    Directory.CreateDirectory(targetFolder);
                    targetFileName = Path.Combine(targetFolder, Path.GetFileNameWithoutExtension(fileNameFull) + ".png");
                }

                byte[] tga = File.ReadAllBytes(fileNameFull);
                // обычный Png копируется только в новую папку, при замене исходных файлов он остается на месте
                Header header = new Header(tga, AskSaveImage, _settings.NewFolder ? fileNameFull : "", targetFileName);
                int colorMap = header.GetExistsColorMap();
                int imageType = header.GetImageType();

                bool result = false;
                if (_settings.ExternalConverter && fix_color == 1) result = ExternalConvert(fileNameFull, targetFileName);
                else if (colorMap == 1 && (imageType == 1 || imageType == 9))
                {
                    TgaToPng(tga, header, targetFileName, fix_color);
                    result = true;
                }
                else if (colorMap == 0 && imageType == 2)
                {
                    if (header.GetBitsPerPixel() != 32 && fix_color == 1) result = ExternalConvert(fileNameFull, targetFileName);
                    else
                    {
                        TgaARGBToPng(tga, header, targetFileName);
                        result = true;
                    }
                }
                if (!result) return "";

                if (!_settings.NewFolder)
                {
                    File.Delete(fileNameFull);
                    File.Move(targetFileName, fileNameFull);
                }
                return targetFolder;
            }
            catch (Exception exp) when (!(exp is OperationCanceledException))
            {
                ReportError("Не верный формат исходного файла", exp);
            }
            return "";
        }

        private static bool ExternalConvert(string sourceFile, string targetFile)
        {
            lock (_externalConverterLock)
            {
                ZeppOSConverter_VB myLibrary = new ZeppOSConverter_VB();
                return myLibrary.MyMethod(sourceFile, targetFile);
            }
        }

        /// <summary>Читает Tga и обрезает до реальной ширины, записанной в описании</summary>
        private static MagickImage ReadTga(byte[] tga, Header header)
        {
            int realWidth = new ImageDescription(tga, header.GetImageIDLength()).GetRealWidth();
            MagickImage image = new MagickImage(tga, MagickFormat.Tga);
            if (realWidth <= 0 || realWidth == image.Width) return image;
            using (image)
            {
                return (MagickImage)image.CloneArea((uint)realWidth, image.Height);
            }
        }

        /// <summary>Преобразуем ARGB Tga в Png</summary>
        private static void TgaARGBToPng(byte[] tga, Header header, string targetFile)
        {
            using (MagickImage image = ReadTga(tga, header))
            {
                File.WriteAllBytes(targetFile, image.ToByteArray(MagickFormat.Png32));
            }
        }

        /// <summary>Преобразуем Tga с палитрой в Png</summary>
        private static void TgaToPng(byte[] tga, Header header, string targetFile, int fix_color)
        {
            // палитра переставляется до чтения картинки: замена цветов палитры у готовой MagickImage не меняет ее пиксели
            if (fix_color == 3 && header.GetColorMapCount() == 256) TransposeColorMap(tga, header);

            using (MagickImage image = ReadTga(tga, header))
            using (IMagickImage<ushort> Blue = image.Separate(Channels.Blue).First())
            using (IMagickImage<ushort> Red = image.Separate(Channels.Red).First())
            {
                if (fix_color == 1)
                {
                    image.Composite(Red, CompositeOperator.Replace, Channels.Blue);
                    image.Composite(Blue, CompositeOperator.Replace, Channels.Red);
                }
                if (header.GetColorMapCount() == 0) image.Composite(Red, CompositeOperator.CopyAlpha, Channels.Alpha);
                File.WriteAllBytes(targetFile, image.ToByteArray(MagickFormat.Png32));
            }
        }

        /// <summary>Меняет местами строки и столбцы палитры 16×16 прямо в байтах Tga (для типа 3)</summary>
        private static void TransposeColorMap(byte[] tga, Header header)
        {
            int entrySize = header.GetColorMapEntrySize() / 8;
            int offset = 18 + header.GetImageIDLength();
            byte[] colorMap = new byte[256 * entrySize];
            Array.Copy(tga, offset, colorMap, 0, colorMap.Length);
            for (int index = 0; index < 256; index++)
            {
                int source = index % 16 * 16 + index / 16;
                Array.Copy(colorMap, source * entrySize, tga, offset + index * entrySize, entrySize);
            }
        }

        #endregion

        #region Из Png в формат Zepp OS

        /// <summary>Преобразуем Png в формат Zepp OS</summary>
        /// <returns>Папка с результатом или пустая строка</returns>
        public string ImageAutoDetectBestFormat(string fileNameFull)
        {
            _sourceFile = fileNameFull;
            if (!File.Exists(fileNameFull)) return "";
            MagickImage image = null;
            try
            {
                image = new MagickImage(File.ReadAllBytes(fileNameFull));
                int imageWidth = (int)image.Width;
                if (_settings.FixSize) image = FixImageWidth16(image);

                bool argb = !_settings.OldAlgorithm && (_settings.NewAlgorithm || image.TotalColors >= _settings.ColorCount);
                byte[] result = argb ? PngToTgaARGB(image, imageWidth) : PngToTga(image, imageWidth);
                if (result == null) return "";

                string targetFolder = Path.GetDirectoryName(fileNameFull);
                if (_settings.NewFolder) targetFolder = Path.Combine(targetFolder, "Fix");
                Directory.CreateDirectory(targetFolder);
                File.WriteAllBytes(Path.Combine(targetFolder, Path.GetFileNameWithoutExtension(fileNameFull) + ".png"), result);
                return targetFolder;
            }
            catch (Exception exp) when (!(exp is OperationCanceledException))
            {
                ReportError("Не верный формат исходного файла", exp);
            }
            finally
            {
                image?.Dispose();
            }
            return "";
        }

        /// <summary>Расширяет картинку до ширины, кратной 16</summary>
        private static MagickImage FixImageWidth16(MagickImage image)
        {
            int newWidth = (int)image.Width;
            while (newWidth % 16 != 0) newWidth++;
            if (newWidth == image.Width) return image;

            using (image)
            using (Bitmap bitmap = image.ToBitmap())
            using (Bitmap bitmapNew = new Bitmap(newWidth, (int)image.Height))
            using (MemoryStream stream = new MemoryStream())
            {
                using (Graphics gfx = Graphics.FromImage(bitmapNew))
                {
                    gfx.DrawImage(bitmap, 0, 0, bitmap.Width, bitmap.Height);
                }
                bitmapNew.Save(stream, ImageFormat.Png);
                return new MagickImage(stream.ToArray());
            }
        }

        /// <summary>Png в формат Zepp OS без палитры (ARGB)</summary>
        /// <param name="imageWidth">Ширина исходной картинки (до расширения до кратной 16)</param>
        /// <returns>Содержимое файла или null при ошибке</returns>
        private byte[] PngToTgaARGB(MagickImage image, int imageWidth)
        {
            // у палитрового Png номер цвета считается отдельным каналом: без перевода в обычные цвета
            // непрозрачная картинка запишется с палитрой, а прозрачная не пройдет проверку на 4 канала
            if (image.ClassType != ClassType.Direct) image.ClassType = ClassType.Direct;

            if (image.ChannelCount != 4)
            {
                image.Format = MagickFormat.Png32;
                image.Alpha(AlphaAction.On);
            }
            if (image.ColorSpace != ColorSpace.sRGB || image.ChannelCount != 4)
            {
                ReportError("Изображение не должно быть монохромным и должно быть в формате 32bit", null);
                return null;
            }

            if (_settings.FixColor == 1)
            {
                // Цвет умножается на альфу. Все пиксели читаются и записываются одним массивом:
                // обращение к каждому пикселю отдельно во много раз медленнее
                using (IPixelCollection<ushort> pixels = image.GetPixels())
                {
                    ushort[] values = pixels.GetValues();
                    for (int i = 0; i < values.Length; i += 4)
                    {
                        float scale = (float)values[i + 3] / ushort.MaxValue;
                        values[i] = (ushort)(values[i] * scale);
                        values[i + 1] = (ushort)(values[i + 1] * scale);
                        values[i + 2] = (ushort)(values[i + 2] * scale);
                    }
                    pixels.SetPixels(values);
                }
            }
            return ImageFix_ARGB(image.ToByteArray(MagickFormat.Tga), imageWidth);
        }

        /// <summary>Итоговый файл из Tga без палитры: описание с реальной шириной, без карты цветов</summary>
        private byte[] ImageFix_ARGB(byte[] tga, int imageWidth)
        {
            Header header = new Header(tga, AskSaveImage);
            byte ImageIDLength = header.GetImageIDLength(); // длина описания
            ImageDescription imageDescription = new ImageDescription(tga, ImageIDLength);
            Image_data imageData = new Image_data(tga, 18 + ImageIDLength);

            header.SetImageIDLength(46);
            imageDescription.SetSize(46, imageWidth);
            header.SetColorMapCount(0);
            header.SetColorMapEntrySize(0);

            return header._header.Concat(imageDescription._imageDescription).Concat(imageData._imageData).ToArray();
        }

        /// <summary>Все пиксели картинки построчно, 4 канала по 16 бит</summary>
        private static ushort[] GetPixelsRGBA(MagickImage image)
        {
            using (IPixelCollection<ushort> pixels = image.GetPixels())
            {
                return pixels.ToShortArray(PixelMapping.RGBA);
            }
        }

        /// <summary>Png в формат Zepp OS с палитрой</summary>
        /// <param name="imageWidth">Ширина исходной картинки (до расширения до кратной 16)</param>
        /// <returns>Содержимое файла или null при ошибке</returns>
        private byte[] PngToTga(MagickImage image, int imageWidth)
        {
            int fix_color = _settings.FixColor;
            // копия до перевода в палитру: нужна, если картинка окажется не цветной
            using (MagickImage image_temp = (MagickImage)image.Clone())
            {
                IPixel<ushort> pixel = image.GetPixels().GetPixel(0, 0);
                bool transparent = false;

                // для Riemersma ImageMagick подбирает только палитру, сам дизеринг выполняет класс RiemersmaDither
                bool riemersma = _settings.PaletteDither == PaletteDither.Riemersma;
                ushort[] sourcePixels = riemersma ? GetPixelsRGBA(image) : null;
                image.SetArtifact("dither", _settings.PaletteDither.ToString());
                image.ColorType = ColorType.Palette;
                if (image.ColorSpace != ColorSpace.sRGB)
                {
                    image = image_temp;
                    ushort[] p;
                    int pixel_offset = 256;
                    if (pixel[2] > 256) pixel_offset = -256;
                    if (pixel.Channels == 5) p = new ushort[] { pixel[0], pixel[1], (ushort)(pixel[2] + pixel_offset), pixel[3], pixel[4] };
                    else if (pixel.Channels == 4) p = new ushort[] { pixel[0], pixel[1], (ushort)(pixel[2] + pixel_offset), pixel[3] };
                    else
                    {
                        p = new ushort[] { pixel[0], pixel[1], (ushort)(pixel[2] + pixel_offset) };
                        if (pixel_offset == 256) transparent = true;
                    }
                    image.GetPixels().SetPixel(0, 0, p);

                    if (riemersma) sourcePixels = GetPixelsRGBA(image);
                    image.SetArtifact("dither", _settings.PaletteDither.ToString());
                    image.ColorType = ColorType.Palette;
                    if (image.ColorSpace != ColorSpace.sRGB)
                    {
                        ReportError("Изображение не должно быть монохромным и должно быть в формате 32bit", null);
                        return null;
                    }
                }

                List<Color> colorMapList = new List<Color>();
                for (int i = 0; i < image.ColormapSize; i++)
                {
                    colorMapList.Add(image.GetColormapColor(i).ToColor());
                }
                byte[] indexes = null;
                if (riemersma) indexes = RiemersmaDither.GetIndexes(sourcePixels, (int)image.Width, (int)image.Height, colorMapList);

                while (fix_color == 3 && colorMapList.Count < 256)
                {
                    colorMapList.Add(Color.FromArgb(0, 0, 0, 0));
                }
                if (transparent && colorMapList.Count == 2) // если двухцветное изображение
                {
                    colorMapList[0] = Color.FromArgb(0, colorMapList[0].R, colorMapList[0].G, colorMapList[0].B);
                    colorMapList[1] = Color.FromArgb(0, colorMapList[1].R, colorMapList[1].G, colorMapList[1].B);
                }

                // без этого черно-белая картинка пишется в Tga оттенками серого (тип 3), без карты цветов
                image.Settings.ColorType = ColorType.Palette;
                return ImageFix(image.ToByteArray(MagickFormat.Tga), imageWidth, colorMapList, indexes);
            }
        }

        /// <summary>Итоговый файл из Tga с палитрой: описание с реальной шириной, палитра 256 цветов по 32 бит</summary>
        /// <param name="indexes">Номера цветов для всех пикселей или null, чтобы оставить записанные в Tga</param>
        private byte[] ImageFix(byte[] tga, int imageWidth, List<Color> colorMapList, byte[] indexes)
        {
            Header header = new Header(tga, AskSaveImage);
            byte ImageIDLength = header.GetImageIDLength(); // длина описания
            ImageDescription imageDescription = new ImageDescription(tga, ImageIDLength);
            ColorMap colorMap = new ColorMap(tga, header.GetColorMapCount(), header.GetColorMapEntrySize(), 18 + ImageIDLength);
            Image_data imageData = new Image_data(tga, 18 + ImageIDLength + colorMap._colorMap.Length);
            if (indexes != null) indexes.CopyTo(imageData._imageData, 0);

            header.SetImageIDLength(46);
            imageDescription.SetSize(46, imageWidth);

            int colorMapCount = 256;
            byte colorMapEntrySize = 32;
            header.SetColorMapCount(colorMapCount);
            header.SetColorMapEntrySize(colorMapEntrySize);
            colorMap.RestoreColor(colorMapList);
            colorMap.ColorsFix(true, colorMapCount, colorMapEntrySize, _settings.FixColor);

            return header._header.Concat(imageDescription._imageDescription).Concat(colorMap._colorMap)
                .Concat(imageData._imageData).ToArray();
        }

        #endregion
    }
}

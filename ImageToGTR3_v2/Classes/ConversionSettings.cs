namespace ImageToZeppOS
{
    /// <summary>Дизеринг при переводе в палитру. Имена совпадают со значениями параметра "dither" в ImageMagick,
    /// порядок — с пунктами списка на форме</summary>
    enum PaletteDither
    {
        Riemersma,
        None,
        FloydSteinberg
    }

    /// <summary>Параметры конвертирования. Считываются с формы до запуска фоновых потоков</summary>
    class ConversionSettings
    {
        /// <summary>Тип часов (1, 2, 3)</summary>
        public int FixColor;
        /// <summary>Дополнять ширину до кратной 16</summary>
        public bool FixSize;
        /// <summary>Сохранять результат в отдельную папку, а не поверх исходных файлов</summary>
        public bool NewFolder;
        /// <summary>Количество цветов, начиная с которого используется улучшенный алгоритм</summary>
        public decimal ColorCount;
        public bool NewAlgorithm;
        public bool OldAlgorithm;
        public bool ExternalConverter;
        public PaletteDither PaletteDither;
    }
}

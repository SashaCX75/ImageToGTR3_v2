using Microsoft.WindowsAPICodePack.Dialogs;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImageToZeppOS
{
    public partial class Form1 : Form
    {
        /// <summary>Сколько ошибок показывать в итоговом сообщении</summary>
        private const int MaxErrorsToShow = 10;

        /// <summary>Отмена текущего конвертирования, null если конвертирование не запущено</summary>
        private CancellationTokenSource _cancellation;
        private bool _closeAfterConversion;
        /// <summary>Не дает фоновым потокам показать несколько вопросов одновременно</summary>
        private readonly object _dialogLock = new object();

        public Form1()
        {
            InitializeComponent();
            comboBox_PaletteDither.SelectedIndex = (int)PaletteDither.Riemersma;

            label_version.Text = "v " +
                System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.Major.ToString() + "." +
                System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.Minor.ToString();
        }

        private async void button_TgaToPng_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png, *.tga) | *.png; *.tga";
            openFileDialog.RestoreDirectory = true;
            openFileDialog.Multiselect = true;
            //openFileDialog.Title = Properties.FormStrings.Dialog_Title_Pack;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                List<string> FileNames = openFileDialog.FileNames.ToList();
                await ConvertAsync((token, reportError) => FileNames,
                    (converter, file) => converter.ImageAutoDetectReadFormat(file),
                    GetSettings(true), null);
            }
        }

        private async void button_PngToTga_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png) | *.png";
            openFileDialog.RestoreDirectory = true;
            openFileDialog.Multiselect = true;
            //openFileDialog.Title = Properties.FormStrings.Dialog_Title_Pack;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                List<string> FileNames = openFileDialog.FileNames.ToList();
                await ConvertAsync((token, reportError) => FileNames,
                    (converter, file) => converter.ImageAutoDetectBestFormat(file),
                    GetSettings(true), null);
            }
        }

        private void checkBox_Algorithm_CheckedChanged(object sender, EventArgs e)
        {
            UpdateAlgorithmControls();
        }

        private void UpdateAlgorithmControls()
        {
            if (checkBox_newAlgorithm.Checked || checkBox_oldAlgorithm.Checked) numericUpDown_colorCount.Enabled = false;
            else numericUpDown_colorCount.Enabled = true;
            checkBox_newAlgorithm.Enabled = !checkBox_oldAlgorithm.Checked;
            checkBox_oldAlgorithm.Enabled = !checkBox_newAlgorithm.Checked;
            // улучшенный алгоритм сохраняет изображение без палитры
            comboBox_PaletteDither.Enabled = !checkBox_newAlgorithm.Checked;
        }

        private async void button_Batch_TgaToPng_Click(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.IsFolderPicker = true;

            dialog.RestoreDirectory = true;
            dialog.EnsureValidNames = false;
            //dialog.Title = "Выбрать папку с !ut файлами";
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                string dirName = dialog.FileName;

                await ConvertAsync((token, reportError) => GetRecursFiles(dirName, "*.png", 5, dirName, token, reportError)
                        .Select(file => dirName + file).ToList(),
                    (converter, file) => converter.ImageAutoDetectReadFormat(file),
                    GetSettings(false), dirName);
            }
        }

        private async void button_Batch_PngToTga_Click(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.IsFolderPicker = true;

            dialog.RestoreDirectory = true;
            dialog.EnsureValidNames = false;
            //dialog.Title = "Выбрать папку с !ut файлами";
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                string dirName = dialog.FileName;

                await ConvertAsync((token, reportError) => GetRecursFiles(dirName, "*.png", 5, dirName, token, reportError)
                        .Select(file => dirName + file).ToList(),
                    (converter, file) => converter.ImageAutoDetectBestFormat(file),
                    GetSettings(false), dirName);
            }
        }

        private void button_Cancel_Click(object sender, EventArgs e)
        {
            CancelConversion();
        }

        private void CancelConversion()
        {
            button_Cancel.Enabled = false;
            _cancellation?.Cancel();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Закрываемся только после того, как фоновые потоки допишут начатые файлы, иначе файлы будут повреждены
            if (_cancellation != null && e.CloseReason != CloseReason.WindowsShutDown)
            {
                e.Cancel = true;
                _closeAfterConversion = true;
                CancelConversion();
            }
            base.OnFormClosing(e);
        }

        /// <summary>Считываем параметры с формы, в фоновых потоках обращаться к ней нельзя</summary>
        /// <param name="newFolder">Сохранять результат в отдельную папку, а не поверх исходных файлов</param>
        private ConversionSettings GetSettings(bool newFolder)
        {
            int fix_color = 1;
            if (radioButton_type2.Checked) fix_color = 2;
            if (radioButton_type3.Checked) fix_color = 3;
            return new ConversionSettings
            {
                FixColor = fix_color,
                FixSize = radioButton_type1.Checked,
                NewFolder = newFolder,
                ColorCount = numericUpDown_colorCount.Value,
                NewAlgorithm = checkBox_newAlgorithm.Checked,
                OldAlgorithm = checkBox_oldAlgorithm.Checked,
                ExternalConverter = checkBox_externalConverter.Checked,
                PaletteDither = (PaletteDither)comboBox_PaletteDither.SelectedIndex
            };
        }

        /// <summary>Конвертируем файлы в нескольких фоновых потоках, не блокируя форму</summary>
        /// <param name="getFiles">Возвращает список файлов, вызывается в фоновом потоке</param>
        /// <param name="convert">Конвертирует один файл и возвращает папку с результатом, вызывается в фоновых потоках</param>
        /// <param name="settings">Параметры конвертирования</param>
        /// <param name="folderToOpen">Папка, которую нужно открыть после завершения, или null чтобы открыть папку с результатом</param>
        private async Task ConvertAsync(Func<CancellationToken, Action<ConversionError>, List<string>> getFiles,
            Func<ImageConverter, string, string> convert, ConversionSettings settings, string folderToOpen)
        {
            ConcurrentQueue<ConversionError> errors = new ConcurrentQueue<ConversionError>();
            int total = 0;
            int processed = 0;
            string resultFolder = null;
            bool cancelled = false;

            _cancellation = new CancellationTokenSource();
            CancellationToken token = _cancellation.Token;
            SetConverting(true);
            IProgress<string> progress = new Progress<string>(file => progressBar1.Value++);
            try
            {
                List<string> files = await Task.Run(() => getFiles(token, errors.Enqueue));
                total = files.Count;
                progressBar1.Maximum = total;

                // Файлы, которые отличаются только расширением, сохраняются под одним именем,
                // поэтому их нельзя обрабатывать одновременно
                var groups = files.GroupBy(file => Path.ChangeExtension(file, null), StringComparer.OrdinalIgnoreCase);
                ParallelOptions options = new ParallelOptions
                {
                    CancellationToken = token,
                    MaxDegreeOfParallelism = Environment.ProcessorCount
                };
                await Task.Run(() => Parallel.ForEach(
                    Partitioner.Create(groups, EnumerablePartitionerOptions.NoBuffering), options, group =>
                    {
                        foreach (string file in group)
                        {
                            token.ThrowIfCancellationRequested();
                            try
                            {
                                ImageConverter converter = new ImageConverter(settings, errors.Enqueue,
                                    fileName => AskSaveImage(fileName, token));
                                string folder = convert(converter, file);
                                if (folder.Length > 0) Interlocked.CompareExchange(ref resultFolder, folder, null);
                            }
                            catch (Exception exp) when (!(exp is OperationCanceledException))
                            {
                                errors.Enqueue(new ConversionError(file, exp.Message, exp));
                            }
                            Interlocked.Increment(ref processed);
                            progress.Report(file);
                        }
                    }));
            }
            catch (OperationCanceledException)
            {
                cancelled = true;
            }
            finally
            {
                _cancellation.Dispose();
                _cancellation = null;
                SetConverting(false);
            }

            if (_closeAfterConversion)
            {
                Close();
                return;
            }
            ShowResult(cancelled, processed, total, errors.ToList());
            string path = folderToOpen ?? resultFolder;
            if (!cancelled && resultFolder != null && Directory.Exists(path))
            {
                Process.Start(new ProcessStartInfo("explorer.exe", path));
            }
        }

        /// <summary>Во время конвертирования доступна только кнопка отмены</summary>
        private void SetConverting(bool converting)
        {
            foreach (Control control in Controls)
            {
                if (control != progressBar1 && control != button_Cancel) control.Enabled = !converting;
            }
            if (!converting) UpdateAlgorithmControls();

            progressBar1.Value = 0;
            progressBar1.Visible = converting;
            button_Cancel.Enabled = converting;
            button_Cancel.Visible = converting;
        }

        /// <summary>Спрашиваем, сохранять ли файл неизвестного формата. Вызывается из фоновых потоков</summary>
        private bool AskSaveImage(string fileName, CancellationToken token)
        {
            lock (_dialogLock)
            {
                token.ThrowIfCancellationRequested();
                DialogResult result = (DialogResult)Invoke(new Func<DialogResult>(() =>
                {
                    // Пока открыт вопрос, кнопка отмены на форме недоступна, поэтому отменить можно и отсюда
                    DialogResult answer = MessageBox.Show(this,
                        Properties.FormStrings.Img_Convert_Error_ReadErr + " \"" + fileName + "\"." + Environment.NewLine +
                        Properties.FormStrings.Img_Convert_Error_SaveImg + Environment.NewLine + Environment.NewLine +
                        Properties.FormStrings.Img_Convert_Error_CancelHint, Properties.FormStrings.Message_Error_Caption,
                        MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                    if (answer == DialogResult.Cancel) CancelConversion();
                    return answer;
                }));
                token.ThrowIfCancellationRequested();
                return result == DialogResult.Yes;
            }
        }

        /// <summary>Сообщаем об отмене и обо всех ошибках одним сообщением</summary>
        private void ShowResult(bool cancelled, int processed, int total, List<ConversionError> errors)
        {
            if (!cancelled && errors.Count == 0) return;

            StringBuilder text = new StringBuilder();
            if (cancelled) text.AppendLine(string.Format(Properties.FormStrings.Message_Convert_Cancelled, processed, total));
            if (errors.Count > 0)
            {
                if (text.Length > 0) text.AppendLine();
                text.AppendLine(string.Format(Properties.FormStrings.Message_Convert_Errors, errors.Count));
                foreach (ConversionError error in errors.Take(MaxErrorsToShow))
                {
                    text.AppendLine();
                    text.AppendLine(error.FileName);
                    text.AppendLine(error.Text);
                    // Полное описание помещается на экран, только если ошибка одна
                    if (error.Exception != null) text.AppendLine(errors.Count == 1 ? error.Exception.ToString() : error.Exception.Message);
                }
                if (errors.Count > MaxErrorsToShow)
                {
                    text.AppendLine();
                    text.AppendLine(string.Format(Properties.FormStrings.Message_Convert_MoreErrors, errors.Count - MaxErrorsToShow));
                }
            }
            MessageBox.Show(this, text.ToString(), Properties.FormStrings.Message_Warning_Caption, MessageBoxButtons.OK,
                errors.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        /// <summary>Получаем список файлов в папке</summary>
        /// <param name="start_path">Начальная папка для просмотра</param>
        /// <param name="mask">Маска для поиска файлов</param>
        /// <param name="depth">Глубина просмотра подкаталогов</param>
        /// <param name="relative_path">Начальная папка? относительно которой будут возвращатся пути файлов</param>
        /// <param name="token">Отмена просмотра</param>
        /// <param name="reportError">Вызывается, если папку не удалось прочитать</param>
        private static List<string> GetRecursFiles(string start_path, string mask, int depth, string relative_path,
            CancellationToken token, Action<ConversionError> reportError)
        {
            List<string> listFiles = new List<string>();
            if (depth < 0) return listFiles;
            token.ThrowIfCancellationRequested();
            depth--;
            try
            {
                string[] folders = Directory.GetDirectories(start_path);
                foreach (string folder in folders)
                {
                    //ls.Add("Папка: " + folder);
                    listFiles.AddRange(GetRecursFiles(folder, mask, depth, relative_path, token, reportError));
                }
                string[] files = Directory.GetFiles(start_path, mask);
                foreach (string fileName in files)
                {
                    if (relative_path.Length > 3) listFiles.Add(fileName.Replace(relative_path, ""));
                    else listFiles.Add(fileName);
                }
            }
            catch (System.Exception e) when (!(e is OperationCanceledException))
            {
                reportError(new ConversionError(start_path, e.Message, null));
            }
            return listFiles;
        }
    }
}

using System;

namespace ImageToZeppOS
{
    /// <summary>Ошибка конвертирования одного файла</summary>
    class ConversionError
    {
        public string FileName { get; }
        public string Text { get; }
        /// <summary>Исключение или null</summary>
        public Exception Exception { get; }

        public ConversionError(string fileName, string text, Exception exception)
        {
            FileName = fileName;
            Text = text;
            Exception = exception;
        }
    }
}

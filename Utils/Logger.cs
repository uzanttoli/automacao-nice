using System;
using System.IO;

namespace PyxisNice.Utils
{
    public static class Logger
    {
        private static readonly string LogsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        public static void LogError(Exception ex, string? context = null)
        {
            try
            {
                Directory.CreateDirectory(LogsFolder);
                string filePath = Path.Combine(LogsFolder, $"{DateTime.Now:yyyy-MM-dd}-error.log");

                string message = $"[{DateTime.Now:HH:mm:ss}] [ERRO] {(context != null ? $"({context}) " : "")}{ex.Message}\n{ex.StackTrace}\n";
                File.AppendAllText(filePath, message + Environment.NewLine);
                //public static void AppendAllText(string path, string? contents);
    }
            catch
            {
            }
        }

        public static void LogInfo(string message)
        {
            try
            {
                Directory.CreateDirectory(LogsFolder);
                string filePath = Path.Combine(LogsFolder, $"{DateTime.Now:yyyy-MM-dd}-info.log");

                string log = $"[{DateTime.Now:HH:mm:ss}] [INFO] {message}";
                File.AppendAllText(filePath, log + Environment.NewLine);
            }
            catch
            {

            }
        }
    }
}

using System;
using System.IO;

namespace DepotIQ.Core
{
    public static class Logger
    {
        private static readonly string _logPath;
        private static readonly object _lock = new object();

        static Logger()
        {
            _logPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DepotIQ", "logs");
            if (!Directory.Exists(_logPath))
            {
                Directory.CreateDirectory(_logPath);
            }
        }

        public static void LogError(Exception exception, string context = null)
        {
            try
            {
                string logFile = Path.Combine(_logPath, $"error_{DateTime.Now:yyyyMMdd}.txt");
                lock (_lock)
                {
                    File.AppendAllText(logFile, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR{(!string.IsNullOrWhiteSpace(context) ? $" [{context}]" : "")}\nException: {exception}\n\n");
                }
            }
            catch { }
        }

        public static void LogInfo(string message)
        {
            try
            {
                string logFile = Path.Combine(_logPath, $"info_{DateTime.Now:yyyyMMdd}.txt");
                lock (_lock)
                {
                    File.AppendAllText(logFile, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] INFO: {message}\n");
                }
            }
            catch { }
        }

        public static void LogWarning(string message)
        {
            try
            {
                string logFile = Path.Combine(_logPath, $"warning_{DateTime.Now:yyyyMMdd}.txt");
                lock (_lock)
                {
                    File.AppendAllText(logFile, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] WARNING: {message}\n");
                }
            }
            catch { }
        }
    }
}


//using System;
//using System.IO;
//using System.Text;

//namespace UI.Helpers
//{
//    public static class FileLogger
//    {
//        private static readonly object _lockObj = new object();

//        public static void LogError(Exception ex, string context)
//        {
//            if (ex == null)
//            {
//                return;
//            }

//            try
//            {
//                var logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
//                Directory.CreateDirectory(logDirectory);

//                var logFilePath = Path.Combine(logDirectory, $"error_{DateTime.UtcNow:yyyyMMdd}.log");

//                var sb = new StringBuilder();
//                sb.AppendLine("==================================================");
//                sb.AppendLine($"TimeUtc: {DateTime.UtcNow:O}");
//                sb.AppendLine($"Context: {context}");
//                sb.AppendLine($"Exception: {ex.GetType().FullName}");
//                sb.AppendLine($"Message: {ex.Message}");
//                sb.AppendLine("StackTrace:");
//                sb.AppendLine(ex.StackTrace);

//                if (ex.InnerException != null)
//                {
//                    sb.AppendLine("InnerException:");
//                    sb.AppendLine(ex.InnerException.ToString());
//                }

//                lock (_lockObj)
//                {
//                    File.AppendAllText(logFilePath, sb.ToString());
//                }
//            }
//            catch
//            {
//                // Không throw từ logger để tránh crash dây chuyền
//            }
//        }
//    }
//}

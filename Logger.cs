using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Plugins
{
    /// <summary>
    /// Thread-sicheres Log. Zeilen werden gesammelt (fuer das Fenster)
    /// und zusaetzlich in eine Log-Datei neben der DLL geschrieben.
    /// </summary>
    public static class Logger
    {
        private static readonly object sync = new object();
        private static readonly Queue<string> pending = new Queue<string>();
        private static string logFile;
        private const long MaxFileSize = 2 * 1024 * 1024; // 2 MB, danach wird umbenannt

        public static string LogFile { get { return logFile; } }

        public static void Init(string directory)
        {
            try
            {
                logFile = Path.Combine(directory, "SinamicsV20_log.txt");
                if (File.Exists(logFile) && new FileInfo(logFile).Length > MaxFileSize)
                {
                    string old = Path.Combine(directory, "SinamicsV20_log_alt.txt");
                    if (File.Exists(old)) File.Delete(old);
                    File.Move(logFile, old);
                }
            }
            catch (Exception)
            {
                logFile = null;
            }
        }

        public static void Info(string text) { Write("INFO ", text); }
        public static void Warn(string text) { Write("WARN ", text); }
        public static void Error(string text) { Write("FEHLER", text); }
        public static void Debug(string text) { Write("DEBUG", text); }

        public static void Write(string level, string text)
        {
            string line = string.Format("{0:HH:mm:ss.fff} {1} {2}", DateTime.Now, level, text);
            lock (sync)
            {
                pending.Enqueue(line);
                while (pending.Count > 5000) pending.Dequeue();
                if (logFile != null)
                {
                    try { File.AppendAllText(logFile, line + Environment.NewLine, Encoding.UTF8); }
                    catch (Exception) { /* Log-Datei darf nie das Plugin stoppen */ }
                }
            }
        }

        /// <summary>Holt alle neuen Zeilen seit dem letzten Aufruf (fuer das Fenster).</summary>
        public static string[] TakePending()
        {
            lock (sync)
            {
                string[] lines = pending.ToArray();
                pending.Clear();
                return lines;
            }
        }

        public static string ToHex(byte[] data, int length)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < length && i < data.Length; i++)
            {
                if (i > 0) sb.Append(' ');
                sb.Append(data[i].ToString("X2"));
            }
            return sb.ToString();
        }
    }
}

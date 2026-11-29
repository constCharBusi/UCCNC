using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Text;

namespace Plugins
{
    /// <summary>
    /// Einstellungen des Plugins. Gespeichert als einfache Textdatei
    /// "SinamicsV20.cfg" neben der Plugin-DLL.
    /// </summary>
    public class Settings
    {
        public string ComPort = "COM5";
        public int BaudRate = 9600;
        public Parity Parity = Parity.None;
        public StopBits StopBits = StopBits.One;
        public byte SlaveAddress = 1;

        /// <summary>Drehzahl, die 100 % = 16384 im HSW entspricht (Bezugsfrequenz P2000 umgerechnet in U/min).</summary>
        public double RpmAt100Percent = 24000;

        /// <summary>Zykluszeit fuer das Senden von Steuerwort/Sollwert in ms.</summary>
        public int CycleMs = 200;

        /// <summary>Wartezeit auf Antwort des Umrichters in ms.</summary>
        public int ResponseTimeoutMs = 250;

        /// <summary>Jedes Telegramm als Hex ins Log schreiben.</summary>
        public bool VerboseLog = false;

        /// <summary>Fenster beim Start von UCCNC automatisch anzeigen.</summary>
        public bool ShowWindowOnStartup = true;

        private static string FilePath(string directory)
        {
            return Path.Combine(directory, "SinamicsV20.cfg");
        }

        public static Settings Load(string directory)
        {
            Settings s = new Settings();
            string path = FilePath(directory);
            if (!File.Exists(path))
            {
                Logger.Info("Keine Konfigurationsdatei gefunden, verwende Standardwerte (" + path + ")");
                return s;
            }
            try
            {
                foreach (string raw in File.ReadAllLines(path))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#")) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim();
                    string val = line.Substring(eq + 1).Trim();
                    try
                    {
                        switch (key)
                        {
                            case "ComPort": s.ComPort = val; break;
                            case "BaudRate": s.BaudRate = int.Parse(val, CultureInfo.InvariantCulture); break;
                            case "Parity": s.Parity = (Parity)Enum.Parse(typeof(Parity), val, true); break;
                            case "StopBits": s.StopBits = (StopBits)Enum.Parse(typeof(StopBits), val, true); break;
                            case "SlaveAddress": s.SlaveAddress = byte.Parse(val, CultureInfo.InvariantCulture); break;
                            case "RpmAt100Percent": s.RpmAt100Percent = double.Parse(val, CultureInfo.InvariantCulture); break;
                            case "CycleMs": s.CycleMs = int.Parse(val, CultureInfo.InvariantCulture); break;
                            case "ResponseTimeoutMs": s.ResponseTimeoutMs = int.Parse(val, CultureInfo.InvariantCulture); break;
                            case "VerboseLog": s.VerboseLog = bool.Parse(val); break;
                            case "ShowWindowOnStartup": s.ShowWindowOnStartup = bool.Parse(val); break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Warn("Ungueltiger Wert in Konfiguration: " + line + " (" + ex.Message + ")");
                    }
                }
                Logger.Info("Konfiguration geladen: " + path);
            }
            catch (Exception ex)
            {
                Logger.Error("Konfiguration konnte nicht gelesen werden: " + ex.Message);
            }
            s.Sanitize();
            return s;
        }

        public void Save(string directory)
        {
            Sanitize();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# Einstellungen Sinamics V20 Plugin");
            sb.AppendLine("ComPort=" + ComPort);
            sb.AppendLine("BaudRate=" + BaudRate.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("Parity=" + Parity);
            sb.AppendLine("StopBits=" + StopBits);
            sb.AppendLine("SlaveAddress=" + SlaveAddress.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("RpmAt100Percent=" + RpmAt100Percent.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("CycleMs=" + CycleMs.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("ResponseTimeoutMs=" + ResponseTimeoutMs.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("VerboseLog=" + VerboseLog);
            sb.AppendLine("ShowWindowOnStartup=" + ShowWindowOnStartup);
            File.WriteAllText(FilePath(directory), sb.ToString());
            Logger.Info("Konfiguration gespeichert: " + FilePath(directory));
        }

        public void Sanitize()
        {
            if (SlaveAddress < 1 || SlaveAddress > 247) SlaveAddress = 1;
            if (RpmAt100Percent < 1) RpmAt100Percent = 24000;
            if (CycleMs < 50) CycleMs = 50;
            if (CycleMs > 2000) CycleMs = 2000;
            if (ResponseTimeoutMs < 50) ResponseTimeoutMs = 50;
            if (ResponseTimeoutMs > 2000) ResponseTimeoutMs = 2000;
            if (StopBits == StopBits.None) StopBits = StopBits.One;
        }

        public Settings Clone()
        {
            return (Settings)MemberwiseClone();
        }

        public string Describe()
        {
            return string.Format("{0}, {1} Baud, 8 Datenbits, Paritaet {2}, Stoppbits {3}, Slave-Adresse {4}",
                ComPort, BaudRate, ParityText(Parity), StopBits == StopBits.Two ? "2" : "1", SlaveAddress);
        }

        public static string ParityText(Parity p)
        {
            switch (p)
            {
                case Parity.None: return "keine (N)";
                case Parity.Even: return "gerade (E)";
                case Parity.Odd: return "ungerade (O)";
                default: return p.ToString();
            }
        }
    }
}

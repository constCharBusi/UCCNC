using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Plugins
{
    /// <summary>
    /// UCCNC-Plugin: Spindelsteuerung eines Siemens SINAMICS V20 ueber Modbus RTU (RS485).
    /// Die eigentliche Kommunikation laeuft in ModbusV20 in einem eigenen Thread.
    /// Diese Klasse liest nur die UCCNC-Zustaende (LEDs, Drehzahl) und gibt sie weiter.
    /// </summary>
    public class UCCNCplugin // Klassenname muss UCCNCplugin heissen!
    {
        public const string Version = "2.1.0";

        // UCCNC Feld- und LED-Nummern
        private const int LedSpindleCW = 50;
        private const int LedSpindleCCW = 51;
        private const int FieldSpindleSpeedOverridden = 2451; // Solldrehzahl inkl. Override

        public Plugininterface.Entry UC;
        public Settings Config;
        public ModbusV20 Modbus;
        public string PluginDirectory;

        // Werte fuer die Anzeige im Fenster
        public volatile bool LedCW = false;
        public volatile bool LedCCW = false;
        public double RequestedRpm = 0;

        private PluginForm myform;
        private bool loopErrorLogged = false;
        private bool lastAtSpeedOk = false;

        /// <summary>Toleranz fuer "Drehzahl erreicht" in Prozent der Solldrehzahl (mind. 1 % der Maximaldrehzahl).</summary>
        public const double AtSpeedTolerancePercent = 5.0;

        // Wird vom Fenster beim Schliessen benutzt (aus der CNCdrive-Vorlage)
        public bool loopstop = false;
        public bool loopworking = false;

        public UCCNCplugin()
        {
        }

        // Wird beim Initialisieren des Plugins aufgerufen.
        public void Init_event(Plugininterface.Entry UC)
        {
            this.UC = UC;
            try
            {
                PluginDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            }
            catch (Exception)
            {
                PluginDirectory = Application.StartupPath;
            }
            Logger.Init(PluginDirectory);
            Logger.Info("==================================================");
            Logger.Info("Sinamics V20 Plugin " + Version + " initialisiert.");
            Logger.Info("Plugin-Ordner: " + PluginDirectory);
            Logger.Info(".NET Laufzeit: " + Environment.Version + ", Windows: " + Environment.OSVersion);
            Config = Settings.Load(PluginDirectory);
            Modbus = new ModbusV20(Config);
        }

        // Wird beim Laden aufgerufen: Angaben zum Plugin.
        public Plugininterface.Entry.Pluginproperties Getproperties_event(Plugininterface.Entry.Pluginproperties Properties)
        {
            Properties.author = "constCharBusi";
            Properties.pluginname = "Sinamics V20 Spindel (Modbus)";
            Properties.pluginversion = Version;
            return Properties;
        }

        // Konfigurations-Knopf im UCCNC-Pluginmenue.
        public void Configure_event()
        {
            ShowConfig();
        }

        public void ShowConfig()
        {
            ConfigForm cform = new ConfigForm(this);
            cform.ShowDialog();
        }

        public void SaveAndApply(Settings newSettings)
        {
            try
            {
                newSettings.Save(PluginDirectory);
            }
            catch (Exception ex)
            {
                Logger.Error("Konfiguration konnte nicht gespeichert werden: " + ex.Message);
            }
            Config = newSettings;
            Modbus.ApplySettings(newSettings.Clone());
        }

        // Plugin wird gestartet (Plugin ist in UCCNC aktiviert).
        public void Startup_event()
        {
            Logger.Info("Plugin gestartet. Einstellungen: " + Config.Describe());
            Logger.Info("Drehzahl bei 100 % (16384): " + Config.RpmAt100Percent + " U/min, Zyklus " + Config.CycleMs + " ms");
            Logger.Info("Vorhandene COM-Ports: " + ModbusV20.AvailablePorts());
            if (Config.ShowWindowOnStartup)
                ShowForm();
            Modbus.Start();
        }

        // Aufruf durch Pluginshowup("Plugintest.dll") z.B. aus einem Makro oder Bildschirmknopf.
        public void Showup_event()
        {
            ShowForm();
        }

        public void ShowForm()
        {
            try
            {
                if (myform == null || myform.IsDisposed)
                    myform = new PluginForm(this);
                myform.Show();
                myform.BringToFront();
            }
            catch (Exception ex)
            {
                Logger.Error("Fenster konnte nicht angezeigt werden: " + ex.Message);
            }
        }

        // UCCNC wird beendet.
        public void Shutdown_event()
        {
            Logger.Info("UCCNC wird beendet.");
            try
            {
                if (Modbus != null) Modbus.Stop();
            }
            catch (Exception) { }
            try
            {
                if (myform != null && !myform.IsDisposed) myform.ForceClose();
            }
            catch (Exception) { }
        }

        // Wird von UCCNC mit 25 Hz aufgerufen. Hier nichts Langsames tun!
        public void Loop_event()
        {
            if (UC == null || Modbus == null) return;
            try
            {
                bool cw = UC.GetLED(LedSpindleCW);
                bool ccw = UC.GetLED(LedSpindleCCW);
                double rpm = UC.Getfielddouble(true, FieldSpindleSpeedOverridden);

                double maxRpm = Config.RpmAt100Percent;
                if (double.IsNaN(rpm) || rpm < 0) rpm = 0;
                if (rpm > maxRpm) rpm = maxRpm;

                ushort stw;
                if (cw) stw = ModbusV20.StwCW;
                else if (ccw) stw = ModbusV20.StwCCW;
                else stw = ModbusV20.StwOff;

                ushort hsw = (ushort)Math.Round(rpm * 16384.0 / maxRpm);

                LedCW = cw;
                LedCCW = ccw;
                RequestedRpm = rpm;
                Modbus.SetDesired(stw, hsw);
                loopErrorLogged = false;
            }
            catch (Exception ex)
            {
                if (!loopErrorLogged)
                {
                    Logger.Error("Fehler in Loop_event: " + ex.GetType().Name + ": " + ex.Message);
                    loopErrorLogged = true;
                }
            }
        }

        // Direkter Aufruf an dieses Plugin (aus Makros oder anderen Plugins).
        // "ack"     quittiert einen Fehler
        // "show"    zeigt das Fenster
        // "atspeed" gibt true zurueck, wenn die Spindel ihre Solldrehzahl erreicht hat (sonst false)
        // sonst wird der Verbindungsstatus als Text zurueckgegeben.
        public object Informplugin_event(object Message)
        {
            string msg = Message as string;
            if (msg == "atspeed")
            {
                if (Modbus == null) return false;
                string reason;
                bool ok = Modbus.IsAtSpeed(Config.RpmAt100Percent, AtSpeedTolerancePercent, out reason);
                // Nur bei Wechsel ins Log schreiben, sonst wird es beim Hochlaufen ueberflutet
                if (ok != lastAtSpeedOk)
                {
                    Logger.Info("Drehzahlpruefung: " + reason);
                    lastAtSpeedOk = ok;
                }
                return ok;
            }
            if (msg == "ack" && Modbus != null) Modbus.RequestAcknowledge();
            if (msg == "show") ShowForm();
            if (Modbus == null) return "nicht initialisiert";
            return Modbus.Connected ? "verbunden" : "keine Verbindung: " + Modbus.LastError;
        }

        // Aufruf an alle Plugins.
        public void Informplugins_event(object Message)
        {
        }

        public void Buttonpress_event(int buttonnumber, bool onscreen)
        {
        }

        public void Textfieldclick_event(int labelnumber, bool Ismainscreen)
        {
        }

        public void Textfieldtexttyped_event(int labelnumber, bool Ismainscreen, string text)
        {
        }

        public void Cyclethreadstart_event()
        {
        }
    }
}

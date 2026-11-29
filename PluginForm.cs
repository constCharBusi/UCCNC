using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Plugins
{
    /// <summary>
    /// Statusfenster mit Log. Wird ueber einen eigenen Timer im UI-Thread aktualisiert,
    /// dadurch gibt es keine Zugriffe aus der UCCNC-Schleife auf die Oberflaeche.
    /// </summary>
    public partial class PluginForm : Form
    {
        private readonly UCCNCplugin plugin;
        private bool mustClose = false;
        private bool scanRunning = false;

        public PluginForm(UCCNCplugin plugin)
        {
            this.plugin = plugin;
            InitializeComponent();
            Text = "Sinamics V20 Spindel  v" + UCCNCplugin.Version;
            checkVerbose.Checked = plugin.Config.VerboseLog;
        }

        private void PluginForm_Load(object sender, EventArgs e)
        {
            AppendLines(Logger.TakePending());
            updateTimer.Start();
        }

        private void updateTimer_Tick(object sender, EventArgs e)
        {
            AppendLines(Logger.TakePending());
            UpdateStatus();
            CheckScanResult();
        }

        private void AppendLines(string[] lines)
        {
            if (lines.Length == 0) return;
            // Log nicht endlos wachsen lassen
            if (logBox.TextLength > 500000)
            {
                logBox.Text = logBox.Text.Substring(logBox.TextLength - 250000);
            }
            logBox.AppendText(string.Join(Environment.NewLine, lines) + Environment.NewLine);
        }

        private void UpdateStatus()
        {
            ModbusV20 m = plugin.Modbus;
            if (m == null) return;

            if (m.Scanning)
            {
                labelConn.Text = "Suche laeuft ...";
                labelConn.ForeColor = Color.DarkOrange;
            }
            else if (m.Connected)
            {
                labelConn.Text = "Verbunden";
                labelConn.ForeColor = Color.Green;
            }
            else if (!m.PortOpen)
            {
                labelConn.Text = "COM-Port nicht offen";
                labelConn.ForeColor = Color.Red;
            }
            else
            {
                labelConn.Text = "Keine Antwort vom V20";
                labelConn.ForeColor = Color.Red;
            }

            Settings s = m.CurrentSettings;
            labelPort.Text = s.Describe();
            labelUccnc.Text = string.Format("CW-LED: {0}   CCW-LED: {1}   Soll: {2:0} U/min",
                plugin.LedCW ? "EIN" : "aus", plugin.LedCCW ? "EIN" : "aus", plugin.RequestedRpm);
            labelSent.Text = string.Format("STW = 0x{0:X4} {1}   HSW = {2}",
                m.DesiredStw, ModbusV20.DescribeStw(m.DesiredStw), m.DesiredHsw);
            if (m.LastZsw >= 0)
            {
                double istRpm = m.LastHiw * s.RpmAt100Percent / 16384.0;
                labelState.Text = string.Format("ZSW = 0x{0:X4}: {1}   Ist: {2:0} U/min",
                    m.LastZsw, ModbusV20.DescribeZsw(m.LastZsw), istRpm);
                labelState.ForeColor = (m.LastZsw & 0x0008) != 0 ? Color.Red : SystemColors.ControlText;
            }
            else
            {
                labelState.Text = "ZSW: noch nichts empfangen";
            }
            labelCounts.Text = string.Format("Telegrammzyklen OK: {0}   Fehler: {1}", m.OkCount, m.ErrorCount);
        }

        private void CheckScanResult()
        {
            ModbusV20 m = plugin.Modbus;
            if (!scanRunning || m == null || !m.ScanFinished) return;
            scanRunning = false;
            buttonScan.Text = "Einstellungen suchen";
            Settings found = m.ScanFound;
            if (found == null)
            {
                MessageBox.Show(this,
                    "Mit keiner Kombination aus Baudrate, Paritaet und Adresse 1-10 kam eine gueltige Antwort.\n\n" +
                    "Details stehen im Log.",
                    "Suche beendet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult res = MessageBox.Show(this,
                "Der V20 antwortet mit:\n\n" + found.Describe() + "\n\nDiese Einstellungen uebernehmen und speichern?",
                "V20 gefunden", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Settings merged = plugin.Config.Clone();
                merged.BaudRate = found.BaudRate;
                merged.Parity = found.Parity;
                merged.StopBits = found.StopBits;
                merged.SlaveAddress = found.SlaveAddress;
                plugin.SaveAndApply(merged);
            }
        }

        private void buttonSettings_Click(object sender, EventArgs e)
        {
            plugin.ShowConfig();
        }

        private void buttonScan_Click(object sender, EventArgs e)
        {
            ModbusV20 m = plugin.Modbus;
            if (m == null) return;
            if (scanRunning)
            {
                m.AbortScan();
                return;
            }
            if (m.RequestScan())
            {
                scanRunning = true;
                buttonScan.Text = "Suche abbrechen";
            }
            else
            {
                MessageBox.Show(this, "Bitte zuerst die Spindel ausschalten (M5).", "Suche",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonAck_Click(object sender, EventArgs e)
        {
            if (plugin.Modbus != null) plugin.Modbus.RequestAcknowledge();
        }

        private void buttonCopy_Click(object sender, EventArgs e)
        {
            try
            {
                if (logBox.TextLength > 0) Clipboard.SetText(logBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Kopieren fehlgeschlagen: " + ex.Message);
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            logBox.Clear();
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            string file = Logger.LogFile;
            if (file == null || !File.Exists(file))
            {
                MessageBox.Show(this, "Es gibt noch keine Log-Datei.");
                return;
            }
            try { Process.Start("notepad.exe", "\"" + file + "\""); }
            catch (Exception ex) { MessageBox.Show(this, "Konnte Log-Datei nicht oeffnen: " + ex.Message); }
        }

        private void checkVerbose_CheckedChanged(object sender, EventArgs e)
        {
            if (plugin.Modbus == null) return;
            plugin.Modbus.CurrentSettings.VerboseLog = checkVerbose.Checked;
            plugin.Config.VerboseLog = checkVerbose.Checked;
            Logger.Info(checkVerbose.Checked ? "Alle Telegramme werden geloggt." : "Telegramm-Log aus.");
        }

        private void PluginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Mit dem X wird das Fenster nur versteckt, das Plugin laeuft weiter.
            if (!mustClose && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
            else
            {
                updateTimer.Stop();
            }
        }

        public void ForceClose()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new MethodInvoker(ForceClose));
                return;
            }
            mustClose = true;
            Close();
        }
    }
}

using System;
using System.IO.Ports;
using System.Windows.Forms;

namespace Plugins
{
    public partial class ConfigForm : Form
    {
        private readonly UCCNCplugin plugin;
        private static readonly int[] Bauds = new int[] { 9600, 19200, 38400, 57600, 76800, 93750, 115200 };

        public ConfigForm(UCCNCplugin plugin)
        {
            this.plugin = plugin;
            InitializeComponent();

            foreach (int b in Bauds) comboBaud.Items.Add(b.ToString());
            comboParity.Items.Add("keine (N)");
            comboParity.Items.Add("gerade (E)");
            comboParity.Items.Add("ungerade (O)");
            comboStop.Items.Add("1");
            comboStop.Items.Add("2");

            FillPorts();
            Settings s = plugin.Config;
            comboPort.Text = s.ComPort;
            int bi = Array.IndexOf(Bauds, s.BaudRate);
            comboBaud.SelectedIndex = bi >= 0 ? bi : 0;
            comboParity.SelectedIndex = s.Parity == Parity.Even ? 1 : (s.Parity == Parity.Odd ? 2 : 0);
            comboStop.SelectedIndex = s.StopBits == StopBits.Two ? 1 : 0;
            numAddress.Value = s.SlaveAddress;
            numRpm.Value = (decimal)Math.Max((double)numRpm.Minimum, Math.Min((double)numRpm.Maximum, s.RpmAt100Percent));
            numCycle.Value = Math.Max(numCycle.Minimum, Math.Min(numCycle.Maximum, s.CycleMs));
            numTimeout.Value = Math.Max(numTimeout.Minimum, Math.Min(numTimeout.Maximum, s.ResponseTimeoutMs));
            checkShow.Checked = s.ShowWindowOnStartup;
        }

        private void FillPorts()
        {
            string current = comboPort.Text;
            comboPort.Items.Clear();
            try
            {
                string[] names = SerialPort.GetPortNames();
                Array.Sort(names);
                foreach (string n in names) comboPort.Items.Add(n);
            }
            catch (Exception) { }
            comboPort.Text = current;
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            FillPorts();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            string port = comboPort.Text.Trim();
            if (port.Length == 0)
            {
                MessageBox.Show(this, "Bitte einen COM-Port angeben.");
                return;
            }
            Settings s = plugin.Config.Clone();
            s.ComPort = port;
            s.BaudRate = Bauds[Math.Max(0, comboBaud.SelectedIndex)];
            s.Parity = comboParity.SelectedIndex == 1 ? Parity.Even : (comboParity.SelectedIndex == 2 ? Parity.Odd : Parity.None);
            s.StopBits = comboStop.SelectedIndex == 1 ? StopBits.Two : StopBits.One;
            s.SlaveAddress = (byte)numAddress.Value;
            s.RpmAt100Percent = (double)numRpm.Value;
            s.CycleMs = (int)numCycle.Value;
            s.ResponseTimeoutMs = (int)numTimeout.Value;
            s.ShowWindowOnStartup = checkShow.Checked;
            plugin.SaveAndApply(s);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

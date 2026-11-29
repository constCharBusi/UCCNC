namespace Plugins
{
    partial class ConfigForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigForm));
            this.table = new System.Windows.Forms.TableLayoutPanel();
            this.labelPort = new System.Windows.Forms.Label();
            this.portPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.comboPort = new System.Windows.Forms.ComboBox();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.labelBaud = new System.Windows.Forms.Label();
            this.comboBaud = new System.Windows.Forms.ComboBox();
            this.labelParity = new System.Windows.Forms.Label();
            this.comboParity = new System.Windows.Forms.ComboBox();
            this.labelStop = new System.Windows.Forms.Label();
            this.comboStop = new System.Windows.Forms.ComboBox();
            this.labelAddress = new System.Windows.Forms.Label();
            this.numAddress = new System.Windows.Forms.NumericUpDown();
            this.labelRpm = new System.Windows.Forms.Label();
            this.numRpm = new System.Windows.Forms.NumericUpDown();
            this.labelCycle = new System.Windows.Forms.Label();
            this.numCycle = new System.Windows.Forms.NumericUpDown();
            this.labelTimeout = new System.Windows.Forms.Label();
            this.numTimeout = new System.Windows.Forms.NumericUpDown();
            this.checkShow = new System.Windows.Forms.CheckBox();
            this.labelHelp = new System.Windows.Forms.Label();
            this.okPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonOk = new System.Windows.Forms.Button();
            this.table.SuspendLayout();
            this.portPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAddress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRpm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCycle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
            this.okPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // table
            // 
            this.table.AutoSize = true;
            this.table.ColumnCount = 2;
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.table.Controls.Add(this.labelPort, 0, 0);
            this.table.Controls.Add(this.portPanel, 1, 0);
            this.table.Controls.Add(this.labelBaud, 0, 1);
            this.table.Controls.Add(this.comboBaud, 1, 1);
            this.table.Controls.Add(this.labelParity, 0, 2);
            this.table.Controls.Add(this.comboParity, 1, 2);
            this.table.Controls.Add(this.labelStop, 0, 3);
            this.table.Controls.Add(this.comboStop, 1, 3);
            this.table.Controls.Add(this.labelAddress, 0, 4);
            this.table.Controls.Add(this.numAddress, 1, 4);
            this.table.Controls.Add(this.labelRpm, 0, 5);
            this.table.Controls.Add(this.numRpm, 1, 5);
            this.table.Controls.Add(this.labelCycle, 0, 6);
            this.table.Controls.Add(this.numCycle, 1, 6);
            this.table.Controls.Add(this.labelTimeout, 0, 7);
            this.table.Controls.Add(this.numTimeout, 1, 7);
            this.table.Controls.Add(this.checkShow, 1, 8);
            this.table.Controls.Add(this.labelHelp, 0, 9);
            this.table.Dock = System.Windows.Forms.DockStyle.Top;
            this.table.Location = new System.Drawing.Point(0, 0);
            this.table.Name = "table";
            this.table.Padding = new System.Windows.Forms.Padding(8);
            this.table.RowCount = 10;
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.table.Size = new System.Drawing.Size(460, 216);
            this.table.TabIndex = 0;
            // 
            // labelPort
            // 
            this.labelPort.AutoSize = true;
            this.labelPort.Location = new System.Drawing.Point(11, 16);
            this.labelPort.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.labelPort.Name = "labelPort";
            this.labelPort.Size = new System.Drawing.Size(127, 9);
            this.labelPort.TabIndex = 0;
            this.labelPort.Text = "COM-Port (USB-Adapter):";
            // 
            // portPanel
            // 
            this.portPanel.AutoSize = true;
            this.portPanel.Controls.Add(this.comboPort);
            this.portPanel.Controls.Add(this.buttonRefresh);
            this.portPanel.Location = new System.Drawing.Point(198, 8);
            this.portPanel.Margin = new System.Windows.Forms.Padding(0);
            this.portPanel.Name = "portPanel";
            this.portPanel.Size = new System.Drawing.Size(209, 20);
            this.portPanel.TabIndex = 1;
            // 
            // comboPort
            // 
            this.comboPort.Location = new System.Drawing.Point(3, 4);
            this.comboPort.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
            this.comboPort.Name = "comboPort";
            this.comboPort.Size = new System.Drawing.Size(120, 21);
            this.comboPort.TabIndex = 0;
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.AutoSize = true;
            this.buttonRefresh.Location = new System.Drawing.Point(129, 3);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(77, 23);
            this.buttonRefresh.TabIndex = 1;
            this.buttonRefresh.Text = "Aktualisieren";
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            // 
            // labelBaud
            // 
            this.labelBaud.AutoSize = true;
            this.labelBaud.Location = new System.Drawing.Point(11, 35);
            this.labelBaud.Margin = new System.Windows.Forms.Padding(3, 7, 3, 3);
            this.labelBaud.Name = "labelBaud";
            this.labelBaud.Size = new System.Drawing.Size(118, 10);
            this.labelBaud.TabIndex = 2;
            this.labelBaud.Text = "Baudrate (V20: P2010):";
            // 
            // comboBaud
            // 
            this.comboBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBaud.Location = new System.Drawing.Point(201, 31);
            this.comboBaud.Name = "comboBaud";
            this.comboBaud.Size = new System.Drawing.Size(120, 21);
            this.comboBaud.TabIndex = 3;
            // 
            // labelParity
            // 
            this.labelParity.AutoSize = true;
            this.labelParity.Location = new System.Drawing.Point(11, 55);
            this.labelParity.Margin = new System.Windows.Forms.Padding(3, 7, 3, 3);
            this.labelParity.Name = "labelParity";
            this.labelParity.Size = new System.Drawing.Size(111, 10);
            this.labelParity.TabIndex = 4;
            this.labelParity.Text = "Paritaet (V20: P2034):";
            // 
            // comboParity
            // 
            this.comboParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboParity.Location = new System.Drawing.Point(201, 51);
            this.comboParity.Name = "comboParity";
            this.comboParity.Size = new System.Drawing.Size(120, 21);
            this.comboParity.TabIndex = 5;
            // 
            // labelStop
            // 
            this.labelStop.AutoSize = true;
            this.labelStop.Location = new System.Drawing.Point(11, 75);
            this.labelStop.Margin = new System.Windows.Forms.Padding(3, 7, 3, 3);
            this.labelStop.Name = "labelStop";
            this.labelStop.Size = new System.Drawing.Size(119, 10);
            this.labelStop.TabIndex = 6;
            this.labelStop.Text = "Stoppbits (V20: P2035):";
            // 
            // comboStop
            // 
            this.comboStop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboStop.Location = new System.Drawing.Point(201, 71);
            this.comboStop.Name = "comboStop";
            this.comboStop.Size = new System.Drawing.Size(120, 21);
            this.comboStop.TabIndex = 7;
            // 
            // labelAddress
            // 
            this.labelAddress.AutoSize = true;
            this.labelAddress.Location = new System.Drawing.Point(11, 95);
            this.labelAddress.Margin = new System.Windows.Forms.Padding(3, 7, 3, 3);
            this.labelAddress.Name = "labelAddress";
            this.labelAddress.Size = new System.Drawing.Size(143, 10);
            this.labelAddress.TabIndex = 8;
            this.labelAddress.Text = "Slave-Adresse (V20: P2021):";
            // 
            // numAddress
            // 
            this.numAddress.Location = new System.Drawing.Point(201, 91);
            this.numAddress.Maximum = new decimal(new int[] {
            247,
            0,
            0,
            0});
            this.numAddress.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numAddress.Name = "numAddress";
            this.numAddress.Size = new System.Drawing.Size(120, 20);
            this.numAddress.TabIndex = 9;
            this.numAddress.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelRpm
            // 
            this.labelRpm.AutoSize = true;
            this.labelRpm.Location = new System.Drawing.Point(11, 115);
            this.labelRpm.Margin = new System.Windows.Forms.Padding(3, 7, 3, 3);
            this.labelRpm.Name = "labelRpm";
            this.labelRpm.Size = new System.Drawing.Size(128, 10);
            this.labelRpm.TabIndex = 10;
            this.labelRpm.Text = "U/min bei 100 % (P2000):";
            // 
            // numRpm
            // 
            this.numRpm.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numRpm.Location = new System.Drawing.Point(201, 111);
            this.numRpm.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numRpm.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numRpm.Name = "numRpm";
            this.numRpm.Size = new System.Drawing.Size(120, 20);
            this.numRpm.TabIndex = 11;
            this.numRpm.Value = new decimal(new int[] {
            24000,
            0,
            0,
            0});
            // 
            // labelCycle
            // 
            this.labelCycle.AutoSize = true;
            this.labelCycle.Location = new System.Drawing.Point(11, 135);
            this.labelCycle.Margin = new System.Windows.Forms.Padding(3, 7, 3, 3);
            this.labelCycle.Name = "labelCycle";
            this.labelCycle.Size = new System.Drawing.Size(92, 10);
            this.labelCycle.TabIndex = 12;
            this.labelCycle.Text = "Sendezyklus [ms]:";
            // 
            // numCycle
            // 
            this.numCycle.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numCycle.Location = new System.Drawing.Point(201, 131);
            this.numCycle.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.numCycle.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numCycle.Name = "numCycle";
            this.numCycle.Size = new System.Drawing.Size(120, 20);
            this.numCycle.TabIndex = 13;
            this.numCycle.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // labelTimeout
            // 
            this.labelTimeout.AutoSize = true;
            this.labelTimeout.Location = new System.Drawing.Point(11, 155);
            this.labelTimeout.Margin = new System.Windows.Forms.Padding(3, 7, 3, 3);
            this.labelTimeout.Name = "labelTimeout";
            this.labelTimeout.Size = new System.Drawing.Size(109, 10);
            this.labelTimeout.TabIndex = 14;
            this.labelTimeout.Text = "Antwort-Timeout [ms]:";
            // 
            // numTimeout
            // 
            this.numTimeout.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numTimeout.Location = new System.Drawing.Point(201, 151);
            this.numTimeout.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.numTimeout.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numTimeout.Name = "numTimeout";
            this.numTimeout.Size = new System.Drawing.Size(120, 20);
            this.numTimeout.TabIndex = 15;
            this.numTimeout.Value = new decimal(new int[] {
            250,
            0,
            0,
            0});
            // 
            // checkShow
            // 
            this.checkShow.AutoSize = true;
            this.checkShow.Location = new System.Drawing.Point(201, 171);
            this.checkShow.Name = "checkShow";
            this.checkShow.Size = new System.Drawing.Size(218, 14);
            this.checkShow.TabIndex = 16;
            this.checkShow.Text = "Fenster beim Start von UCCNC anzeigen";
            this.checkShow.UseVisualStyleBackColor = true;
            // 
            // labelHelp
            // 
            this.labelHelp.AutoSize = true;
            this.table.SetColumnSpan(this.labelHelp, 2);
            this.labelHelp.Location = new System.Drawing.Point(11, 198);
            this.labelHelp.Margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
            this.labelHelp.MaximumSize = new System.Drawing.Size(420, 0);
            this.labelHelp.Name = "labelHelp";
            this.labelHelp.Size = new System.Drawing.Size(417, 7);
            this.labelHelp.TabIndex = 17;
            this.labelHelp.Text = resources.GetString("labelHelp.Text");
            // 
            // okPanel
            // 
            this.okPanel.AutoSize = true;
            this.okPanel.Controls.Add(this.buttonCancel);
            this.okPanel.Controls.Add(this.buttonOk);
            this.okPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.okPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.okPanel.Location = new System.Drawing.Point(0, 372);
            this.okPanel.Name = "okPanel";
            this.okPanel.Padding = new System.Windows.Forms.Padding(8);
            this.okPanel.Size = new System.Drawing.Size(460, 48);
            this.okPanel.TabIndex = 0;
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(351, 11);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(90, 26);
            this.buttonCancel.TabIndex = 0;
            this.buttonCancel.Text = "Abbrechen";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonOk
            // 
            this.buttonOk.Location = new System.Drawing.Point(255, 11);
            this.buttonOk.Name = "buttonOk";
            this.buttonOk.Size = new System.Drawing.Size(90, 26);
            this.buttonOk.TabIndex = 1;
            this.buttonOk.Text = "Speichern";
            this.buttonOk.UseVisualStyleBackColor = true;
            this.buttonOk.Click += new System.EventHandler(this.buttonOk_Click);
            // 
            // ConfigForm
            // 
            this.AcceptButton = this.buttonOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(460, 420);
            this.Controls.Add(this.okPanel);
            this.Controls.Add(this.table);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConfigForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sinamics V20 - Einstellungen";
            this.TopMost = true;
            this.table.ResumeLayout(false);
            this.table.PerformLayout();
            this.portPanel.ResumeLayout(false);
            this.portPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAddress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRpm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCycle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
            this.okPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel table;
        private System.Windows.Forms.Label labelPort;
        private System.Windows.Forms.FlowLayoutPanel portPanel;
        private System.Windows.Forms.ComboBox comboPort;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Label labelBaud;
        private System.Windows.Forms.ComboBox comboBaud;
        private System.Windows.Forms.Label labelParity;
        private System.Windows.Forms.ComboBox comboParity;
        private System.Windows.Forms.Label labelStop;
        private System.Windows.Forms.ComboBox comboStop;
        private System.Windows.Forms.Label labelAddress;
        private System.Windows.Forms.NumericUpDown numAddress;
        private System.Windows.Forms.Label labelRpm;
        private System.Windows.Forms.NumericUpDown numRpm;
        private System.Windows.Forms.Label labelCycle;
        private System.Windows.Forms.NumericUpDown numCycle;
        private System.Windows.Forms.Label labelTimeout;
        private System.Windows.Forms.NumericUpDown numTimeout;
        private System.Windows.Forms.CheckBox checkShow;
        private System.Windows.Forms.Label labelHelp;
        private System.Windows.Forms.FlowLayoutPanel okPanel;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonOk;
    }
}

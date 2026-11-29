namespace Plugins
{
    partial class PluginForm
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
            this.components = new System.ComponentModel.Container();
            this.statusPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelConnCaption = new System.Windows.Forms.Label();
            this.labelConn = new System.Windows.Forms.Label();
            this.labelPortCaption = new System.Windows.Forms.Label();
            this.labelPort = new System.Windows.Forms.Label();
            this.labelUccncCaption = new System.Windows.Forms.Label();
            this.labelUccnc = new System.Windows.Forms.Label();
            this.labelSentCaption = new System.Windows.Forms.Label();
            this.labelSent = new System.Windows.Forms.Label();
            this.labelStateCaption = new System.Windows.Forms.Label();
            this.labelState = new System.Windows.Forms.Label();
            this.labelCountsCaption = new System.Windows.Forms.Label();
            this.labelCounts = new System.Windows.Forms.Label();
            this.buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.buttonSettings = new System.Windows.Forms.Button();
            this.buttonScan = new System.Windows.Forms.Button();
            this.buttonAck = new System.Windows.Forms.Button();
            this.buttonCopy = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonOpenFile = new System.Windows.Forms.Button();
            this.checkVerbose = new System.Windows.Forms.CheckBox();
            this.logBox = new System.Windows.Forms.TextBox();
            this.updateTimer = new System.Windows.Forms.Timer(this.components);
            this.statusPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // statusPanel
            //
            this.statusPanel.AutoSize = true;
            this.statusPanel.ColumnCount = 2;
            this.statusPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.statusPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.statusPanel.Controls.Add(this.labelConnCaption, 0, 0);
            this.statusPanel.Controls.Add(this.labelConn, 1, 0);
            this.statusPanel.Controls.Add(this.labelPortCaption, 0, 1);
            this.statusPanel.Controls.Add(this.labelPort, 1, 1);
            this.statusPanel.Controls.Add(this.labelUccncCaption, 0, 2);
            this.statusPanel.Controls.Add(this.labelUccnc, 1, 2);
            this.statusPanel.Controls.Add(this.labelSentCaption, 0, 3);
            this.statusPanel.Controls.Add(this.labelSent, 1, 3);
            this.statusPanel.Controls.Add(this.labelStateCaption, 0, 4);
            this.statusPanel.Controls.Add(this.labelState, 1, 4);
            this.statusPanel.Controls.Add(this.labelCountsCaption, 0, 5);
            this.statusPanel.Controls.Add(this.labelCounts, 1, 5);
            this.statusPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.statusPanel.Location = new System.Drawing.Point(0, 0);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Padding = new System.Windows.Forms.Padding(6);
            this.statusPanel.RowCount = 6;
            this.statusPanel.Size = new System.Drawing.Size(760, 132);
            this.statusPanel.TabIndex = 0;
            //
            // labels
            //
            this.labelConnCaption.AutoSize = true;
            this.labelConnCaption.Text = "Verbindung:";
            this.labelConnCaption.Margin = new System.Windows.Forms.Padding(3);
            this.labelConn.AutoSize = true;
            this.labelConn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.labelConn.Text = "-";
            this.labelConn.Margin = new System.Windows.Forms.Padding(3);
            this.labelPortCaption.AutoSize = true;
            this.labelPortCaption.Text = "Schnittstelle:";
            this.labelPortCaption.Margin = new System.Windows.Forms.Padding(3);
            this.labelPort.AutoSize = true;
            this.labelPort.Text = "-";
            this.labelPort.Margin = new System.Windows.Forms.Padding(3);
            this.labelUccncCaption.AutoSize = true;
            this.labelUccncCaption.Text = "UCCNC:";
            this.labelUccncCaption.Margin = new System.Windows.Forms.Padding(3);
            this.labelUccnc.AutoSize = true;
            this.labelUccnc.Text = "-";
            this.labelUccnc.Margin = new System.Windows.Forms.Padding(3);
            this.labelSentCaption.AutoSize = true;
            this.labelSentCaption.Text = "Gesendet:";
            this.labelSentCaption.Margin = new System.Windows.Forms.Padding(3);
            this.labelSent.AutoSize = true;
            this.labelSent.Text = "-";
            this.labelSent.Margin = new System.Windows.Forms.Padding(3);
            this.labelStateCaption.AutoSize = true;
            this.labelStateCaption.Text = "V20 meldet:";
            this.labelStateCaption.Margin = new System.Windows.Forms.Padding(3);
            this.labelState.AutoSize = true;
            this.labelState.Text = "-";
            this.labelState.Margin = new System.Windows.Forms.Padding(3);
            this.labelCountsCaption.AutoSize = true;
            this.labelCountsCaption.Text = "Statistik:";
            this.labelCountsCaption.Margin = new System.Windows.Forms.Padding(3);
            this.labelCounts.AutoSize = true;
            this.labelCounts.Text = "-";
            this.labelCounts.Margin = new System.Windows.Forms.Padding(3);
            //
            // buttonPanel
            //
            this.buttonPanel.AutoSize = true;
            this.buttonPanel.Controls.Add(this.buttonSettings);
            this.buttonPanel.Controls.Add(this.buttonScan);
            this.buttonPanel.Controls.Add(this.buttonAck);
            this.buttonPanel.Controls.Add(this.buttonCopy);
            this.buttonPanel.Controls.Add(this.buttonClear);
            this.buttonPanel.Controls.Add(this.buttonOpenFile);
            this.buttonPanel.Controls.Add(this.checkVerbose);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonPanel.Location = new System.Drawing.Point(0, 132);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Padding = new System.Windows.Forms.Padding(6, 0, 6, 4);
            this.buttonPanel.Size = new System.Drawing.Size(760, 33);
            this.buttonPanel.TabIndex = 1;
            //
            // buttonSettings
            //
            this.buttonSettings.AutoSize = true;
            this.buttonSettings.Name = "buttonSettings";
            this.buttonSettings.Text = "Einstellungen...";
            this.buttonSettings.UseVisualStyleBackColor = true;
            this.buttonSettings.Click += new System.EventHandler(this.buttonSettings_Click);
            //
            // buttonScan
            //
            this.buttonScan.AutoSize = true;
            this.buttonScan.Name = "buttonScan";
            this.buttonScan.Text = "Einstellungen suchen";
            this.buttonScan.UseVisualStyleBackColor = true;
            this.buttonScan.Click += new System.EventHandler(this.buttonScan_Click);
            //
            // buttonAck
            //
            this.buttonAck.AutoSize = true;
            this.buttonAck.Name = "buttonAck";
            this.buttonAck.Text = "Fehler quittieren";
            this.buttonAck.UseVisualStyleBackColor = true;
            this.buttonAck.Click += new System.EventHandler(this.buttonAck_Click);
            //
            // buttonCopy
            //
            this.buttonCopy.AutoSize = true;
            this.buttonCopy.Name = "buttonCopy";
            this.buttonCopy.Text = "Log kopieren";
            this.buttonCopy.UseVisualStyleBackColor = true;
            this.buttonCopy.Click += new System.EventHandler(this.buttonCopy_Click);
            //
            // buttonClear
            //
            this.buttonClear.AutoSize = true;
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Text = "Log leeren";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            //
            // buttonOpenFile
            //
            this.buttonOpenFile.AutoSize = true;
            this.buttonOpenFile.Name = "buttonOpenFile";
            this.buttonOpenFile.Text = "Log-Datei oeffnen";
            this.buttonOpenFile.UseVisualStyleBackColor = true;
            this.buttonOpenFile.Click += new System.EventHandler(this.buttonOpenFile_Click);
            //
            // checkVerbose
            //
            this.checkVerbose.AutoSize = true;
            this.checkVerbose.Margin = new System.Windows.Forms.Padding(8, 7, 3, 3);
            this.checkVerbose.Name = "checkVerbose";
            this.checkVerbose.Text = "Alle Telegramme loggen (Hex)";
            this.checkVerbose.UseVisualStyleBackColor = true;
            this.checkVerbose.CheckedChanged += new System.EventHandler(this.checkVerbose_CheckedChanged);
            //
            // logBox
            //
            this.logBox.BackColor = System.Drawing.Color.White;
            this.logBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logBox.Font = new System.Drawing.Font("Consolas", 9F);
            this.logBox.Multiline = true;
            this.logBox.Name = "logBox";
            this.logBox.ReadOnly = true;
            this.logBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.logBox.WordWrap = false;
            this.logBox.TabIndex = 2;
            //
            // updateTimer
            //
            this.updateTimer.Interval = 250;
            this.updateTimer.Tick += new System.EventHandler(this.updateTimer_Tick);
            //
            // PluginForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 520);
            this.Controls.Add(this.logBox);
            this.Controls.Add(this.buttonPanel);
            this.Controls.Add(this.statusPanel);
            this.MinimumSize = new System.Drawing.Size(500, 300);
            this.Name = "PluginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sinamics V20 Spindel";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PluginForm_FormClosing);
            this.Load += new System.EventHandler(this.PluginForm_Load);
            this.statusPanel.ResumeLayout(false);
            this.statusPanel.PerformLayout();
            this.buttonPanel.ResumeLayout(false);
            this.buttonPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel statusPanel;
        private System.Windows.Forms.Label labelConnCaption;
        private System.Windows.Forms.Label labelConn;
        private System.Windows.Forms.Label labelPortCaption;
        private System.Windows.Forms.Label labelPort;
        private System.Windows.Forms.Label labelUccncCaption;
        private System.Windows.Forms.Label labelUccnc;
        private System.Windows.Forms.Label labelSentCaption;
        private System.Windows.Forms.Label labelSent;
        private System.Windows.Forms.Label labelStateCaption;
        private System.Windows.Forms.Label labelState;
        private System.Windows.Forms.Label labelCountsCaption;
        private System.Windows.Forms.Label labelCounts;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Button buttonSettings;
        private System.Windows.Forms.Button buttonScan;
        private System.Windows.Forms.Button buttonAck;
        private System.Windows.Forms.Button buttonCopy;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button buttonOpenFile;
        private System.Windows.Forms.CheckBox checkVerbose;
        private System.Windows.Forms.TextBox logBox;
        private System.Windows.Forms.Timer updateTimer;
    }
}

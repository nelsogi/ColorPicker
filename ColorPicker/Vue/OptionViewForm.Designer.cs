namespace ColorPicker
{
    partial class OptionViewForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlTitleBar = new System.Windows.Forms.Panel();
            this.btnHide = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.hotkeyButton1 = new ColorPicker.HotkeyButton();
            this.lblHotkey = new System.Windows.Forms.Label();
            this.lblHotkeyStatus = new System.Windows.Forms.Label();
            this.lblFormat = new System.Windows.Forms.Label();
            this.cmbFormat = new System.Windows.Forms.ComboBox();
            this.lblHistorySize = new System.Windows.Forms.Label();
            this.numHistorySize = new System.Windows.Forms.NumericUpDown();
            this.btnClearHistory = new System.Windows.Forms.Button();
            this.pnlTitleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHistorySize)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTitleBar
            //
            this.pnlTitleBar.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.pnlTitleBar.Controls.Add(this.btnHide);
            this.pnlTitleBar.Controls.Add(this.label1);
            this.pnlTitleBar.Controls.Add(this.label2);
            this.pnlTitleBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTitleBar.Location = new System.Drawing.Point(0, 226);
            this.pnlTitleBar.Name = "pnlTitleBar";
            this.pnlTitleBar.Size = new System.Drawing.Size(515, 40);
            this.pnlTitleBar.TabIndex = 7;
            //
            // btnHide
            //
            this.btnHide.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnHide.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnHide.FlatAppearance.BorderSize = 0;
            this.btnHide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHide.Font = new System.Drawing.Font("MV Boli", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHide.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnHide.Location = new System.Drawing.Point(434, 0);
            this.btnHide.Margin = new System.Windows.Forms.Padding(5);
            this.btnHide.Name = "btnHide";
            this.btnHide.Padding = new System.Windows.Forms.Padding(1);
            this.btnHide.Size = new System.Drawing.Size(81, 40);
            this.btnHide.TabIndex = 2;
            this.btnHide.Text = "Hide";
            this.btnHide.UseVisualStyleBackColor = true;
            this.btnHide.Click += new System.EventHandler(this.btnHide_Click);
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MV Boli", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(4, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "ColorPicker";
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MV Boli", 9.75F);
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(5, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "By Nelson ";
            //
            // lblHotkey
            //
            this.lblHotkey.AutoSize = true;
            this.lblHotkey.Font = new System.Drawing.Font("MV Boli", 9.75F);
            this.lblHotkey.Location = new System.Drawing.Point(20, 24);
            this.lblHotkey.Name = "lblHotkey";
            this.lblHotkey.Size = new System.Drawing.Size(130, 17);
            this.lblHotkey.TabIndex = 0;
            this.lblHotkey.Text = "Raccourci pipette :";
            //
            // hotkeyButton1
            //
            this.hotkeyButton1.Location = new System.Drawing.Point(220, 18);
            this.hotkeyButton1.Name = "hotkeyButton1";
            this.hotkeyButton1.Size = new System.Drawing.Size(270, 30);
            this.hotkeyButton1.TabIndex = 1;
            this.hotkeyButton1.HotkeyChanged += new System.EventHandler(this.hotkeyButton1_HotkeyChanged);
            this.hotkeyButton1.CaptureStarted += new System.EventHandler(this.hotkeyButton1_CaptureStarted);
            this.hotkeyButton1.CaptureEnded += new System.EventHandler(this.hotkeyButton1_CaptureEnded);
            //
            // lblHotkeyStatus
            //
            this.lblHotkeyStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblHotkeyStatus.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHotkeyStatus.Location = new System.Drawing.Point(220, 51);
            this.lblHotkeyStatus.Name = "lblHotkeyStatus";
            this.lblHotkeyStatus.Size = new System.Drawing.Size(280, 30);
            this.lblHotkeyStatus.TabIndex = 2;
            this.lblHotkeyStatus.Text = "Cliquez puis tapez la combinaison. Retour arrière = aucun raccourci.";
            //
            // lblFormat
            //
            this.lblFormat.AutoSize = true;
            this.lblFormat.Font = new System.Drawing.Font("MV Boli", 9.75F);
            this.lblFormat.Location = new System.Drawing.Point(20, 93);
            this.lblFormat.Name = "lblFormat";
            this.lblFormat.Size = new System.Drawing.Size(101, 17);
            this.lblFormat.TabIndex = 3;
            this.lblFormat.Text = "Format copié :";
            //
            // cmbFormat
            //
            this.cmbFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFormat.FormattingEnabled = true;
            this.cmbFormat.Items.AddRange(new object[] {
            "HEX   #FF8800",
            "RGB   rgb(255, 136, 0)",
            "HSL   hsl(32, 100%, 50%)"});
            this.cmbFormat.Location = new System.Drawing.Point(220, 91);
            this.cmbFormat.Name = "cmbFormat";
            this.cmbFormat.Size = new System.Drawing.Size(270, 21);
            this.cmbFormat.TabIndex = 4;
            this.cmbFormat.SelectedIndexChanged += new System.EventHandler(this.cmbFormat_SelectedIndexChanged);
            //
            // lblHistorySize
            //
            this.lblHistorySize.AutoSize = true;
            this.lblHistorySize.Font = new System.Drawing.Font("MV Boli", 9.75F);
            this.lblHistorySize.Location = new System.Drawing.Point(20, 135);
            this.lblHistorySize.Name = "lblHistorySize";
            this.lblHistorySize.Size = new System.Drawing.Size(172, 17);
            this.lblHistorySize.TabIndex = 5;
            this.lblHistorySize.Text = "Couleurs dans l\'historique :";
            //
            // numHistorySize
            //
            this.numHistorySize.Location = new System.Drawing.Point(220, 133);
            this.numHistorySize.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numHistorySize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numHistorySize.Name = "numHistorySize";
            this.numHistorySize.Size = new System.Drawing.Size(80, 20);
            this.numHistorySize.TabIndex = 6;
            this.numHistorySize.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numHistorySize.ValueChanged += new System.EventHandler(this.numHistorySize_ValueChanged);
            //
            // btnClearHistory
            //
            this.btnClearHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearHistory.Location = new System.Drawing.Point(220, 172);
            this.btnClearHistory.Name = "btnClearHistory";
            this.btnClearHistory.Size = new System.Drawing.Size(150, 30);
            this.btnClearHistory.TabIndex = 8;
            this.btnClearHistory.Text = "Vider l\'historique";
            this.btnClearHistory.UseVisualStyleBackColor = true;
            this.btnClearHistory.Click += new System.EventHandler(this.btnClearHistory_Click);
            //
            // OptionViewForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(515, 266);
            this.Controls.Add(this.btnClearHistory);
            this.Controls.Add(this.numHistorySize);
            this.Controls.Add(this.lblHistorySize);
            this.Controls.Add(this.cmbFormat);
            this.Controls.Add(this.lblFormat);
            this.Controls.Add(this.lblHotkeyStatus);
            this.Controls.Add(this.lblHotkey);
            this.Controls.Add(this.hotkeyButton1);
            this.Controls.Add(this.pnlTitleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "OptionViewForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Options";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OptionViewForm_FormClosing);
            this.pnlTitleBar.ResumeLayout(false);
            this.pnlTitleBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHistorySize)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitleBar;
        private System.Windows.Forms.Button btnHide;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private HotkeyButton hotkeyButton1;
        private System.Windows.Forms.Label lblHotkey;
        private System.Windows.Forms.Label lblHotkeyStatus;
        private System.Windows.Forms.Label lblFormat;
        private System.Windows.Forms.ComboBox cmbFormat;
        private System.Windows.Forms.Label lblHistorySize;
        private System.Windows.Forms.NumericUpDown numHistorySize;
        private System.Windows.Forms.Button btnClearHistory;
    }
}

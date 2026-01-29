using System;
using System.Drawing;
using System.Windows.Forms;

namespace ColorPicker
{
    public partial class HotkeyButton : UserControl
    {
        private Button btnHotkey;
        private TextBox txtCapture;
        private bool capturing = false;
        private Keys currentHotkey = Keys.None;

        public HotkeyButton()
        {
            InitializeComponent();
            UpdateButtonText();
        }

        private void InitializeComponent()
        {
            btnHotkey = new Button { Dock = DockStyle.Fill, Text = "Aucun", FlatStyle = FlatStyle.Flat };
            txtCapture = new TextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.LightYellow, BorderStyle = BorderStyle.FixedSingle, Visible = false };
            this.Controls.Add(btnHotkey);
            this.Controls.Add(txtCapture);

            btnHotkey.Click += BtnHotkey_Click;
            txtCapture.KeyDown += TxtCapture_KeyDown;
            txtCapture.KeyUp += TxtCapture_KeyUp;
            txtCapture.Enter += (s, e) => { capturing = true; txtCapture.Text = "Tapez votre raccourci..."; };
        }

        private void BtnHotkey_Click(object sender, EventArgs e)
        {
            capturing = true;
            txtCapture.Visible = true;
            txtCapture.Focus();
            btnHotkey.Visible = false;
        }

        private void TxtCapture_KeyDown(object sender, KeyEventArgs e)
        {
            currentHotkey = e.KeyData;  // Capture toute combinaison Keys
            UpdateCaptureText();
            e.Handled = true;  // Empêche propagation
            e.SuppressKeyPress = true;
        }

        private void TxtCapture_KeyUp(object sender, KeyEventArgs e)
        {
            if (!e.Control && !e.Alt && !e.Shift && e.KeyCode != Keys.None)
            {
                FinishCapture();
            }
        }

        private void UpdateCaptureText()
        {
            txtCapture.Text = currentHotkey.ToString().Replace("Control", "Ctrl").Replace("Menu", "Alt");
        }

        private void FinishCapture()
        {
            capturing = false;
            txtCapture.Visible = false;
            btnHotkey.Visible = true;
            btnHotkey.Focus();
            UpdateButtonText();
        }

        private void UpdateButtonText()
        {
            btnHotkey.Text = currentHotkey == Keys.None ? "Aucun" : currentHotkey.ToString().Replace("Control", "Ctrl").Replace("Menu", "Alt");
        }

        // Propriété publique pour utiliser le raccourci
        public Keys Hotkey { get { return currentHotkey; } set { currentHotkey = value; UpdateButtonText(); } }

        // Méthode pour vérifier si une KeyData match
        public bool IsHotkey(KeyEventArgs e)
        {
            return e.KeyData == currentHotkey;
        }
    }
}
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Button that lets the user record a keyboard shortcut.
    /// Click → type the shortcut (Escape = cancel, Backspace/Delete = no shortcut).
    /// A modifier (Ctrl, Alt, Shift) is required, except for the F1-F24 keys.
    /// </summary>
    [DesignerCategory("Code")]
    public class HotkeyButton : UserControl
    {
        private const string PromptText = "Tapez le raccourci... (Échap = annuler)";

        private ModernButton btnHotkey;
        private TextBox txtCapture;
        private bool capturing = false;
        private Keys currentHotkey = Keys.None;

        /// <summary>
        /// Raised when the user recorded a new shortcut
        /// </summary>
        public event EventHandler HotkeyChanged;

        /// <summary>
        /// Raised when the capture starts
        /// </summary>
        public event EventHandler CaptureStarted;

        /// <summary>
        /// Raised when the capture ends (validated or cancelled)
        /// </summary>
        public event EventHandler CaptureEnded;

        public HotkeyButton()
        {
            InitializeComponent();
            UpdateButtonText();
        }

        private void InitializeComponent()
        {
            btnHotkey = new ModernButton { Dock = DockStyle.Fill, Text = "Aucun", Font = Theme.BoldFont };
            txtCapture = new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                ShortcutsEnabled = false,
                TextAlign = HorizontalAlignment.Center,
                Font = Theme.BodyFont
            };
            this.Controls.Add(btnHotkey);
            this.Controls.Add(txtCapture);

            btnHotkey.Click += BtnHotkey_Click;
            txtCapture.PreviewKeyDown += (s, e) => e.IsInputKey = true; // receive Tab, arrows, etc.
            txtCapture.KeyDown += TxtCapture_KeyDown;
            txtCapture.KeyUp += TxtCapture_KeyUp;
            txtCapture.Leave += (s, e) => CancelCapture();

            ApplyTheme();
        }

        /// <summary>
        /// Current shortcut (Keys.None = no shortcut)
        /// </summary>
        [DefaultValue(Keys.None)]
        public Keys Hotkey
        {
            get { return currentHotkey; }
            set { currentHotkey = value; UpdateButtonText(); }
        }

        public void ApplyTheme()
        {
            BackColor = Theme.Current.Background;
            txtCapture.BackColor = Theme.Current.Surface;
            txtCapture.ForeColor = Theme.Current.Accent;
            btnHotkey.Invalidate();
        }

        /// <summary>
        /// Check if a KeyData matches the shortcut
        /// </summary>
        public bool IsHotkey(KeyEventArgs e)
        {
            return e.KeyData == currentHotkey;
        }

        private void BtnHotkey_Click(object sender, EventArgs e)
        {
            capturing = true;
            CaptureStarted?.Invoke(this, EventArgs.Empty);

            txtCapture.Text = PromptText;
            txtCapture.Visible = true;
            btnHotkey.Visible = false;
            txtCapture.Focus();
        }

        private void TxtCapture_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;  // Empêche propagation
            e.SuppressKeyPress = true;

            if (!capturing)
            {
                return;
            }

            Keys keyCode = e.KeyCode;
            Keys modifiers = e.Modifiers;

            if (modifiers == Keys.None && keyCode == Keys.Escape)
            {
                CancelCapture();
                return;
            }

            if (modifiers == Keys.None && (keyCode == Keys.Back || keyCode == Keys.Delete))
            {
                FinishCapture(Keys.None);
                return;
            }

            if (HotkeyText.IsModifierKey(keyCode))
            {
                // Only modifiers pressed for now: show them and wait for the key
                txtCapture.Text = HotkeyText.ToText(modifiers) + " + ...";
                return;
            }

            if (modifiers == Keys.None && !HotkeyText.IsFunctionKey(keyCode))
            {
                txtCapture.Text = "Ajoutez Ctrl, Alt ou Shift";
                return;
            }

            FinishCapture(keyCode | modifiers);
        }

        private void TxtCapture_KeyUp(object sender, KeyEventArgs e)
        {
            if (capturing && e.Modifiers == Keys.None && HotkeyText.IsModifierKey(e.KeyCode))
            {
                txtCapture.Text = PromptText;
            }
        }

        private void FinishCapture(Keys hotkey)
        {
            bool changed = hotkey != currentHotkey;
            currentHotkey = hotkey;
            EndCapture();

            if (changed)
            {
                HotkeyChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void CancelCapture()
        {
            if (capturing)
            {
                EndCapture();
            }
        }

        private void EndCapture()
        {
            capturing = false;
            btnHotkey.Visible = true;
            txtCapture.Visible = false;
            btnHotkey.Focus();
            UpdateButtonText();
            CaptureEnded?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateButtonText()
        {
            btnHotkey.Text = HotkeyText.ToText(currentHotkey);
        }
    }
}

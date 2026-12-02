using System;
using System.Drawing;
using System.Windows.Forms;

namespace ColorPicker
{
    public partial class OptionViewForm : Form
    {
        private const string HotkeyHelp = "Cliquez puis tapez la combinaison. Retour arrière = aucun raccourci.";

        private OptionControler _optionControler;

        // True while the controls are filled from the settings (ignore change events)
        private bool _loading;

        public OptionViewForm(OptionControler optionControler)
        {
            InitializeComponent();
            _optionControler = optionControler;
        }

        /// <summary>
        /// Fill the controls with the current settings
        /// </summary>
        public void LoadSettings(AppSettings settings)
        {
            _loading = true;
            try
            {
                hotkeyButton1.Hotkey = settings.PickHotkey;
                cmbFormat.SelectedIndex = (int)settings.CopyFormat;
                numHistorySize.Value = Math.Max(numHistorySize.Minimum, Math.Min(numHistorySize.Maximum, settings.MaxHistory));
                SetHotkeyStatus(HotkeyHelp, false);
            }
            finally
            {
                _loading = false;
            }
        }

        private void SetHotkeyStatus(string text, bool isError)
        {
            lblHotkeyStatus.Text = text;
            lblHotkeyStatus.ForeColor = isError ? Color.Firebrick : SystemColors.GrayText;
        }

        private void hotkeyButton1_CaptureStarted(object sender, EventArgs e)
        {
            _optionControler.BeginHotkeyCapture();
        }

        private void hotkeyButton1_CaptureEnded(object sender, EventArgs e)
        {
            _optionControler.EndHotkeyCapture();
        }

        private void hotkeyButton1_HotkeyChanged(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            Keys wanted = hotkeyButton1.Hotkey;
            if (_optionControler.ChangeHotkey(wanted))
            {
                SetHotkeyStatus(wanted == Keys.None ? "Raccourci désactivé." : "Raccourci enregistré.", false);
            }
            else
            {
                SetHotkeyStatus($"{HotkeyText.ToText(wanted)} est déjà utilisé par une autre application.", true);
                RestoreCurrentHotkey();
            }
        }

        private void RestoreCurrentHotkey()
        {
            _loading = true;
            hotkeyButton1.Hotkey = _optionControler.CurrentHotkey;
            _loading = false;
        }

        private void cmbFormat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loading && cmbFormat.SelectedIndex >= 0)
            {
                _optionControler.ChangeCopyFormat((CopyFormat)cmbFormat.SelectedIndex);
            }
        }

        private void numHistorySize_ValueChanged(object sender, EventArgs e)
        {
            if (!_loading)
            {
                _optionControler.ChangeMaxHistory((int)numHistorySize.Value);
            }
        }

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                this,
                "Supprimer toutes les couleurs de l'historique ?",
                "Vider l'historique",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                _optionControler.ClearHistory();
            }
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void OptionViewForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Alt+F4 would dispose the form: hide it instead so it can be shown again
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
        }
    }
}

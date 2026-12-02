using System.Windows.Forms;

namespace ColorPicker
{
    public class OptionControler
    {
        private MainControler _mainControler;
        private FormControler _formControler;

        private OptionViewForm _optionView;

        public OptionControler(MainControler mainControler, FormControler formControler)
        {
            _mainControler = mainControler;
            _formControler = formControler;
            _optionView = new OptionViewForm(this);
        }

        public bool IsOptionFormVisible => _optionView.Visible;

        public Keys CurrentHotkey => _mainControler.Settings.PickHotkey;

        public void ShowOptionForm()
        {
            _optionView.LoadSettings(_mainControler.Settings);
            _optionView.Show();
            _optionView.BringToFront();
            _optionView.Activate();
        }

        public void HideOptionForm()
        {
            _optionView.Hide();
        }

        /// <summary>
        /// Return false if the shortcut is already used by another application
        /// </summary>
        public bool ChangeHotkey(Keys hotkey)
        {
            return _mainControler.TrySetHotkey(hotkey);
        }

        /// <summary>
        /// Called when the user starts typing a new shortcut: the current one must not trigger the picker
        /// </summary>
        public void BeginHotkeyCapture()
        {
            _mainControler.SuspendHotkey();
        }

        public void EndHotkeyCapture()
        {
            _mainControler.ResumeHotkey();
        }

        public void ChangeCopyFormat(CopyFormat format)
        {
            _mainControler.Settings.CopyFormat = format;
            _mainControler.SaveSettings();
        }

        public void ChangeMaxHistory(int maxHistory)
        {
            _mainControler.Settings.MaxHistory = maxHistory;
            _mainControler.SaveSettings();
            _formControler.ApplyHistoryLimit();
        }

        public void ClearHistory()
        {
            _formControler.ClearHistory();
        }
    }
}

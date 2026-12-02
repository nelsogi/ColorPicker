using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ColorPicker
{
    public class OptionControler
    {
        private const string ProjectUrl = "https://github.com/nelsogi/ColorPicker";

        private MainControler _mainControler;
        private FormControler _formControler;

        private OptionsForm _optionView;

        public OptionControler(MainControler mainControler, FormControler formControler)
        {
            _mainControler = mainControler;
            _formControler = formControler;
            _optionView = new OptionsForm(this);
        }

        public bool IsOptionFormVisible => _optionView.Visible;

        public Keys CurrentHotkey => _mainControler.Settings.PickHotkey;

        public void ShowOptionForm()
        {
            _optionView.LoadSettings(_mainControler.Settings, StartupManager.IsEnabled());
            _optionView.Show();
            _optionView.BringToFront();
            _optionView.Activate();
        }

        public void HideOptionForm()
        {
            _optionView.Hide();
        }

        #region Hotkey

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

        #endregion

        #region Picker & appearance

        public void ChangeCopyFormat(CopyFormat format)
        {
            _mainControler.Settings.CopyFormat = format;
            _mainControler.SaveSettings();
        }

        public void ChangeLensZoom(int zoom)
        {
            _mainControler.Settings.LensZoom = zoom;
            _mainControler.SaveSettings();
        }

        public void ChangeSampleSize(int size)
        {
            _mainControler.Settings.SampleSize = size;
            _mainControler.SaveSettings();
        }

        public void ChangeTheme(ThemeMode mode)
        {
            _mainControler.ChangeTheme(mode);
        }

        #endregion

        #region History

        public void ChangeMaxHistory(int maxHistory)
        {
            _mainControler.Settings.MaxHistory = maxHistory;
            _mainControler.SaveSettings();
            _formControler.ApplyHistoryLimit();
        }

        public void ClearHistory(IWin32Window owner)
        {
            _formControler.ClearHistory(owner);
        }

        #endregion

        #region System

        /// <summary>
        /// Return false if the setting could not be changed
        /// </summary>
        public bool SetStartWithWindows(bool enabled)
        {
            if (StartupManager.SetEnabled(enabled))
            {
                return true;
            }

            MessageBox.Show(_optionView, "Impossible de modifier le lancement au démarrage.", "ColorPicker",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        public void ChangeCheckForUpdates(bool enabled)
        {
            _mainControler.Settings.CheckForUpdates = enabled;
            _mainControler.SaveSettings();
        }

        public Task<string> CheckForUpdatesNow()
        {
            return _mainControler.CheckForUpdatesAsync(manual: true);
        }

        public void OpenProjectPage()
        {
            _formControler.OpenUrl(ProjectUrl);
        }

        #endregion
    }
}

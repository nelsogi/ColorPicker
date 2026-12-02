using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ColorPicker
{
    public class MainControler
    {
        private AppContext _appContext;
        private FormControler _formControler;
        private OverlayFormControler _overlayFormControler;
        private GlobalHotkey _hotkey;
        private bool _picking;

        public MainControler(AppContext appContext)
        {
            _appContext = appContext;
            Settings = AppSettings.Load();
            Theme.Apply(Settings.Theme);

            _hotkey = new GlobalHotkey();
            _hotkey.Pressed += (s, e) => StartPick();

            _formControler = new FormControler(this);
            _overlayFormControler = new OverlayFormControler(this);
        }

        /// <summary>
        /// User preferences
        /// </summary>
        public AppSettings Settings { get; }

        public async void Run()
        {
            if (!_hotkey.Register(Settings.PickHotkey))
            {
                _formControler.ShowNotification(
                    "Raccourci indisponible",
                    $"Le raccourci {HotkeyText.ToText(Settings.PickHotkey)} est déjà utilisé par une autre application. Changez-le dans les options.",
                    ToolTipIcon.Warning);
            }

            _formControler.UpdateHotkeyHint();

            if (Settings.CheckForUpdates)
            {
                // Do not slow down the start of Windows
                await Task.Delay(TimeSpan.FromSeconds(10));
                await CheckForUpdatesAsync(manual: false);
            }
        }

        #region Picker

        /// <summary>
        /// Open the picker overlay and handle the selected color
        /// </summary>
        public async void StartPick()
        {
            if (_picking)
            {
                return;
            }

            _picking = true;
            try
            {
                // Hide our own windows so they are not in the screenshot
                await _formControler.PrepareForPick();

                PickResult result = _overlayFormControler.PickColor(Settings.CopyFormat, Settings.LensZoom, Settings.SampleSize);

                // Remember the zoom / area chosen in the magnifier
                if (result.PixelSize != Settings.LensZoom || result.SampleSize != Settings.SampleSize)
                {
                    Settings.LensZoom = result.PixelSize;
                    Settings.SampleSize = result.SampleSize;
                    Settings.Save();
                }

                if (result.Color.HasValue)
                {
                    _formControler.OnColorPicked(result.Color.Value);
                }
            }
            finally
            {
                _picking = false;
            }
        }

        #endregion

        #region Hotkey

        /// <summary>
        /// Change the global shortcut. Return false (and keep the old one) if it is not available.
        /// </summary>
        public bool TrySetHotkey(Keys keys)
        {
            if (_hotkey.Register(keys))
            {
                Settings.PickHotkey = keys;
                Settings.Save();
                _formControler.UpdateHotkeyHint();
                return true;
            }

            _hotkey.Register(Settings.PickHotkey);
            return false;
        }

        /// <summary>
        /// Disable the shortcut temporarily (while the user types a new one)
        /// </summary>
        public void SuspendHotkey()
        {
            _hotkey.Unregister();
        }

        public void ResumeHotkey()
        {
            _hotkey.Register(Settings.PickHotkey);
        }

        #endregion

        #region Settings

        public void SaveSettings()
        {
            Settings.Save();
        }

        public void ChangeTheme(ThemeMode mode)
        {
            Settings.Theme = mode;
            Settings.Save();
            Theme.Apply(mode);
        }

        #endregion

        #region Updates

        /// <summary>
        /// Look for a new version on GitHub. Return a message for the user.
        /// </summary>
        public async Task<string> CheckForUpdatesAsync(bool manual)
        {
            UpdateInfo update;
            try
            {
                update = await UpdateChecker.GetNewerVersionAsync();
            }
            catch (Exception)
            {
                // Network errors, GitHub unavailable, unexpected answer...: the check is best effort
                return "Impossible de vérifier les mises à jour (pas de connexion ?).";
            }

            if (update == null)
            {
                _formControler.HideUpdate();
                return "ColorPicker est à jour (version " + UpdateChecker.CurrentDisplayVersion + ").";
            }

            // Notify only once per version at startup; always when the user asked
            bool notify = manual || Settings.NotifiedVersion != update.DisplayVersion;
            _formControler.ShowUpdate(update, notify && !manual);

            if (!manual && notify)
            {
                Settings.NotifiedVersion = update.DisplayVersion;
                Settings.Save();
            }

            return "La version " + update.DisplayVersion + " est disponible.";
        }

        #endregion

        public void Exit()
        {
            _hotkey.Dispose();
            _formControler.Shutdown();
            Application.Exit();
            _appContext.ExitApp();
        }
    }
}

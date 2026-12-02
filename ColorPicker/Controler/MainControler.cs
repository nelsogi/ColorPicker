using System;
using System.Drawing;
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

            _hotkey = new GlobalHotkey();
            _hotkey.Pressed += (s, e) => StartPick();

            _formControler = new FormControler(this);
            _overlayFormControler = new OverlayFormControler(this);
        }

        /// <summary>
        /// User preferences
        /// </summary>
        public AppSettings Settings { get; }

        public void Run()
        {
            _formControler.ShowMainForm();

            if (!_hotkey.Register(Settings.PickHotkey))
            {
                _formControler.ShowNotification(
                    "Raccourci indisponible",
                    $"Le raccourci {HotkeyText.ToText(Settings.PickHotkey)} est déjà utilisé par une autre application. Changez-le dans les options.");
            }

            _formControler.UpdateHotkeyHint();
        }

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

                Color? color = _overlayFormControler.PickColor();
                if (color.HasValue)
                {
                    _formControler.OnColorPicked(color.Value);
                }
            }
            finally
            {
                _picking = false;
            }
        }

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

        public void SaveSettings()
        {
            Settings.Save();
        }

        public void Exit()
        {
            _hotkey.Dispose();
            _formControler.HideTrayIcon();
            Application.Exit();
            _appContext.ExitApp();
        }
    }
}

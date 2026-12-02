using System;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Icon in the notification area with its menu
    /// </summary>
    public sealed class TrayIcon : IDisposable
    {
        private readonly NotifyIcon _icon;
        private readonly ContextMenuStrip _menu;
        private readonly ToolStripMenuItem _pickItem;

        public event EventHandler PickRequested;
        public event EventHandler<MainPage> OpenRequested;
        public event EventHandler OptionsRequested;
        public event EventHandler QuitRequested;
        public event EventHandler BalloonClicked;

        public TrayIcon()
        {
            _menu = ThemedMenuRenderer.CreateMenu();
            _menu.ShowCheckMargin = false;

            _pickItem = new ToolStripMenuItem("Prendre une couleur", null, (s, e) => PickRequested?.Invoke(this, EventArgs.Empty))
            {
                Font = Theme.BoldFont
            };
            _menu.Items.Add(_pickItem);
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add("Couleur actuelle", null, (s, e) => OpenRequested?.Invoke(this, MainPage.Color));
            _menu.Items.Add("Historique", null, (s, e) => OpenRequested?.Invoke(this, MainPage.History));
            _menu.Items.Add("Favoris", null, (s, e) => OpenRequested?.Invoke(this, MainPage.Favorites));
            _menu.Items.Add("Outils", null, (s, e) => OpenRequested?.Invoke(this, MainPage.Tools));
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add("Options…", null, (s, e) => OptionsRequested?.Invoke(this, EventArgs.Empty));
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add("Quitter", null, (s, e) => QuitRequested?.Invoke(this, EventArgs.Empty));

            _icon = new NotifyIcon
            {
                Icon = AppIcon.Get(),
                Text = "ColorPicker",
                ContextMenuStrip = _menu,
                Visible = true
            };

            _icon.MouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    OpenRequested?.Invoke(this, MainPage.Color);
                }
            };
            _icon.BalloonTipClicked += (s, e) => BalloonClicked?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Display the global shortcut in the menu and the tooltip (null = no shortcut)
        /// </summary>
        public void SetHotkeyText(string hotkey)
        {
            _pickItem.ShortcutKeyDisplayString = hotkey;

            string text = hotkey == null ? "ColorPicker" : "ColorPicker (" + hotkey + ")";
            _icon.Text = text.Length > 63 ? "ColorPicker" : text; // Windows limit: 63 characters
        }

        public void ShowBalloon(string title, string text, ToolTipIcon icon)
        {
            _icon.ShowBalloonTip(5000, title, text, icon);
        }

        public void Dispose()
        {
            _icon.Visible = false;
            _icon.Dispose();
            _menu.Dispose();
        }
    }
}

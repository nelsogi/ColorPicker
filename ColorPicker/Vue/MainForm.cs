using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ColorPicker
{
    public enum MainPage
    {
        Color = 0,
        History = 1,
        Favorites = 2,
        Tools = 3
    }

    /// <summary>
    /// Main window, shown above the tray icon
    /// </summary>
    [DesignerCategory("Code")]
    public class MainForm : ThemedWindow
    {
        private static readonly string[] PageTitles = { "Couleur", "Historique", "Favoris", "Outils" };

        private readonly FormControler _controler;
        private readonly ToolTip _toolTip;

        private readonly Panel _updateBanner;
        private readonly Label _updateLabel;
        private string _updateUrl;

        private readonly ModernButton[] _navButtons = new ModernButton[4];
        private readonly PageBase[] _pages = new PageBase[4];
        private readonly Panel _pageHost;
        private readonly Label _status;
        private readonly Timer _statusTimer;
        private bool _statusIsError;

        private MainPage _currentPage = MainPage.Color;
        private int _keepOpenCount;

        public MainForm(FormControler controler) : base("ColorPicker")
        {
            _controler = controler;
            _toolTip = new ToolTip { InitialDelay = 400, ReshowDelay = 100, AutoPopDelay = 15000 };

            StartPosition = FormStartPosition.Manual;
            Size = new Size(360, 580);
            TopMost = true;

            BuildHeader();

            Body.Padding = new Padding(0);

            #region Update banner

            _updateBanner = new Panel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(14, 6, 8, 6), Visible = false }
                .WithRole(ThemeRole.Surface);
            _updateLabel = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = Theme.BoldFont };
            var download = new ModernButton { Text = "Télécharger", Kind = ButtonKind.Primary, Font = Theme.SmallFont, Dock = DockStyle.Right, Width = 92 };
            download.Click += (s, e) => _controler.OpenUrl(_updateUrl);
            var dismiss = new ModernButton { Text = "✕", Kind = ButtonKind.Ghost, Font = Theme.SymbolFont, Dock = DockStyle.Right, Width = 30 };
            dismiss.Click += (s, e) => _updateBanner.Visible = false;
            _updateBanner.Controls.Add(_updateLabel);
            _updateBanner.Controls.Add(download);
            _updateBanner.Controls.Add(dismiss);
            dismiss.BringToFront();
            _updateLabel.BringToFront();

            #endregion

            #region Navigation

            var nav = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(12, 4, 12, 2), WrapContents = false };
            for (int i = 0; i < _navButtons.Length; i++)
            {
                MainPage page = (MainPage)i;
                _navButtons[i] = new ModernButton
                {
                    Text = PageTitles[i],
                    Kind = ButtonKind.Ghost,
                    Size = new Size(80, 34),
                    Margin = new Padding(0, 0, i < 3 ? 4 : 0, 0),
                    TabStop = false
                };
                _navButtons[i].Click += (s, e) => ShowPage(page);
                nav.Controls.Add(_navButtons[i]);
            }

            #endregion

            #region Pages

            _pageHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 8, 12, 0) };
            _pages[0] = new ColorPage(controler, _toolTip);
            _pages[1] = new HistoryPage(controler, _toolTip);
            _pages[2] = new FavoritesPage(controler, _toolTip);
            _pages[3] = new ToolsPage(controler, _toolTip);
            foreach (PageBase page in _pages)
            {
                page.Visible = false;
                _pageHost.Controls.Add(page);
            }

            #endregion

            #region Status bar

            _status = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                Padding = new Padding(14, 0, 14, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = Theme.SmallFont,
                AutoEllipsis = true
            }.WithRole(ThemeRole.Manual);
            _statusTimer = new Timer { Interval = 3500 };
            _statusTimer.Tick += (s, e) => ResetStatus();

            #endregion

            Body.Controls.Add(_pageHost);
            Body.Controls.Add(_status);
            Body.Controls.Add(nav);
            Body.Controls.Add(_updateBanner);

            ShowPage(MainPage.Color);
            ResetStatus();
        }

        private void BuildHeader()
        {
            var logoHolder = new Panel { Dock = DockStyle.Left, Width = 34, Padding = new Padding(0, 11, 10, 11) };
            var logo = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = Properties.Resources.colorPickerIcon
            };
            logoHolder.Controls.Add(logo);
            EnableDrag(logo);
            EnableDrag(logoHolder);

            var optionsHolder = new Panel { Dock = DockStyle.Right, Width = 38, Padding = new Padding(0, 8, 4, 8) };
            var optionsButton = new ModernButton
            {
                Kind = ButtonKind.Ghost,
                Text = "⚙",
                Font = new Font("Segoe UI Symbol", 12F),
                Dock = DockStyle.Fill,
                TabStop = false
            };
            optionsButton.Click += (s, e) => _controler.ShowOptions();
            optionsHolder.Controls.Add(optionsButton);
            _toolTip.SetToolTip(optionsButton, "Options");
            _toolTip.SetToolTip(CloseButton, "Masquer (l'application reste dans la barre système)");

            // Dock order: index 0 = Fill (title), then the side panels
            Header.Controls.Add(logoHolder);
            Header.Controls.Add(optionsHolder);
            Header.Controls.SetChildIndex(optionsHolder, 1);
            Header.Controls.SetChildIndex(logoHolder, 1);
        }

        protected override bool AllowDrag => false;

        protected override void OnCloseButtonClick()
        {
            Hide();
        }

        #region Called by the controler

        /// <summary>
        /// Show the window above the notification area
        /// </summary>
        public void ShowWindow(MainPage? page = null)
        {
            Rectangle area = Screen.FromPoint(Cursor.Position).WorkingArea;
            Location = new Point(area.Right - Width - 12, area.Bottom - Height - 12);

            if (page.HasValue)
            {
                ShowPage(page.Value);
            }

            RefreshAll();
            Show();
            Activate();
        }

        public void ShowPage(MainPage page)
        {
            _currentPage = page;
            for (int i = 0; i < _pages.Length; i++)
            {
                bool selected = i == (int)page;
                _navButtons[i].Selected = selected;
                _pages[i].Visible = selected;
            }
            _pages[(int)page].RefreshContent();
        }

        public void RefreshAll()
        {
            foreach (PageBase page in _pages)
            {
                page.RefreshContent();
            }
        }

        public void ShowStatus(string text, bool isError = false)
        {
            _status.Text = text;
            _statusIsError = isError;
            ApplyStatusColors();
            _statusTimer.Stop();
            _statusTimer.Start();
        }

        private void ResetStatus()
        {
            _statusTimer.Stop();
            _statusIsError = false;
            _status.Text = "ColorPicker " + UpdateChecker.CurrentDisplayVersion + "  ·  Échap pour masquer";
            ApplyStatusColors();
        }

        private void ApplyStatusColors()
        {
            _status.ForeColor = _statusIsError ? Theme.Current.Danger : Theme.Current.TextMuted;
            _status.BackColor = Theme.Current.Background;
        }

        public void ShowUpdate(UpdateInfo info)
        {
            _updateUrl = info.Url;
            _updateLabel.Text = "Version " + info.DisplayVersion + " disponible";
            _updateBanner.Visible = true;
        }

        public void HideUpdate()
        {
            _updateBanner.Visible = false;
        }

        /// <summary>
        /// Keep the window visible while a dialog is open (it normally hides when it loses focus)
        /// </summary>
        public IDisposable KeepOpen()
        {
            _keepOpenCount++;
            return new Releaser(() => _keepOpenCount--);
        }

        private sealed class Releaser : IDisposable
        {
            private Action _release;
            public Releaser(Action release) { _release = release; }
            public void Dispose()
            {
                _release?.Invoke();
                _release = null;
            }
        }

        #endregion

        public override void ApplyTheme()
        {
            base.ApplyTheme();
            foreach (PageBase page in _pages)
            {
                page.ApplyTheme();
            }
            _updateLabel.ForeColor = Theme.Current.Accent;
            ApplyStatusColors();
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if (_keepOpenCount == 0)
            {
                Hide();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Alt+F4 must not destroy the window (the application keeps running in the tray)
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
            base.OnFormClosing(e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Hide();
                return true;
            }

            // Ctrl+1..4: pages
            if ((keyData & Keys.Control) == Keys.Control)
            {
                Keys key = keyData & Keys.KeyCode;
                if (key >= Keys.D1 && key <= Keys.D4)
                {
                    ShowPage((MainPage)(key - Keys.D1));
                    return true;
                }

                // Ctrl+C copies the current color (except in a text box)
                if (key == Keys.C && !(ActiveControl is TextBox) && (keyData & (Keys.Shift | Keys.Alt)) == 0)
                {
                    _controler.CopyColor(_controler.CurrentColor);
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _statusTimer.Dispose();
                _toolTip.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

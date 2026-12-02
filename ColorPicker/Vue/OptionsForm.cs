using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Options window. Every change is applied and saved immediately.
    /// </summary>
    [DesignerCategory("Code")]
    public class OptionsForm : ThemedWindow
    {
        private const int RowWidth = 404;
        private const int LabelWidth = 170;
        private const int FieldWidth = 220;
        private const string HotkeyHelp = "Cliquez puis tapez la combinaison. Retour arrière = aucun raccourci.";

        private readonly OptionControler _controler;

        private readonly HotkeyButton _hotkey;
        private readonly Label _hotkeyStatus;
        private readonly ThemedComboBox _format;
        private readonly ThemedComboBox _zoom;
        private readonly ThemedComboBox _sample;
        private readonly ThemedComboBox _theme;
        private readonly ThemedComboBox _historySize;
        private readonly System.Collections.Generic.List<int> _historyValues = new System.Collections.Generic.List<int> { 10, 25, 50, 100, 200, 500 };
        private readonly CheckBox _startup;
        private readonly CheckBox _checkUpdates;
        private readonly ModernButton _checkNow;
        private readonly Label _updateStatus;

        // True while the controls are filled from the settings (ignore change events)
        private bool _loading;

        public OptionsForm(OptionControler controler) : base("Options")
        {
            _controler = controler;

            StartPosition = FormStartPosition.CenterScreen;
            // Tall enough to avoid scrolling on usual screens
            Size = new Size(452, Math.Min(730, Screen.PrimaryScreen.WorkingArea.Height - 40));
            TopMost = true;

            var layout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            #region Pipette

            layout.Controls.Add(Section("Pipette", first: true));

            _hotkey = new HotkeyButton { Size = new Size(FieldWidth, 32) };
            _hotkey.CaptureStarted += (s, e) => _controler.BeginHotkeyCapture();
            _hotkey.CaptureEnded += (s, e) => _controler.EndHotkeyCapture();
            _hotkey.HotkeyChanged += Hotkey_Changed;
            layout.Controls.Add(Row("Raccourci clavier", _hotkey));

            _hotkeyStatus = new Label
            {
                AutoSize = false,
                Size = new Size(FieldWidth, 32),
                Font = Theme.SmallFont,
                Margin = new Padding(LabelWidth, 0, 0, 4)
            }.WithRole(ThemeRole.Manual);
            layout.Controls.Add(_hotkeyStatus);

            _format = Combo("HEX   #FF8800", "RGB   rgb(255, 136, 0)", "HSL   hsl(32, 100%, 50%)");
            _format.SelectedIndexChanged += (s, e) => { if (!_loading) _controler.ChangeCopyFormat((CopyFormat)_format.SelectedIndex); };
            layout.Controls.Add(Row("Format copié", _format));

            _zoom = Combo(AppSettings.LensZoomLevels.Select(z => "×" + z).ToArray());
            _zoom.SelectedIndexChanged += (s, e) => { if (!_loading) _controler.ChangeLensZoom(AppSettings.LensZoomLevels[_zoom.SelectedIndex]); };
            layout.Controls.Add(Row("Zoom de la loupe", _zoom));

            _sample = Combo("1 pixel", "Moyenne 3 × 3 pixels", "Moyenne 5 × 5 pixels");
            _sample.SelectedIndexChanged += (s, e) => { if (!_loading) _controler.ChangeSampleSize(AppSettings.SampleSizes[_sample.SelectedIndex]); };
            layout.Controls.Add(Row("Zone mesurée", _sample));

            layout.Controls.Add(Hint("Dans la pipette : molette = zoom, touches 1 / 3 / 5 = zone mesurée."));

            #endregion

            #region Apparence

            layout.Controls.Add(Section("Apparence"));
            _theme = Combo("Comme Windows", "Clair", "Sombre");
            _theme.SelectedIndexChanged += (s, e) => { if (!_loading) _controler.ChangeTheme((ThemeMode)_theme.SelectedIndex); };
            layout.Controls.Add(Row("Thème", _theme));

            #endregion

            #region Historique

            layout.Controls.Add(Section("Historique"));
            _historySize = new ThemedComboBox { Size = new Size(FieldWidth, 24) };
            _historySize.SelectedIndexChanged += (s, e) =>
            {
                if (!_loading && _historySize.SelectedIndex >= 0)
                {
                    _controler.ChangeMaxHistory(_historyValues[_historySize.SelectedIndex]);
                }
            };
            layout.Controls.Add(Row("Couleurs conservées", _historySize));

            var clear = new ModernButton { Text = "Vider l'historique", Kind = ButtonKind.Danger, Size = new Size(150, 30) };
            clear.Click += (s, e) => _controler.ClearHistory(this);
            layout.Controls.Add(Row("", clear));

            #endregion

            #region Système

            layout.Controls.Add(Section("Système"));
            _startup = new CheckBox { Text = "Lancer ColorPicker au démarrage de Windows", AutoSize = true, Margin = new Padding(0, 4, 0, 4) };
            _startup.CheckedChanged += (s, e) =>
            {
                if (!_loading && !_controler.SetStartWithWindows(_startup.Checked))
                {
                    _loading = true;
                    _startup.Checked = !_startup.Checked;
                    _loading = false;
                }
            };
            layout.Controls.Add(_startup);

            _checkUpdates = new CheckBox { Text = "Vérifier les mises à jour au démarrage", AutoSize = true, Margin = new Padding(0, 4, 0, 4) };
            _checkUpdates.CheckedChanged += (s, e) => { if (!_loading) _controler.ChangeCheckForUpdates(_checkUpdates.Checked); };
            layout.Controls.Add(_checkUpdates);

            _checkNow = new ModernButton { Text = "Vérifier maintenant", Size = new Size(150, 30), Margin = new Padding(0, 6, 10, 0) };
            _checkNow.Click += CheckNow_Click;
            _updateStatus = new Label { AutoSize = false, Size = new Size(RowWidth - 166, 34), Font = Theme.SmallFont, TextAlign = ContentAlignment.MiddleLeft }
                .WithRole(ThemeRole.Muted);
            var updateRow = new FlowLayoutPanel { Size = new Size(RowWidth, 40), WrapContents = false, Margin = new Padding(0) };
            updateRow.Controls.Add(_checkNow);
            updateRow.Controls.Add(_updateStatus);
            layout.Controls.Add(updateRow);

            #endregion

            var about = new LinkLabel
            {
                Text = "ColorPicker " + UpdateChecker.CurrentDisplayVersion + "  ·  par Nelson Rossi  ·  GitHub",
                AutoSize = false,
                Size = new Size(RowWidth, 30),
                TextAlign = ContentAlignment.BottomLeft,
                Font = Theme.SmallFont,
                Margin = new Padding(0, 14, 0, 0)
            };
            about.LinkArea = new LinkArea(about.Text.Length - 6, 6);
            about.LinkClicked += (s, e) => _controler.OpenProjectPage();
            layout.Controls.Add(about);

            Body.Controls.Add(layout);
        }

        #region Construction helpers

        private static Label Section(string title, bool first = false)
        {
            Label label = SectionLabel(title, RowWidth);
            if (first)
            {
                label.Margin = new Padding(0, 0, 0, 4);
            }
            return label;
        }

        private static Control Row(string title, Control field)
        {
            var row = new Panel { Size = new Size(RowWidth, Math.Max(32, field.Height) + 4), Margin = new Padding(0, 0, 0, 2) };
            var label = new Label
            {
                Text = title,
                AutoSize = false,
                Location = new Point(0, 0),
                Size = new Size(LabelWidth - 6, row.Height),
                TextAlign = ContentAlignment.MiddleLeft
            };
            field.Location = new Point(LabelWidth, (row.Height - field.Height) / 2);
            row.Controls.Add(label);
            row.Controls.Add(field);
            return row;
        }

        private static Label Hint(string text)
        {
            return MutedLabel(text, RowWidth, 20);
        }

        private static ThemedComboBox Combo(params string[] items)
        {
            var combo = new ThemedComboBox { Size = new Size(FieldWidth, 24) };
            combo.Items.AddRange(items);
            return combo;
        }

        #endregion

        /// <summary>
        /// Fill the controls with the current settings
        /// </summary>
        public void LoadSettings(AppSettings settings, bool startWithWindows)
        {
            _loading = true;
            try
            {
                _hotkey.Hotkey = settings.PickHotkey;
                _format.SelectedIndex = (int)settings.CopyFormat;
                _zoom.SelectedIndex = Math.Max(0, Array.IndexOf(AppSettings.LensZoomLevels, settings.LensZoom));
                _sample.SelectedIndex = Math.Max(0, Array.IndexOf(AppSettings.SampleSizes, settings.SampleSize));
                _theme.SelectedIndex = (int)settings.Theme;
                // The saved value may not be one of the presets (manually edited file)
                if (!_historyValues.Contains(settings.MaxHistory))
                {
                    _historyValues.Add(settings.MaxHistory);
                    _historyValues.Sort();
                }
                _historySize.Items.Clear();
                _historySize.Items.AddRange(_historyValues.Select(v => (object)(v + " couleurs")).ToArray());
                _historySize.SelectedIndex = _historyValues.IndexOf(settings.MaxHistory);
                _startup.Checked = startWithWindows;
                _checkUpdates.Checked = settings.CheckForUpdates;
                SetHotkeyStatus(HotkeyHelp, false);
            }
            finally
            {
                _loading = false;
            }
        }

        private void SetHotkeyStatus(string text, bool isError)
        {
            _hotkeyStatus.Text = text;
            _hotkeyStatus.ForeColor = isError ? Theme.Current.Danger : Theme.Current.TextMuted;
            _hotkeyStatus.BackColor = Color.Transparent;
        }

        private void Hotkey_Changed(object sender, EventArgs e)
        {
            if (_loading)
            {
                return;
            }

            Keys wanted = _hotkey.Hotkey;
            if (_controler.ChangeHotkey(wanted))
            {
                SetHotkeyStatus(wanted == Keys.None ? "Raccourci désactivé." : "Raccourci enregistré.", false);
            }
            else
            {
                SetHotkeyStatus($"{HotkeyText.ToText(wanted)} est déjà utilisé par une autre application.", true);
                _loading = true;
                _hotkey.Hotkey = _controler.CurrentHotkey;
                _loading = false;
            }
        }

        private async void CheckNow_Click(object sender, EventArgs e)
        {
            _checkNow.Enabled = false;
            _updateStatus.Text = "Vérification…";
            try
            {
                _updateStatus.Text = await _controler.CheckForUpdatesNow();
            }
            finally
            {
                if (!IsDisposed)
                {
                    _checkNow.Enabled = true;
                }
            }
        }

        public override void ApplyTheme()
        {
            base.ApplyTheme();
            bool error = _hotkeyStatus.ForeColor == Theme.DarkPalette.Danger || _hotkeyStatus.ForeColor == Theme.LightPalette.Danger;
            SetHotkeyStatus(_hotkeyStatus.Text, error);
        }

        protected override void OnCloseButtonClick()
        {
            Hide();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Escape is used by the shortcut recorder to cancel: do not hide the window then
            if (keyData == Keys.Escape && !(ActiveControl is HotkeyButton))
            {
                Hide();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Alt+F4 would dispose the form: hide it instead so it can be shown again
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
            base.OnFormClosing(e);
        }
    }
}

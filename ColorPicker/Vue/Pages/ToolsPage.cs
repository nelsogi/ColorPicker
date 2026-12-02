using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Color tools: manual input, shades, harmonies and contrast checker
    /// </summary>
    [DesignerCategory("Code")]
    public class ToolsPage : PageBase
    {
        // Width of the rows (leaves room for the vertical scrollbar)
        private const int W = 284;

        private const string InputHelp = "Ex. : #FF8800, rgb(255, 136, 0), hsl(32, 100%, 50%)";

        private readonly FlowLayoutPanel _layout;

        // Manual input
        private readonly TextBox _input;
        private readonly ColorSwatch _inputPreview;
        private readonly ModernButton _useButton;
        private readonly Label _inputHelp;

        // Shades & harmonies
        private readonly Label _basedOn;
        private readonly FlowLayoutPanel _shades;
        private readonly FlowLayoutPanel _complementary;
        private readonly FlowLayoutPanel _analogous;
        private readonly FlowLayoutPanel _triadic;

        // Contrast
        private readonly TextBox _foreground;
        private readonly TextBox _background;
        private readonly ColorSwatch _foregroundSwatch;
        private readonly ColorSwatch _backgroundSwatch;
        private readonly Panel _contrastPreview;
        private readonly Label _contrastSample;
        private readonly Label _ratioLabel;
        private readonly Label[] _badges = new Label[4];

        private string _lastCurrentHex;

        public ToolsPage(FormControler controler, ToolTip toolTip) : base(controler, toolTip)
        {
            _layout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            #region Manual input

            _layout.Controls.Add(FirstSection(Section("Saisir une couleur")));

            var inputRow = Row(32);
            _input = new TextBox { Location = new Point(0, 4), Width = 140, Font = Theme.MonoFont };
            _input.TextChanged += (s, e) => UpdateInput();
            _input.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    UseInput();
                }
            };
            _inputPreview = new ColorSwatch { Location = new Point(146, 2), Size = new Size(44, 28), Interactive = false, Cursor = Cursors.Default };
            _useButton = new ModernButton { Text = "Utiliser", Kind = ButtonKind.Primary, Location = new Point(196, 2), Size = new Size(86, 28) };
            _useButton.Click += (s, e) => UseInput();
            inputRow.Controls.AddRange(new Control[] { _input, _inputPreview, _useButton });
            _layout.Controls.Add(inputRow);

            _inputHelp = new Label { AutoSize = false, Size = new Size(W, 18), Font = Theme.SmallFont, Text = InputHelp }
                .WithRole(ThemeRole.Manual);
            _layout.Controls.Add(_inputHelp);

            #endregion

            #region Shades & harmonies

            _layout.Controls.Add(Section("Nuances"));
            _basedOn = new Label { AutoSize = false, Size = new Size(W, 18), Font = Theme.SmallFont }.WithRole(ThemeRole.Muted);
            _layout.Controls.Add(_basedOn);

            _shades = new FlowLayoutPanel { Size = new Size(W, 36), WrapContents = false, Margin = new Padding(0, 2, 0, 0) };
            _layout.Controls.Add(_shades);

            _layout.Controls.Add(Section("Harmonies"));
            _complementary = HarmonyRow("Complémentaire");
            _analogous = HarmonyRow("Analogues");
            _triadic = HarmonyRow("Triadiques");

            #endregion

            #region Contrast

            _layout.Controls.Add(Section("Contraste (WCAG)"));

            _foreground = ContrastInput("Texte", out _foregroundSwatch);
            _background = ContrastInput("Fond", out _backgroundSwatch);
            _background.Text = "#FFFFFF";

            var swapRow = Row(32);
            var swap = new ModernButton { Text = "⇅  Inverser", Font = Theme.SmallFont, Location = new Point(52, 2), Size = new Size(100, 28) };
            swap.Click += (s, e) =>
            {
                string fore = _foreground.Text;
                _foreground.Text = _background.Text;
                _background.Text = fore;
            };
            var useCurrent = new ModernButton { Text = "Couleur actuelle", Font = Theme.SmallFont, Location = new Point(158, 2), Size = new Size(124, 28) };
            useCurrent.Click += (s, e) =>
            {
                if (Controler.CurrentColor != null)
                {
                    _foreground.Text = Controler.CurrentColor.Hex;
                }
            };
            toolTip.SetToolTip(useCurrent, "Utiliser la couleur actuelle comme couleur du texte");
            swapRow.Controls.Add(swap);
            swapRow.Controls.Add(useCurrent);
            _layout.Controls.Add(swapRow);

            _contrastPreview = new Panel { Size = new Size(W, 52), Margin = new Padding(0, 6, 0, 4) }.WithRole(ThemeRole.Manual);
            _contrastSample = new Label
            {
                Text = "Aa  Exemple de texte",
                Font = new Font("Segoe UI Semibold", 13F),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            }.WithRole(ThemeRole.Manual);
            _contrastPreview.Controls.Add(_contrastSample);
            _layout.Controls.Add(_contrastPreview);

            _ratioLabel = new Label { AutoSize = false, Size = new Size(W, 30), Font = Theme.TitleFont, TextAlign = ContentAlignment.MiddleLeft };
            _layout.Controls.Add(_ratioLabel);

            var badges = new FlowLayoutPanel { Size = new Size(W, 44), Margin = new Padding(0, 0, 0, 12) };
            string[] names = { "AA", "AAA", "AA grand texte", "AAA grand texte" };
            for (int i = 0; i < _badges.Length; i++)
            {
                _badges[i] = new Label
                {
                    Tag = names[i],
                    AutoSize = true,
                    Font = Theme.SmallFont,
                    Margin = new Padding(0, 2, 12, 2)
                }.WithRole(ThemeRole.Manual);
                badges.Controls.Add(_badges[i]);
            }
            toolTip.SetToolTip(badges, "AA : 4,5:1 (texte normal), 3:1 (grand texte)\nAAA : 7:1 (texte normal), 4,5:1 (grand texte)");
            _layout.Controls.Add(badges);

            #endregion

            Controls.Add(_layout);
            UpdateInput();
        }

        #region Construction helpers

        private static Control FirstSection(Control label)
        {
            label.Margin = new Padding(0, 2, 0, 4);
            return label;
        }

        private static Label Section(string text)
        {
            Label label = CreateSectionLabel(text);
            label.Width = W;
            return label;
        }

        private static Panel Row(int height)
        {
            return new Panel { Size = new Size(W, height), Margin = new Padding(0, 0, 0, 2) };
        }

        private FlowLayoutPanel HarmonyRow(string title)
        {
            var row = Row(34);
            var label = new Label
            {
                Text = title,
                AutoSize = false,
                Location = new Point(0, 0),
                Size = new Size(104, 34),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = Theme.SmallFont
            }.WithRole(ThemeRole.Muted);

            var swatches = new FlowLayoutPanel { Location = new Point(106, 0), Size = new Size(W - 106, 34), WrapContents = false };
            row.Controls.Add(label);
            row.Controls.Add(swatches);
            _layout.Controls.Add(row);
            return swatches;
        }

        private TextBox ContrastInput(string title, out ColorSwatch swatch)
        {
            var row = Row(32);
            var label = new Label
            {
                Text = title,
                AutoSize = false,
                Location = new Point(0, 0),
                Size = new Size(50, 32),
                TextAlign = ContentAlignment.MiddleLeft
            }.WithRole(ThemeRole.Muted);

            var input = new TextBox { Location = new Point(52, 4), Width = 174, Font = Theme.MonoFont };
            input.TextChanged += (s, e) => UpdateContrast();

            swatch = new ColorSwatch { Location = new Point(234, 2), Size = new Size(48, 28), Interactive = false, Cursor = Cursors.Default };

            row.Controls.AddRange(new Control[] { label, input, swatch });
            _layout.Controls.Add(row);
            return input;
        }

        private ColorSwatch SmallSwatch(Color color, int width)
        {
            var swatch = new ColorSwatch { SwatchColor = color, Size = new Size(width, 32), Margin = new Padding(0, 0, 2, 0), Radius = 5 };
            swatch.Click += (s, e) => Controler.CopyColor(ColorPicked.FromColor(color));
            ToolTip.SetToolTip(swatch, ColorFormatter.AllFormats(color) + "\n\nClic : copier");
            return swatch;
        }

        #endregion

        public override void RefreshContent()
        {
            ColorPicked current = Controler.CurrentColor;
            string currentHex = current?.Hex;

            if (currentHex == _lastCurrentHex)
            {
                return;
            }
            _lastCurrentHex = currentHex;

            ClearControls(_shades);
            ClearControls(_complementary);
            ClearControls(_analogous);
            ClearControls(_triadic);

            if (current == null)
            {
                _basedOn.Text = "Prenez une couleur pour voir ses nuances et harmonies.";
            }
            else
            {
                Color color = current.ToColor();
                _basedOn.Text = "À partir de la couleur actuelle " + current.Hex;

                foreach (Color shade in ColorMath.Shades(color, 9))
                {
                    _shades.Controls.Add(SmallSwatch(shade, 29));
                }

                _complementary.Controls.Add(SmallSwatch(ColorMath.RotateHue(color, 180), 60));
                _analogous.Controls.Add(SmallSwatch(ColorMath.RotateHue(color, -30), 60));
                _analogous.Controls.Add(SmallSwatch(ColorMath.RotateHue(color, 30), 60));
                _triadic.Controls.Add(SmallSwatch(ColorMath.RotateHue(color, 120), 60));
                _triadic.Controls.Add(SmallSwatch(ColorMath.RotateHue(color, 240), 60));

                // The contrast checker follows the current color
                _foreground.Text = current.Hex;
            }

            ApplyTheme();
        }

        public override void ApplyTheme()
        {
            base.ApplyTheme();
            UpdateInput();
            UpdateContrast();
        }

        private void UpdateInput()
        {
            if (_inputHelp == null)
            {
                return; // still in the constructor
            }

            bool empty = string.IsNullOrWhiteSpace(_input.Text);
            bool valid = ColorMath.TryParse(_input.Text, out Color color);

            _inputPreview.SwatchColor = valid ? color : Color.Empty;
            _useButton.Enabled = valid;
            _inputHelp.Text = empty || valid ? InputHelp : "Code couleur non reconnu";
            _inputHelp.ForeColor = empty || valid ? Theme.Current.TextMuted : Theme.Current.Danger;
            _inputHelp.BackColor = Color.Transparent;
        }

        private void UseInput()
        {
            if (ColorMath.TryParse(_input.Text, out Color color))
            {
                Controler.UseColor(ColorPicked.FromColor(color));
                _input.Clear();
            }
        }

        private void UpdateContrast()
        {
            if (_contrastPreview == null)
            {
                return; // still in the constructor
            }

            bool foreOk = ColorMath.TryParse(_foreground.Text, out Color fore);
            bool backOk = ColorMath.TryParse(_background.Text, out Color back);

            _foregroundSwatch.SwatchColor = foreOk ? fore : Color.Empty;
            _backgroundSwatch.SwatchColor = backOk ? back : Color.Empty;

            ThemePalette p = Theme.Current;

            if (!foreOk || !backOk)
            {
                _contrastPreview.BackColor = p.Surface;
                _contrastSample.ForeColor = p.TextMuted;
                _contrastSample.BackColor = Color.Transparent;
                _ratioLabel.Text = "Entrez deux couleurs valides";
                foreach (Label badge in _badges)
                {
                    badge.Text = "";
                }
                return;
            }

            _contrastPreview.BackColor = back;
            _contrastSample.ForeColor = fore;
            _contrastSample.BackColor = Color.Transparent;

            double ratio = ColorMath.ContrastRatio(fore, back);
            _ratioLabel.Text = "Ratio " + ratio.ToString("0.00", CultureInfo.GetCultureInfo("fr-FR")) + " : 1";

            double[] thresholds = { 4.5, 7, 3, 4.5 };
            for (int i = 0; i < _badges.Length; i++)
            {
                bool pass = ratio >= thresholds[i];
                _badges[i].Text = (pass ? "✔ " : "✘ ") + _badges[i].Tag;
                _badges[i].ForeColor = pass ? p.Success : p.Danger;
                _badges[i].BackColor = Color.Transparent;
            }
        }
    }
}

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Current color: big preview, values in every format, pick button
    /// </summary>
    [DesignerCategory("Code")]
    public class ColorPage : PageBase
    {
        private readonly ColorSwatch _preview;
        private readonly Label[] _values = new Label[3];
        private readonly ModernButton[] _copyButtons = new ModernButton[3];
        private readonly ModernButton _pickButton;
        private readonly Label _hotkeyLabel;
        private readonly ModernButton _favoriteButton;

        private static readonly CopyFormat[] Formats = { CopyFormat.Hex, CopyFormat.Rgb, CopyFormat.Hsl };

        public ColorPage(FormControler controler, ToolTip toolTip) : base(controler, toolTip)
        {
            var layout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 0)
            };

            _preview = new ColorSwatch
            {
                Size = new Size(ContentWidth, 116),
                Radius = 10,
                CaptionFont = Theme.BigFont,
                Margin = new Padding(0, 0, 0, 10)
            };
            _preview.Click += (s, e) => Controler.CopyColor(Controler.CurrentColor);
            toolTip.SetToolTip(_preview, "Cliquer pour copier");
            layout.Controls.Add(_preview);

            for (int i = 0; i < Formats.Length; i++)
            {
                layout.Controls.Add(CreateFormatRow(i));
            }

            _pickButton = new ModernButton
            {
                Kind = ButtonKind.Primary,
                Text = "Prendre une couleur",
                Font = Theme.BoldFont,
                Size = new Size(ContentWidth, 40),
                Margin = new Padding(0, 12, 0, 2),
                Radius = 8
            };
            _pickButton.Click += (s, e) => Controler.PickColor();
            layout.Controls.Add(_pickButton);

            _hotkeyLabel = new Label
            {
                AutoSize = false,
                Size = new Size(ContentWidth, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Theme.SmallFont,
                Margin = new Padding(0, 0, 0, 6)
            }.WithRole(ThemeRole.Muted);
            layout.Controls.Add(_hotkeyLabel);

            _favoriteButton = new ModernButton
            {
                Size = new Size(ContentWidth, 34),
                Margin = new Padding(0)
            };
            _favoriteButton.Click += (s, e) => Controler.ToggleFavorite(Controler.CurrentColor);
            layout.Controls.Add(_favoriteButton);

            Controls.Add(layout);
        }

        private Control CreateFormatRow(int index)
        {
            CopyFormat format = Formats[index];

            var row = new Panel { Size = new Size(ContentWidth, 34), Margin = new Padding(0, 0, 0, 4) }.WithRole(ThemeRole.Surface);

            var name = new Label
            {
                Text = ColorFormatter.Name(format),
                Font = Theme.SmallFont,
                AutoSize = false,
                Location = new Point(10, 0),
                Size = new Size(40, 34),
                TextAlign = ContentAlignment.MiddleLeft
            }.WithRole(ThemeRole.Muted);

            _values[index] = new Label
            {
                Font = Theme.MonoFont,
                AutoSize = false,
                Location = new Point(52, 0),
                Size = new Size(176, 34),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            _values[index].Click += (s, e) => Controler.CopyColor(Controler.CurrentColor, format);

            _copyButtons[index] = new ModernButton
            {
                Text = "Copier",
                Kind = ButtonKind.Ghost,
                Font = Theme.SmallFont,
                Location = new Point(ContentWidth - 74, 4),
                Size = new Size(68, 26)
            };
            _copyButtons[index].Click += (s, e) => Controler.CopyColor(Controler.CurrentColor, format);

            row.Controls.Add(name);
            row.Controls.Add(_values[index]);
            row.Controls.Add(_copyButtons[index]);
            return row;
        }

        public override void RefreshContent()
        {
            ColorPicked current = Controler.CurrentColor;
            bool hasColor = current != null;

            if (hasColor)
            {
                Color color = current.ToColor();
                _preview.SwatchColor = color;
                _preview.Caption = current.Hex;
                for (int i = 0; i < Formats.Length; i++)
                {
                    _values[i].Text = ColorFormatter.Format(color, Formats[i]);
                }
            }
            else
            {
                _preview.SwatchColor = Color.Empty;
                _preview.Caption = "Aucune couleur";
                for (int i = 0; i < Formats.Length; i++)
                {
                    _values[i].Text = "—";
                }
            }

            _preview.Interactive = hasColor;
            _preview.Cursor = hasColor ? Cursors.Hand : Cursors.Default;
            foreach (ModernButton button in _copyButtons)
            {
                button.Enabled = hasColor;
            }

            _favoriteButton.Enabled = hasColor;
            bool favorite = hasColor && Controler.IsFavorite(current);
            _favoriteButton.Text = favorite ? "★  Retirer des favoris" : "☆  Ajouter aux favoris";

            string hotkey = Controler.HotkeyText;
            _hotkeyLabel.Text = hotkey == null ? "Aucun raccourci clavier configuré" : "Raccourci : " + hotkey;
        }
    }
}

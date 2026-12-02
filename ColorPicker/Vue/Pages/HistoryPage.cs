using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Grid of the picked colors (most recent first)
    /// </summary>
    [DesignerCategory("Code")]
    public class HistoryPage : PageBase
    {
        private readonly FlowLayoutPanel _grid;
        private readonly Label _countLabel;
        private readonly ModernButton _clearButton;
        private readonly Label _emptyState;
        private readonly ContextMenuStrip _menu;
        private readonly ToolStripMenuItem _favoriteItem;

        private int _renderedRevision = -1;
        private ColorPicked _menuTarget;

        public HistoryPage(FormControler controler, ToolTip toolTip) : base(controler, toolTip)
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 38 };
            _countLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }.WithRole(ThemeRole.Muted);

            _clearButton = new ModernButton
            {
                Text = "Vider",
                Kind = ButtonKind.Danger,
                Font = Theme.SmallFont,
                Size = new Size(70, 28),
                Dock = DockStyle.Right
            };
            _clearButton.Click += (s, e) => Controler.ClearHistory();
            var clearHolder = new Panel { Dock = DockStyle.Right, Width = 70, Padding = new Padding(0, 5, 0, 5) };
            clearHolder.Controls.Add(_clearButton);
            _clearButton.Dock = DockStyle.Fill;

            top.Controls.Add(_countLabel);
            top.Controls.Add(clearHolder);

            _grid = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                Padding = new Padding(0, 2, 0, 0)
            };

            _emptyState = CreateEmptyState("Aucune couleur pour l'instant.\n\nAppuyez sur le raccourci ou sur\n« Prendre une couleur » pour commencer.");

            _menu = ThemedMenuRenderer.CreateMenu();
            AddCopyItems(_menu, () => _menuTarget);
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add("Utiliser comme couleur actuelle", null, (s, e) => Controler.UseColor(_menuTarget));
            _favoriteItem = new ToolStripMenuItem("Ajouter aux favoris", null, (s, e) => Controler.ToggleFavorite(_menuTarget));
            _menu.Items.Add(_favoriteItem);
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add("Supprimer de l'historique", null, (s, e) => Controler.RemoveFromHistory(_menuTarget));
            _menu.Opening += (s, e) =>
            {
                _menuTarget = (_menu.SourceControl as ColorSwatch)?.Tag as ColorPicked;
                if (_menuTarget == null)
                {
                    e.Cancel = true;
                    return;
                }
                _favoriteItem.Text = Controler.IsFavorite(_menuTarget) ? "Retirer des favoris" : "Ajouter aux favoris";
            };

            Controls.Add(_emptyState);
            Controls.Add(_grid);
            Controls.Add(top);
        }

        public override void RefreshContent()
        {
            int count = Controler.HistoryItems.Count;
            _countLabel.Text = count == 0 ? "Historique vide" : count == 1 ? "1 couleur" : count + " couleurs";
            _clearButton.Enabled = count > 0;
            _emptyState.Visible = count == 0;
            _grid.Visible = count > 0;

            if (_renderedRevision == Controler.HistoryRevision)
            {
                UpdateMarks();
                return;
            }
            _renderedRevision = Controler.HistoryRevision;

            _grid.SuspendLayout();
            ClearControls(_grid);

            foreach (ColorPicked color in Controler.HistoryItems.Reverse())
            {
                Color c = color.ToColor();
                var swatch = new ColorSwatch
                {
                    SwatchColor = c,
                    Caption = color.Hex,
                    CaptionFont = Theme.SmallFont,
                    Size = new Size(72, 48),
                    Margin = new Padding(3),
                    Tag = color,
                    ContextMenuStrip = _menu
                };
                swatch.MouseClick += Swatch_MouseClick;
                ToolTip.SetToolTip(swatch, ColorFormatter.AllFormats(c) + "\n\nClic : copier · Clic droit : options");
                _grid.Controls.Add(swatch);
            }

            _grid.ResumeLayout();
            UpdateMarks();
            ApplyTheme();
        }

        /// <summary>
        /// Star on the colors that are also favorites
        /// </summary>
        private void UpdateMarks()
        {
            foreach (ColorSwatch swatch in _grid.Controls.OfType<ColorSwatch>())
            {
                bool favorite = Controler.IsFavorite((ColorPicked)swatch.Tag);
                if (swatch.Marked != favorite)
                {
                    swatch.Marked = favorite;
                    swatch.Invalidate();
                }
            }
        }

        private void Swatch_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Controler.CopyColor((ColorPicked)((Control)sender).Tag);
            }
        }
    }
}

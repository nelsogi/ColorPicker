using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// The user's palette: named colors that can be exported
    /// </summary>
    [DesignerCategory("Code")]
    public class FavoritesPage : PageBase
    {
        private readonly FlowLayoutPanel _list;
        private readonly Label _countLabel;
        private readonly ModernButton _exportButton;
        private readonly Label _emptyState;
        private readonly ContextMenuStrip _menu;
        private readonly ContextMenuStrip _exportMenu;

        private int _renderedRevision = -1;
        private FavoriteColor _menuTarget;

        public FavoritesPage(FormControler controler, ToolTip toolTip) : base(controler, toolTip)
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 38 };
            _countLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }.WithRole(ThemeRole.Muted);

            _exportButton = new ModernButton { Text = "Exporter  ▾", Font = Theme.SmallFont, Dock = DockStyle.Fill };
            var exportHolder = new Panel { Dock = DockStyle.Right, Width = 96, Padding = new Padding(0, 5, 0, 5) };
            exportHolder.Controls.Add(_exportButton);

            top.Controls.Add(_countLabel);
            top.Controls.Add(exportHolder);

            _exportMenu = ThemedMenuRenderer.CreateMenu();
            _exportMenu.Items.Add("Copier en variables CSS", null, (s, e) => Controler.ExportFavorites(ExportKind.Css, toFile: false));
            _exportMenu.Items.Add("Copier en JSON", null, (s, e) => Controler.ExportFavorites(ExportKind.Json, toFile: false));
            _exportMenu.Items.Add(new ToolStripSeparator());
            _exportMenu.Items.Add("Enregistrer en .css…", null, (s, e) => Controler.ExportFavorites(ExportKind.Css, toFile: true));
            _exportMenu.Items.Add("Enregistrer en .json…", null, (s, e) => Controler.ExportFavorites(ExportKind.Json, toFile: true));
            _exportButton.Click += (s, e) => _exportMenu.Show(_exportButton, new Point(0, _exportButton.Height));

            _list = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = false,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(0, 2, 0, 0)
            };

            _emptyState = CreateEmptyState("Aucun favori.\n\nAjoutez la couleur actuelle avec\n« ☆ Ajouter aux favoris », ou depuis\nl'historique (clic droit).");

            _menu = ThemedMenuRenderer.CreateMenu();
            AddCopyItems(_menu, () => _menuTarget?.ToColorPicked());
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add("Renommer…", null, (s, e) => Controler.RenameFavorite(_menuTarget));
            _menu.Items.Add("Utiliser comme couleur actuelle", null, (s, e) => Controler.UseColor(_menuTarget.ToColorPicked()));
            _menu.Items.Add(new ToolStripSeparator());
            _menu.Items.Add("Retirer des favoris", null, (s, e) => Controler.RemoveFavorite(_menuTarget));
            _menu.Opening += (s, e) =>
            {
                _menuTarget = (_menu.SourceControl as ColorSwatch)?.Tag as FavoriteColor;
                e.Cancel = _menuTarget == null;
            };

            Controls.Add(_emptyState);
            Controls.Add(_list);
            Controls.Add(top);
        }

        public override void RefreshContent()
        {
            int count = Controler.FavoriteItems.Count;
            _countLabel.Text = count == 0 ? "Aucun favori" : count == 1 ? "1 favori" : count + " favoris";
            _exportButton.Enabled = count > 0;
            _emptyState.Visible = count == 0;
            _list.Visible = count > 0;

            if (_renderedRevision == Controler.FavoritesRevision)
            {
                return;
            }
            _renderedRevision = Controler.FavoritesRevision;

            _list.SuspendLayout();
            ClearControls(_list);

            foreach (FavoriteColor favorite in Controler.FavoriteItems)
            {
                Color c = new ColorPicked(favorite.Hex, null).ToColor();
                bool named = !string.IsNullOrWhiteSpace(favorite.Name);
                var swatch = new ColorSwatch
                {
                    SwatchColor = c,
                    Caption = named ? favorite.Name : favorite.Hex,
                    SubCaption = named ? favorite.Hex : null,
                    CaptionFont = Theme.BoldFont,
                    Size = new Size(ContentWidth - 6, named ? 48 : 40),
                    Margin = new Padding(0, 0, 0, 6),
                    Tag = favorite,
                    ContextMenuStrip = _menu
                };
                swatch.MouseClick += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        Controler.CopyColor(favorite.ToColorPicked());
                    }
                };
                swatch.DoubleClick += (s, e) => Controler.RenameFavorite(favorite);
                ToolTip.SetToolTip(swatch, ColorFormatter.AllFormats(c) + "\n\nClic : copier · Double-clic : renommer · Clic droit : options");
                _list.Controls.Add(swatch);
            }

            _list.ResumeLayout();
            ApplyTheme();
        }
    }
}

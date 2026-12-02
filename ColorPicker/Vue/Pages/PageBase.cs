using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// A page of the main window (Couleur, Historique, Favoris, Outils)
    /// </summary>
    [DesignerCategory("Code")]
    public abstract class PageBase : UserControl
    {
        /// <summary>
        /// Usable width for the content of a page
        /// </summary>
        public const int ContentWidth = 312;

        protected readonly FormControler Controler;
        protected readonly ToolTip ToolTip;

        protected PageBase(FormControler controler, ToolTip toolTip)
        {
            Controler = controler;
            ToolTip = toolTip;
            Dock = DockStyle.Fill;
            Font = Theme.BodyFont;
        }

        /// <summary>
        /// Update the content from the controler (called after each change)
        /// </summary>
        public abstract void RefreshContent();

        /// <summary>
        /// Recolor the elements whose color depends on the state
        /// </summary>
        public virtual void ApplyTheme()
        {
            Theme.ApplyTo(this);
        }

        /// <summary>
        /// Dispose the controls of a container before rebuilding it (Controls.Clear does not)
        /// </summary>
        protected static void ClearControls(Control container)
        {
            var old = container.Controls.Cast<Control>().ToList();
            container.Controls.Clear();
            foreach (Control control in old)
            {
                control.Dispose();
            }
        }

        protected static Label CreateEmptyState(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Theme.BodyFont,
                Visible = false
            }.WithRole(ThemeRole.Muted);
        }

        protected static Label CreateSectionLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = Theme.SectionFont,
                AutoSize = false,
                Size = new Size(ContentWidth, 24),
                TextAlign = ContentAlignment.BottomLeft,
                Margin = new Padding(0, 12, 0, 4)
            };
        }

        /// <summary>
        /// Menu "Copier en HEX / RGB / HSL" for a color
        /// </summary>
        protected void AddCopyItems(ContextMenuStrip menu, System.Func<ColorPicked> target)
        {
            foreach (CopyFormat format in new[] { CopyFormat.Hex, CopyFormat.Rgb, CopyFormat.Hsl })
            {
                CopyFormat f = format;
                menu.Items.Add("Copier en " + ColorFormatter.Name(f), null, (s, e) => Controler.CopyColor(target(), f));
            }
        }
    }
}

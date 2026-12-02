using System;
using System.Drawing;
using System.Windows.Forms;

namespace ColorPicker
{
    public partial class ColorInstancePanel : UserControl
    {
        private readonly ColorPicked _color;
        private readonly Action<ColorPicked> _onCopy;

        /// <summary>
        /// Visualisation of the picked color
        /// </summary>
        /// <param name="color">Color to display</param>
        /// <param name="onCopy">Called when the user clicks on the panel</param>
        public ColorInstancePanel(ColorPicked color, Action<ColorPicked> onCopy)
        {
            InitializeComponent();

            Region = Region.FromHrgn(frmColorPicker.CreateRoundRectRgn(0, 0, Width, Height, 10, 10));

            _color = color;
            _onCopy = onCopy;

            this.Dock = DockStyle.Top;
            this.Cursor = Cursors.Hand;
            this.BackColor = color.ToColor();
        }

        /// <summary>
        /// Click event to copy the color to clipboard
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ColorInstancePanel_Click(object sender, EventArgs e)
        {
            _onCopy?.Invoke(_color);
        }
    }
}

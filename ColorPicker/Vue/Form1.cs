/// Nelson Rossi
/// Color Picker Application

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ColorPicker
{
    public partial class frmColorPicker : Form
    {
        #region Form Radius Button
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        public static extern IntPtr CreateRoundRectRgn
        (
        int nLeftRect,
        int nTopRect,
        int nRightRect,
        int nBottomRect,
        int nWidthEllipse,
        int nHeightEllipse
        );
        #endregion

        private const string NoColorText = "#------";

        private FormControler _formControler;

        // Incremented at each copy so only the last one hides the "Color Copied!" label
        private int _copiedFlashId;

        public frmColorPicker(FormControler formControler)
        {
            InitializeComponent();
            _formControler = formControler;

            // Arrondis
            Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));
            pnlColorInfoBorder.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, pnlColorInfoBorder.Width, pnlColorInfoBorder.Height, 15, 15));
            pnlColorInfo.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, pnlColorInfo.Width, pnlColorInfo.Height, 15, 15));
            pnlShowHistory.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, pnlShowHistory.Width, pnlShowHistory.Height, 15, 15));
            pnlShowHistoryBorder.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, pnlShowHistoryBorder.Width, pnlShowHistoryBorder.Height, 15, 15));
            btnPickColor.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btnPickColor.Width, btnPickColor.Height, 20, 20));
            btnReturn.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btnReturn.Width, btnReturn.Height, 20, 20));
            pnlColorShow.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, pnlColorShow.Width, pnlColorShow.Height, 15, 15));

            // Layout
            pnlMain.Location = new Point(10, 93);
            pnlHistory.Visible = false;
            pnlHistory.Location = new Point(10, 93);

            // Chargement initial via le contrôleur
            RefreshHistory();
            RefreshCurrentColor();
        }

        #region Methods called by the controler

        /// <summary>
        /// Show the window from the tray
        /// </summary>
        public void ShowWindow()
        {
            this.Visible = true;
            this.WindowState = FormWindowState.Normal;
            this.Activate();
            RefreshHistory();
        }

        /// <summary>
        /// Display the last picked color (or an empty state)
        /// </summary>
        public void RefreshCurrentColor()
        {
            ColorPicked last = _formControler.LastColor;
            if (last != null && last.IsValid())
            {
                lblColorHexa.Text = last.Hex;
                pnlColorShow.BackColor = last.ToColor();
            }
            else
            {
                lblColorHexa.Text = NoColorText;
                pnlColorShow.BackColor = SystemColors.ControlLight;
            }
        }

        public void RefreshHistory()
        {
            _formControler.LoadHistoryPanels(pnlShowHistory);
        }

        /// <summary>
        /// Show "Color Copied!" for 2 seconds
        /// </summary>
        public async void FlashCopied()
        {
            int id = ++_copiedFlashId;
            lblColorCopied.Visible = true;
            await Task.Delay(2000);
            if (id == _copiedFlashId && !IsDisposed)
            {
                lblColorCopied.Visible = false;
            }
        }

        /// <summary>
        /// Display the current shortcut in the tooltip of the pick button and of the tray icon
        /// </summary>
        public void SetHotkeyHint(string hotkeyText)
        {
            optionTip.SetToolTip(btnPickColor, "Raccourci : " + hotkeyText);

            string trayText = "ColorPicker (" + hotkeyText + ")";
            notifyIcon.Text = trayText.Length > 63 ? "ColorPicker" : trayText; // Windows limit: 63 characters
        }

        public void ShowBalloon(string title, string text)
        {
            notifyIcon.ShowBalloonTip(5000, title, text, ToolTipIcon.Warning);
        }

        public void HideTrayIcon()
        {
            notifyIcon.Visible = false;
        }

        #endregion

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Alt+F4 must not destroy the window (the application keeps running in the tray)
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
        }

        private void quitAppToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _formControler.Quit();
        }

        private void pickColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _formControler.PickColor();
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            _formControler.PickColor();
        }

        private void notifyIcon_Click(object sender, EventArgs e)
        {
            ShowWindow();
        }

        private void frmColorPicker_Deactivate(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnOptions_Click(object sender, EventArgs e)
        {
            ContextMenuOptions.Show(btnOptions, new Point(0, -ContextMenuOptions.Height));
        }

        private void placeColor_Click(object sender, EventArgs e)
        {
            if (_formControler.CopyLastColor())
            {
                FlashCopied();
            }
        }

        private void historyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleHistory();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            ToggleHistory();
        }

        private void ToggleHistory()
        {
            RefreshHistory();
            pnlHistory.Visible = !pnlHistory.Visible;
            pnlMain.Visible = !pnlHistory.Visible;
        }

        private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _formControler.ShowOptionView();
        }
    }
}

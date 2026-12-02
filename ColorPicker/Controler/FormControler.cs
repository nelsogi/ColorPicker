using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ColorPicker
{
    public class FormControler
    {
        private MainControler _mainControler;
        private frmColorPicker _mainView;

        private OptionControler _optionControler;

        private ColorHistory _history;

        public FormControler(MainControler mainControler)
        {
            _mainControler = mainControler;
            _history = ColorHistory.Load();
            _history.Trim(Settings.MaxHistory);
            _mainView = new frmColorPicker(this);
            _optionControler = new OptionControler(_mainControler, this);
        }

        public Form MainView => _mainView;

        public AppSettings Settings => _mainControler.Settings;

        /// <summary>
        /// Last picked color (null if the history is empty)
        /// </summary>
        public ColorPicked LastColor => _history.Last;

        public void ShowMainForm()
        {
            _mainView.WindowState = FormWindowState.Minimized;
            _mainView.ShowInTaskbar = false;

            var screenWorkingArea = Screen.PrimaryScreen.WorkingArea;
            _mainView.Location = new Point(
                (screenWorkingArea.Right - _mainView.Width) - 15,
                (screenWorkingArea.Bottom - _mainView.Height) - 15
            );
        }

        public void ShowOptionView()
        {
            _optionControler.ShowOptionForm();
        }

        public void ShowNotification(string title, string text)
        {
            _mainView.ShowBalloon(title, text);
        }

        public void UpdateHotkeyHint()
        {
            _mainView.SetHotkeyHint(HotkeyText.ToText(Settings.PickHotkey));
        }

        public void HideTrayIcon()
        {
            _mainView.HideTrayIcon();
        }

        public void Quit()
        {
            _mainControler.Exit();
        }

        /// <summary>
        /// Ask the main controler to start picking a color
        /// </summary>
        public void PickColor()
        {
            _mainControler.StartPick();
        }

        /// <summary>
        /// Hide our windows before taking the screenshot
        /// </summary>
        public async Task PrepareForPick()
        {
            bool somethingVisible = _mainView.Visible || _optionControler.IsOptionFormVisible;

            _optionControler.HideOptionForm();
            _mainView.Hide();

            if (somethingVisible)
            {
                // Let Windows repaint the screen without our windows
                await Task.Delay(200);
            }
        }

        public void OnColorPicked(Color color)
        {
            ColorPicked picked = ColorPicked.FromColor(color);

            _history.Add(picked, Settings.MaxHistory);
            _history.Save();

            bool copied = CopyColor(picked);

            _mainView.ShowWindow();
            _mainView.RefreshCurrentColor();
            if (copied)
            {
                _mainView.FlashCopied();
            }
        }

        /// <summary>
        /// Copy a color in the format chosen in the options
        /// </summary>
        public bool CopyColor(ColorPicked color)
        {
            if (color == null || !color.IsValid())
            {
                return false;
            }

            return ClipboardHelper.TrySetText(ColorFormatter.Format(color, Settings.CopyFormat));
        }

        public bool CopyLastColor()
        {
            return CopyColor(LastColor);
        }

        public void LoadHistoryPanels(FlowLayoutPanel pnlShowHistory)
        {
            pnlShowHistory.AutoScroll = true;
            pnlShowHistory.WrapContents = true;

            pnlShowHistory.SuspendLayout();

            // Controls.Clear() does not dispose the controls: do it to avoid leaking handles
            List<Control> oldPanels = pnlShowHistory.Controls.Cast<Control>().ToList();
            pnlShowHistory.Controls.Clear();
            foreach (Control old in oldPanels)
            {
                old.Dispose();
            }

            foreach (var color in _history.Items.Reverse())
            {
                ColorInstancePanel colorPanel = new ColorInstancePanel(color, c => CopyColor(c));
                pnlShowHistory.Controls.Add(colorPanel);
            }

            pnlShowHistory.ResumeLayout();
        }

        public void ApplyHistoryLimit()
        {
            _history.Trim(Settings.MaxHistory);
            _history.Save();
            _mainView.RefreshHistory();
        }

        public void ClearHistory()
        {
            _history.Clear();
            _history.Save();
            _mainView.RefreshHistory();
            _mainView.RefreshCurrentColor();
        }
    }
}

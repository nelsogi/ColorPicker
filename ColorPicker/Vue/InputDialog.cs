using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ColorPicker
{
    /// <summary>
    /// Small themed dialog asking for a text
    /// </summary>
    [DesignerCategory("Code")]
    public class InputDialog : ThemedWindow
    {
        private readonly TextBox _input;

        private InputDialog(string title, string prompt, string initialValue) : base(title)
        {
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(360, 190);
            TopMost = true;

            var promptLabel = new Label { Text = prompt, AutoSize = false, Location = new Point(14, 4), Size = new Size(320, 20) }
                .WithRole(ThemeRole.Muted);
            _input = new TextBox { Location = new Point(14, 30), Width = 330, Text = initialValue ?? "", Font = Theme.BodyFont };

            var ok = new ModernButton { Text = "OK", Kind = ButtonKind.Primary, Location = new Point(164, 76), Size = new Size(86, 32), DialogResult = DialogResult.OK };
            var cancel = new ModernButton { Text = "Annuler", Location = new Point(258, 76), Size = new Size(86, 32), DialogResult = DialogResult.Cancel };

            Body.Padding = new Padding(0);
            Body.Controls.AddRange(new Control[] { promptLabel, _input, ok, cancel });

            AcceptButton = ok;
            CancelButton = cancel;
        }

        protected override void OnShown(System.EventArgs e)
        {
            base.OnShown(e);
            _input.SelectAll();
            _input.Focus();
        }

        protected override void OnCloseButtonClick()
        {
            DialogResult = DialogResult.Cancel;
        }

        /// <summary>
        /// Return the text typed by the user, or null if cancelled
        /// </summary>
        public static string Ask(IWin32Window owner, string title, string prompt, string initialValue)
        {
            using (var dialog = new InputDialog(title, prompt, initialValue))
            {
                return dialog.ShowDialog(owner) == DialogResult.OK ? dialog._input.Text : null;
            }
        }
    }
}

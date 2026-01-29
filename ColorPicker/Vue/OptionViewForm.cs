using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ColorPicker
{
    public partial class OptionViewForm : Form
    {
        private OptionControler _optionControler;

        public OptionViewForm(OptionControler optionControler)
        {
            InitializeComponent();
            _optionControler = optionControler;

        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}

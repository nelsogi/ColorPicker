using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColorPicker
{
    public class OptionControler
    {
        private MainControler _mainControler;
        private FormControler _formControler;

        private OptionViewForm _optionView;


        public OptionControler(MainControler mainControler, FormControler formControler)
        {
            _mainControler = mainControler;
            _formControler = formControler;
            _optionView = new OptionViewForm(this);
        }

        public void ShowOptionForm()
        {
            _optionView.Show();
            _optionView.BringToFront();
        }

        public void HideOptionForm()
        {
            _optionView.Hide();
        }
    }
}

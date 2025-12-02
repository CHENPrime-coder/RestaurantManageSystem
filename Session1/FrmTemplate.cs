using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Session1
{
    public partial class FrmTemplate : Form
    {
        public static string staffId;

        public FrmTemplate()
        {
            InitializeComponent();
        }

        public void Go(Form to)
        {
            to.Owner = this;
            Hide();
            to.Show();
        }

        private void FrmTemplate_FormClosed(object sender, FormClosedEventArgs e)
        {
            Owner?.Show();
        }
    }
}

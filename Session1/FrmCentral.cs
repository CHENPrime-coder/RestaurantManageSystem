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
    public partial class FrmCentral : FrmTemplate
    {
        public FrmCentral()
        {
            InitializeComponent();
        }

        private void btnPurchease_Click(object sender, EventArgs e)
        {
            Go(new FrmPurchase());
        }

        private void btnDishes_Click(object sender, EventArgs e)
        {
            Go(new FrmDishesManagement());
        }

        private void btnMaterial_Click(object sender, EventArgs e)
        {

        }
    }
}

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
    public partial class FrmLogin : FrmTemplate
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using var db = new Session1Entities();
            try
            {
                var user = db.Staffs.Single(a => a.StaffId == tbStaffId.Text && a.Password == tbPwd.Text);
                staffId = user.StaffId;
                MessageBox.Show("Login success.");
                if (user.RoleId == 1)
                {
                    // restuarant management
                    Go(new FrmRestaurant());
                }
                else
                {
                    // cental management
                    Go(new FrmCentral());
                }
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show("Login failed.");
            }
        }
    }
}

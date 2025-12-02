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
    public partial class FrmHistory : FrmTemplate
    {
        public FrmHistory()
        {
            InitializeComponent();
            dtpEnd.MinDate = dtpStart.Value;
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Visible = false });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Order Number" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Order Date" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Delivery Date" });
            dgv.Columns.Add(new DataGridViewLinkColumn { HeaderText = "Order Detail" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total Price" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Status" });
            cbStatus.SelectedIndex = 0;
            cbBy.SelectedIndex = 0;
            search();
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == 4)
            {
                var id = (int)dgv.Rows[e.RowIndex].Cells[0].Value;
                Go(new FrmOrderDetail(id));
            }
        }

        private void dtpStart_ValueChanged(object sender, EventArgs e)
        {
            dtpEnd.MinDate = dtpStart.Value;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            search();
        }

        private void search()
        {
            dgv.Rows.Clear();
            using var db = new Session1Entities();
            var user = db.Staffs.Single(a => a.StaffId == staffId);
            var data = db.Restaurants.Single(a => a.Id == user.RestaurantId.Value).Purchases.ToList();
            if (cbBy.SelectedIndex == 0)
            {
                // Order Date
                data = data.Where(a => a.OrderDate >= dtpStart.Value && a.OrderDate <= dtpEnd.Value).ToList();
            }
            else
            {
                // Delivery Date
                data = data.Where(a => a.DeliveryDate >= dtpStart.Value && a.DeliveryDate <= dtpEnd.Value).ToList();
            }
            if (cbStatus.SelectedIndex != 0)
            {
                var status = cbStatus.SelectedItem.ToString();
                data = data.Where(a => a.Status == status).ToList();
            }
            foreach (var item in data)
            {
                dgv.Rows.Add(new object[]
                {
                    item.PID,
                    item.OrderNumber,
                    item.OrderDate.ToString("yyyy-MM-dd"),
                    item.DeliveryDate.ToString("yyyy-MM-dd"),
                    "Order Detail",
                    item.TotalCost.ToString("$0.00"),
                    item.Status
                });
            }
        }
    }
}

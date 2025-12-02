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
    public partial class FrmCart : FrmTemplate
    {
        Dictionary<int, int> target;

        public FrmCart(Dictionary<int, int> dishes)
        {
            target = dishes;
            InitializeComponent();
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Visible = false });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Dish Name" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Count" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unit Price" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total Price" });
            dgv.Columns.Add(new DataGridViewLinkColumn { HeaderText = "Delete" });
            loadData();
        }

        decimal totalPrice = new decimal();

        private void loadData()
        {
            dgv.Rows.Clear();
            totalPrice = 0;
            using var db = new Session1Entities();
            foreach (var id in target.Keys)
            {
                var item = db.Dishes.Single(a => a.Id == id);
                var price = item.UnitPrice * target[id];
                dgv.Rows.Add(new object[]
                {
                    id,
                    item.Name,
                    target[id],
                    item.UnitPrice,
                    price,
                    "Delete"
                });
                totalPrice += price;
            }
            lblPrice.Text = $"Total Price {totalPrice:$0.00}";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            Go(new FrmPay(target));
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == 5)
            {
                if (MessageBox.Show("Are you sure to delete the item?", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    var id = (int)dgv.Rows[e.RowIndex].Cells[0].Value;
                    target.Remove(id);
                    (Owner as FrmDishes).dishes.Remove(id);
                    MessageBox.Show("Delete success.");
                    loadData();
                }
            }
        }
    }
}

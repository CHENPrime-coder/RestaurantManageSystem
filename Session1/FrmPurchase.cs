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
    public partial class FrmPurchase : FrmTemplate
    {
        public FrmPurchase()
        {
            InitializeComponent();
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Visible = false });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Order Number" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Order Date" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Restaurant Name" });
            dgv.Columns.Add(new DataGridViewLinkColumn { HeaderText = "Order Detail" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total Price" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Status" });
            dgv.Columns.Add(new DataGridViewLinkColumn { HeaderText = "Action" });
            cbStatus.SelectedIndex = 0;
            search();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            search();
        }

        private void search()
        {
            dgv.Rows.Clear();
            using var db = new Session1Entities();
            var data = db.Purchases.ToList();
            if (cbStatus.SelectedIndex != 0)
            {
                data = data.Where(a => a.Status == cbStatus.SelectedItem.ToString()).ToList();
            }
            if (cbEnable.Checked)
            {
                data = data.Where(a => a.OrderDate.ToString("yyyy-MM-dd") == dtpStart.Value.ToString("yyyy-MM-dd")).ToList();
            }
            foreach (var item in data)
            {
                var action = item.Status == "Prepare" ? "Allocate" : item.Status == "Completed" ? "" : "Complete";
                dgv.Rows.Add(new object[]
                {
                    item.PID,
                    item.OrderNumber,
                    item.OrderDate.ToString("yyyy-MM-dd"),
                    item.Restaurant.Name,
                    "Order Detail",
                    item.TotalCost.ToString("$0.00"),
                    item.Status,
                    action
                });
            }
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var id = (int)dgv.Rows[e.RowIndex].Cells[0].Value;
            if (e.ColumnIndex == 4)
            {
                // order detail
                Go(new FrmOrderDetail(id));
            }
            else if (e.ColumnIndex == 7)
            {
                // action
                var action = dgv.Rows[e.RowIndex].Cells[7].Value.ToString();
                using var db = new Session1Entities();
                var item = db.Purchases.Single(a => a.PID == id);
                if (action == "Allocate")
                {
                    // allocate
                    var line = db.ProductionLines.Where(a => a.Status == 1).FirstOrDefault() ?? throw new Exception("No free production line found.");
                    line.Status = 3;
                    db.ProductionSchedules.Add(new ProductionSchedule
                    {
                        AllocationDate = DateTime.Now,
                        PID = item.PID,
                        PLID = line.Id,
                    });
                    item.Status = "Pending Delivery";
                    db.SaveChanges();
                    search();
                    MessageBox.Show("Success.");
                }
                else if (action == "Complete")
                {
                    // complete
                    if (MessageBox.Show("Are you sure to complete the order?", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        var sch = db.ProductionSchedules.Single(a => a.PID == item.PID);
                        sch.FinishDate = DateTime.Now;
                        sch.IsFinished = true;
                        sch.ProductionLine.Status = 1;
                        item.Status = "Completed";
                        db.SaveChanges();
                        search();
                        MessageBox.Show("Success.");
                    }
                }
            }
        }
    }
}

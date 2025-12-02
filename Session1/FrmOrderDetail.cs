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
    public partial class FrmOrderDetail : FrmTemplate
    {
        public FrmOrderDetail(int id)
        {
            InitializeComponent();
            init();
            using var db = new Session1Entities();
            var data = db.Purchases.Single(a => a.PID == id).PurchaseDetails.ToList().Select(a => new object[]
            {
                a.Dish.Name,
                a.Count,
                a.Dish.UnitPrice * a.Count
            }).ToList();
            loadData(data);
        }

        private void loadData(List<object[]> data)
        {
            dgv.Rows.Clear();
            foreach (var item in data)
            {
                dgv.Rows.Add(item);
            }
        }

        private void init()
        {
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Name" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Count" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Price" });
        }

        public FrmOrderDetail(Dictionary<int,int> dishes)
        {
            InitializeComponent();
            init();
            using var db = new Session1Entities();
            var data = dishes.Keys.Select(a =>
            {
                var item = db.Dishes.Single(b => b.Id == a);
                return new object[]
                {
                    item.Name,
                    dishes[a],
                    item.UnitPrice * dishes[a],
                };
            }).ToList();
            loadData(data);
        }
    }
}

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
    public partial class FrmDishes : FrmTemplate
    {
        public FrmDishes()
        {
            InitializeComponent();
            using var db = new Session1Entities();
            var data = db.Cuisines.Select(a => new
            {
                a.Name,
                a.Id,
            }).ToList();
            data.Insert(0, new
            {
                Name = "All",
                Id = -1
            });
            cbCuis.DataSource = data;
            cbCuis.DisplayMember = "Name";
            cbCuis.ValueMember = "Id";
            cbCuis.SelectedIndex = 0;
            search();
        }

        public Dictionary<int, int> dishes = new Dictionary<int, int>();

        private void search()
        {
            using var db = new Session1Entities();
            flp.Controls.Clear();
            var data = db.Dishes.Where(a => a.Name.Contains(tbName.Text) && a.IsAvailable).ToList();
            if (cbCuis.SelectedIndex != 0)
            {
                data = data.Where(a => a.CuisineId == (int)cbCuis.SelectedValue).ToList();
            }
            foreach (var item in data)
            {
                var control = new ItemDish(item.Id);
                control.btnAdd.Click += (s, e) =>
                {
                    var count = (int)control.numCount.Value;
                    if (dishes.Keys.Contains(item.Id))
                    {
                        dishes[item.Id] += count;
                    }
                    else
                    {
                        dishes.Add(item.Id, count);
                    }
                };
                flp.Controls.Add(control);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            search();
        }

        private void llblView_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Go(new FrmCart(dishes));
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (dishes.Count < 1) throw new Exception("Choose at least one dishes to pay.");
            Go(new FrmPay(dishes));
        }
    }
}

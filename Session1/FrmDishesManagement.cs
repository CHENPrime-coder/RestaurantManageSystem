using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Session1
{
    public partial class FrmDishesManagement : FrmTemplate
    {
        List<int> types = [];
        int page = 1;
        int totalPage = 1;
        int pageSize = 20;

        public FrmDishesManagement()
        {
            InitializeComponent();
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Dish Name" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cuisine" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unit Price" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Available" });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Release Date" });
            dgv.Columns.Add(new DataGridViewLinkColumn { HeaderText = "Edit" });
            using var db = new Session1Entities();
            foreach (var item in db.Cuisines.ToList())
            {
                var cb = new CheckBox
                {
                    Text = item.Name,
                };
                cb.CheckedChanged += (s, e) =>
                {
                    if (types.Contains(item.Id))
                    {
                        types.Remove(item.Id);
                    }
                    else
                    {
                        types.Add(item.Id);
                    }
                };
                if (flp.Controls.Count == 0) cb.Checked = true;
                flp.Controls.Add(cb);
            }
            search();
        }

        List<object[]> data = [];

        private void search()
        {
            page = 1;
            using var db = new Session1Entities();
            data = db.Dishes.ToList().Where(a => a.Name.Contains(tbName.Text) && (!cbOnly.Checked || a.IsAvailable) && types.Contains(a.CuisineId)).ToList()
                .Select(a => new object[]
                {
                    a.Name,
                    a.Cuisine.Name,
                    a.UnitPrice,
                    a.IsAvailable ? "Yes" : "No",
                    a.ReleaseDate.ToString("yyyy-MM-dd"),
                    "Edit"
                }).ToList();
            totalPage = data.Count / pageSize;
            if (data.Count % pageSize != 0) totalPage++;
            lblTotal.Text = $"Total found {data.Count} dishes";
            loadPage();
        }

        private void loadPage()
        {
            lblPage.Text = $"Page {page}/{totalPage}";
            dgv.Rows.Clear();
            foreach (var item in data.Skip(pageSize*(page-1)).Take(pageSize))
            {
                dgv.Rows.Add(item);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (page == totalPage) return;
            page++;
            loadPage();
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            page = totalPage;
            loadPage();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (page == 1) return;
            page--;
            loadPage();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            page = 1;
            loadPage();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            search();
        }
    }
}

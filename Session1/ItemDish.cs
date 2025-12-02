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
    public partial class ItemDish : UserControl
    {
        public ItemDish(int id)
        {
            InitializeComponent();
            using var db = new Session1Entities();
            var item = db.Dishes.Single(a => a.Id == id);
            if (item.Cover != null)
            {
                pbCover.ImageLocation = AppContext.BaseDirectory + "DishImages/" + item.Cover;
            }
            lblInfo.Text = $"""
                Description: {item.Description}
                Cuisine: {item.Cuisine.Name}
                Unit Price: {item.UnitPrice:0.00}
                """;
            lblName.Text = item.Name;
        }
    }
}

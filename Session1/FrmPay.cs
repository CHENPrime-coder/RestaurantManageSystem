using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace Session1
{
    public partial class FrmPay : FrmTemplate
    {
        Dictionary<int, int> target;

        public FrmPay(Dictionary<int, int> dishes)
        {
            target = dishes;
            InitializeComponent();
            dtp.MinDate = DateTime.Now.AddDays(2);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (Owner is FrmCart)
            {
                Owner.Close();
                Close();
            }
            else
            {
                Close();
            }
        }

        decimal totalPrice = new decimal();

        private void FrmPay_Shown(object sender, EventArgs e)
        {
            using var db = new Session1Entities();
            totalPrice = new decimal();
            foreach (var id in target.Keys)
            {
                var dish = db.Dishes.Single(a => a.Id == id);
                totalPrice += dish.UnitPrice * target[id];
            }
            lblPrice.Text = totalPrice.ToString("$0.00");
        }

        private async void btnPay_Click(object sender, EventArgs e)
        {
            using var client = new WebClient()
            {
                BaseAddress = "http://localhost:8081/api/"
            };
            var ser = new JavaScriptSerializer
            {
                MaxJsonLength = int.MaxValue,
            };
            client.Headers.Add("content-type", "application/json");
            var authResponse = await client.UploadStringTaskAsync("auth", """
                {
                 "app_id": "19EECDE2CE19D8B12AD6B15257978335",
                 "encrypt_key": "4875782017741209D93E55332048A23E"
                }
                """);
            var tokenData = ser.Deserialize<ResponseModel>(authResponse);
            if (tokenData.code == 1)
            {
                var token = tokenData.data.token;
                client.Headers.Add("Authorization", $"Bearer {token}");
                client.Headers.Add("content-type", "application/json");
                var paymentResponse = await client.UploadStringTaskAsync("payment", "{\"amount\": "+ totalPrice.ToString() + "}");
                var paymentData = ser.Deserialize<ResponseModel>(paymentResponse);
                if (paymentData.code == 1)
                {
                    using var db = new Session1Entities();
                    using var trans = db.Database.BeginTransaction();
                    var user = db.Staffs.Single(a => a.StaffId == staffId);
                    var date = DateTime.Now;
                    var nnnn = "0001";
                    var today = db.Purchases.ToList().Where(a => a.OrderDate.ToString("yyyy-MM-dd") == date.ToString("yyyy-MM-dd")).LastOrDefault();
                    if (today != null)
                    {
                        nnnn = int.Parse(today.OrderNumber.Substring(9)).ToString("0000");
                    }
                    var number = $"P{date:yyyyMMdd}{nnnn}";
                    var p = new Purchase
                    {
                        RestaurantId = user.RestaurantId.Value,
                        OrderNumber = number,
                        OrderDate = date,
                        DeliveryDate = dtp.Value,
                        TotalCost = totalPrice,
                        Status = "Prepare"
                    };
                    db.Purchases.Add(p);
                    db.SaveChanges();
                    var details = new List<PurchaseDetail>();
                    foreach (var item in target.Keys)
                    {
                        details.Add(new PurchaseDetail
                        {
                            PID = p.PID,
                            DishId = item,
                            Count = target[item]
                        });
                    }
                    db.PurchaseDetails.AddRange(details);
                    db.SaveChanges();
                    trans.Commit();
                    MessageBox.Show($"Pay success. Pay Number: {number} Date: {paymentData.date:yyyy-MM-dd} Amount: {totalPrice:$0.00}");
                    if (Owner is FrmCart)
                    {
                        Owner.Close();
                        Close();
                    }
                    else
                    {
                        Close();
                    }
                }
            }
        }

        private void llblDetail_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Go(new FrmOrderDetail(target));
        }
    }

    public class ResponseModel
    {
        public TokenModel data { get; set; }
        public int code { get; set; }
        public DateTime date { get; set; }
    }

    public class TokenModel
    {
        public string token { get; set; }
    }
}

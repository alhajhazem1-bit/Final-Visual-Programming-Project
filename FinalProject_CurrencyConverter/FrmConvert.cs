using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject_CurrencyConverter
{
    public partial class FrmConvert : BasePage
    {
        private string startFrom = "USD";
        private string startTo = "ILS";

        public FrmConvert()
        {
            InitializeComponent();
        }

        public FrmConvert(string from, string to)
        {
            InitializeComponent();
            startFrom = from;
            startTo = to;
        }

        public override void LoadData()
        {
            if (AppData.Archive.Count == 0)
            {
                Msg.Warning("لا توجد أسعار، استورد ملف JSON أولاً");
                return;
            }

            DayRates day = AppData.Archive.GetLatest();
            lblDate.Text = AppData.Ltr + day.Date.ToString("dd-MM-yyyy");

            foreach (string code in day.GetCodes())
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            cmbFrom.SelectedItem = startFrom;
            cmbTo.SelectedItem = startTo;
        }

        // بترجع نص الخطأ، وإذا الحساب نجح بترجع نص فارغ
        private string Calculate()
        {
            txtResult.Text = "";
            lblRate.Text = "";

            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                return "اختر العملتين أولاً";

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();
            DayRates day = AppData.Archive.GetLatest();

            decimal rate = AppData.Converter.GetRate(day, from, to);
            lblRate.Text = "1 " + from + " = " + rate.ToString("0.000000") + " " + to;

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount))
                return "أدخل المبلغ كرقم صحيح أو عشري";

            if (amount < 0)
                return "المبلغ لا يمكن أن يكون سالباً";

            try
            {
                decimal result = AppData.Converter.ConvertAmount(day, amount, from, to);
                txtResult.Text = result.ToString("0.0000") + " " + to;
            }
            catch (OverflowException)
            {
                return "المبلغ كبير جداً";
            }

            return "";
        }

        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void cmbTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            object temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            string error = Calculate();
            if (error != "")
                Msg.Warning(error);
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                Msg.Warning("اختر العملتين أولاً");
                return;
            }

            bool added = AppData.Favorites.Add(cmbFrom.SelectedItem.ToString(), cmbTo.SelectedItem.ToString());
            if (added)
                Msg.Info("تمت إضافة الزوج للمفضلة");
            else
                Msg.Warning("هذا الزوج موجود مسبقاً في المفضلة ");
        }
    }
}

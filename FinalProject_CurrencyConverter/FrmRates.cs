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
    public partial class FrmRates : BasePage
    {
        public FrmRates()
        {
            InitializeComponent();
            dgvRates.AutoGenerateColumns = false;
            colRate.DefaultCellStyle.Format = AppData.Ltr + "0.0000";
        }

        public override void LoadData()
        {
            cmbDate.Items.Clear();
            foreach (DayRates day in AppData.Archive.GetDays())
            {
                cmbDate.Items.Add(day.Date);
            }

            if (cmbDate.Items.Count > 0)
                cmbDate.SelectedIndex = cmbDate.Items.Count - 1;
            else
                Msg.Warning("لا توجد أسعار، استورد ملف JSON أولاً");
        }

        private void cmbDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDate.SelectedItem == null)
                return;

            DateTime date = (DateTime)cmbDate.SelectedItem;
            DayRates day = AppData.Archive.GetDay(date);

            dgvRates.DataSource = day.GetRows();
            lblCount.Text = "عدد العملات: " + AppData.Ltr + day.Count;
            lblDate.Text = AppData.Ltr + date.ToString("dd-MM-yyyy");
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (ofdImport.ShowDialog() != DialogResult.OK)
                return;

            string errors = AppData.LoadFiles(ofdImport.FileNames);
            LoadData();

            if (errors == "")
                Msg.Info("تم استيراد الملفات بنجاح");
            else
                Msg.Error("ملفات لم يتم استيرادها:\n" + errors);
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace FinalProject_CurrencyConverter
{
    public partial class FrmHistory : BasePage
    {
        private HistoryAnalyzer analyzer = new HistoryAnalyzer();

        public FrmHistory()
        {
            InitializeComponent();
        }

        public override void LoadData()
        {
            ClearResult();

            if (AppData.Archive.Count == 0)
            {
                Msg.Warning("لا توجد أسعار، استورد ملف JSON أولاً");
                return;
            }

            foreach (string code in AppData.Archive.GetAllCodes())
            {
                if (code != "USD")
                    cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedIndex = 0;

            foreach (DayRates day in AppData.Archive.GetDays())
            {
                cmbFromDate.Items.Add(day.Date);
                cmbToDate.Items.Add(day.Date);
            }
            cmbFromDate.SelectedIndex = 0;
            cmbToDate.SelectedIndex = cmbToDate.Items.Count - 1;
        }

        private void ClearResult()
        {
            chartRates.Series.Clear();
            chartRates.Legends.Clear();
            lblDays.Text = "عدد الأيام: 0";
            lblMin.Text = "أدنى: -";
            lblMax.Text = "أعلى: -";
            lblAverage.Text = "المتوسط: -";
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            ClearResult();

            if (cmbCurrency.SelectedItem == null)
            {
                Msg.Warning("اختر العملة أولاً");
                return;
            }

            DateTime from = (DateTime)cmbFromDate.SelectedItem;
            DateTime to = (DateTime)cmbToDate.SelectedItem;

            if (from > to)
            {
                Msg.Warning("تاريخ البداية لازم يكون قبل تاريخ النهاية");
                return;
            }

            string code = cmbCurrency.SelectedItem.ToString();
            List<RatePoint> points = analyzer.GetPoints(code, from, to);

            if (points.Count == 0)
            {
                Msg.Warning("لا توجد بيانات في هذه الفترة");
                return;
            }

            DrawChart(points, code);

            RateStats stats = analyzer.GetStats(points);
            lblDays.Text = "عدد الأيام: " + AppData.Ltr + stats.Count;
            lblMin.Text = "أدنى: " + AppData.Ltr + stats.Min.ToString("0.0000");
            lblMax.Text = "أعلى: " + AppData.Ltr + stats.Max.ToString("0.0000");
            lblAverage.Text = "المتوسط: " + AppData.Ltr + stats.Average.ToString("0.0000");
        }

        private void DrawChart(List<RatePoint> points, string code)
        {
            Series line = new Series(code);
            line.ChartType = SeriesChartType.Line;
            line.XValueType = ChartValueType.Date;
            line.Color = Color.FromArgb(31, 111, 139);
            line.BorderWidth = 3;
            line.MarkerStyle = MarkerStyle.Circle;
            line.MarkerSize = 9;

            foreach (RatePoint point in points)
            {
                line.Points.AddXY(point.Date, point.Rate);
            }
            chartRates.Series.Add(line);

            ChartArea area = chartRates.ChartAreas[0];
            area.AxisX.Title = "التاريخ";
            area.AxisX.LabelStyle.Format = "dd-MM";
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.Title = code + " لكل دولار";
            area.AxisY.LabelStyle.Format = "0.0000";
            area.AxisY.IsStartedFromZero = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.RecalculateAxesScale();
        }
    }
}

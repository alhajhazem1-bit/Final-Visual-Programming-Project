using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_CurrencyConverter
{
    public class HistoryAnalyzer
    {
        public List<RatePoint> GetPoints(string code, DateTime from, DateTime to)
        {
            List<RatePoint> points = new List<RatePoint>();
            foreach (DayRates day in AppData.Archive.GetDays())
            {
                if (day.Date >= from && day.Date <= to && day.HasCurrency(code))
                {
                    RatePoint point = new RatePoint();
                    point.Date = day.Date;
                    point.Rate = day.GetRate(code);
                    points.Add(point);
                }
            }
            return points;
        }

        public RateStats GetStats(List<RatePoint> points)
        {
            RateStats stats = new RateStats();
            stats.Count = points.Count;
            stats.Min = points[0].Rate;
            stats.Max = points[0].Rate;

            decimal sum = 0;
            foreach (RatePoint point in points)
            {
                if (point.Rate < stats.Min)
                    stats.Min = point.Rate;
                if (point.Rate > stats.Max)
                    stats.Max = point.Rate;
                sum += point.Rate;
            }
            stats.Average = sum / points.Count;
            return stats;
        }
    }
}

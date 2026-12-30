using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_CurrencyConverter
{
    // كل الأيام مرتبة حسب التاريخ
    public class RatesArchive
    {
        private SortedList<DateTime, DayRates> days = new SortedList<DateTime, DayRates>();

        public int Count
        {
            get { return days.Count; }
        }

        public void AddDay(DayRates day)
        {
            // إذا التاريخ موجود بيتحدث، وإذا مش موجود بينضاف
            days[day.Date] = day;
        }

        public DayRates GetDay(DateTime date)
        {
            return days[date];
        }

        public DayRates GetLatest()
        {
            return days.Values[days.Count - 1];
        }

        public List<DayRates> GetDays()
        {
            return new List<DayRates>(days.Values);
        }

        public List<string> GetAllCodes()
        {
            List<string> codes = new List<string>();
            foreach (DayRates day in days.Values)
            {
                foreach (string code in day.GetCodes())
                {
                    if (!codes.Contains(code))
                        codes.Add(code);
                }
            }
            return codes;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_CurrencyConverter
{
    // أسعار يوم واحد
    public class DayRates
    {
        private DateTime date;
        private Dictionary<string, decimal> rates;

        public DateTime Date
        {
            get { return date; }
        }

        public int Count
        {
            get { return rates.Count; }
        }

        public DayRates(DateTime date, Dictionary<string, decimal> rates)
        {
            this.date = date;
            this.rates = rates;
        }

        public bool HasCurrency(string code)
        {
            return rates.ContainsKey(code);
        }

        public decimal GetRate(string code)
        {
            return rates[code];
        }

        public List<string> GetCodes()
        {
            return new List<string>(rates.Keys);
        }

        public List<RateRow> GetRows()
        {
            List<RateRow> rows = new List<RateRow>();
            foreach (string code in rates.Keys)
            {
                RateRow row = new RateRow();
                row.Code = code;
                row.Name = CurrencyNames.GetName(code);
                row.Rate = rates[code];
                rows.Add(row);
            }
            return rows;
        }
    }
}

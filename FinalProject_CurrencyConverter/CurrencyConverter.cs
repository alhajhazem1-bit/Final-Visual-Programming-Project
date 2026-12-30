using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_CurrencyConverter
{
    public class CurrencyConverter : IConverter
    {
        public decimal GetRate(DayRates day, string from, string to)
        {
            return day.GetRate(to) / day.GetRate(from);
        }

        // الناتج = المبلغ × (سعر الهدف ÷ سعر المصدر)
        public decimal ConvertAmount(DayRates day, decimal amount, string from, string to)
        {
            return amount * GetRate(day, from, to);
        }
    }
}

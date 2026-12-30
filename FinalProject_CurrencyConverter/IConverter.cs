using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_CurrencyConverter
{
    public interface IConverter
    {
        decimal GetRate(DayRates day, string from, string to);
        decimal ConvertAmount(DayRates day, decimal amount, string from, string to);
    }
}

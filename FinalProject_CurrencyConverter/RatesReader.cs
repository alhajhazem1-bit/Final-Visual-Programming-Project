using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_CurrencyConverter
{
    public abstract class RatesReader
    {
        public abstract DayRates ReadFile(string path);

        protected void CheckRates(string baseCode, Dictionary<string, decimal> rates)
        {
            if (baseCode != "USD")
                throw new Exception("العملة المرجعية لازم تكون USD");

            if (rates == null || rates.Count == 0)
                throw new Exception("الملف لا يحتوي على أسعار");

            foreach (decimal rate in rates.Values)
            {
                if (rate <= 0)
                    throw new Exception("يوجد سعر صفر أو سالب");
            }

            if (!rates.ContainsKey("USD") || rates["USD"] != 1)
                throw new Exception("سعر الدولار لازم يكون 1");
        }
    }
}

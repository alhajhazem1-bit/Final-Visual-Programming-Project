using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_CurrencyConverter
{
    // صف واحد في جدول الأسعار
    public class RateRow
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Rate { get; set; }
    }
}

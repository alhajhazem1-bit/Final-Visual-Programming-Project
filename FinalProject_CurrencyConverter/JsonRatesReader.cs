using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;

namespace FinalProject_CurrencyConverter
{
    public class JsonRatesReader : RatesReader
    {
        public override DayRates ReadFile(string path)
        {
            string text = File.ReadAllText(path);
            JsonDay day;

            try
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                day = serializer.Deserialize<JsonDay>(text);
            }
            catch (Exception)
            {
                throw new Exception("محتوى الملف ليس JSON صحيح");
            }

            if (day == null)
                throw new Exception("الملف فارغ");

            DateTime date;
            bool ok = DateTime.TryParseExact(day.date, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
            if (!ok)
                throw new Exception("التاريخ غير صحيح");

            CheckRates(day.@base, day.rates);

            return new DayRates(date, day.rates);
        }
    }
}

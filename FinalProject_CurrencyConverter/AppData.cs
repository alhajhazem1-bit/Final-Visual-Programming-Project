using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace FinalProject_CurrencyConverter
{
    // البيانات المشتركة بين الشاشات
    public static class AppData
    {
        // رمز مخفي بيخلي الأرقام والتواريخ تنعرض من اليسار لليمين وما تنقلب
        public const string Ltr = "\u200E";

        public static RatesArchive Archive = new RatesArchive();
        public static RatesReader Reader = new JsonRatesReader();
        public static IConverter Converter = new CurrencyConverter();
        public static FavoritesList Favorites = new FavoritesList();

        // بترجع نص الأخطاء، وإذا كل الملفات سليمة بترجع نص فارغ
        public static string LoadFiles(string[] files)
        {
            string errors = "";
            foreach (string file in files)
            {
                try
                {
                    DayRates day = Reader.ReadFile(file);
                    Archive.AddDay(day);
                }
                catch (Exception ex)
                {
                    errors += Path.GetFileName(file) + ": " + ex.Message + "\n";
                }
            }
            return errors;
        }

        public static string LoadStartFiles()
        {
            string folder = Path.Combine(Application.StartupPath, "Data");
            if (!Directory.Exists(folder))
                return "مجلد Data غير موجود";

            return LoadFiles(Directory.GetFiles(folder, "*.json"));
        }
    }
}

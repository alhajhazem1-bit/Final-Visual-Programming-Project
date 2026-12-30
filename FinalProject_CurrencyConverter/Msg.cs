using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject_CurrencyConverter
{
    // رسائل البرنامج بأيقونات مناسبة
    public static class Msg
    {
        // مثلث أصفر: إدخال غلط أو ناقص
        public static void Warning(string text)
        {
            Show(text, "تنبيه", MessageBoxIcon.Warning);
        }

        // دائرة حمراء: فشل في قراءة ملف
        public static void Error(string text)
        {
            Show(text, "خطأ", MessageBoxIcon.Error);
        }

        // دائرة زرقاء: العملية نجحت
        public static void Info(string text)
        {
            Show(text, "معلومات", MessageBoxIcon.Information);
        }

        private static void Show(string text, string title, MessageBoxIcon icon)
        {
            MessageBox.Show(text, title, MessageBoxButtons.OK, icon, MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}

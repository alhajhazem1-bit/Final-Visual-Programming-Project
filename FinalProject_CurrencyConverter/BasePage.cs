using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject_CurrencyConverter
{
    // كل الشاشات الداخلية بتورث من هذا الصنف
    public class BasePage : Form
    {
        public virtual void LoadData()
        {
        }
    }
}

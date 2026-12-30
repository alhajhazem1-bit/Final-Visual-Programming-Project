using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_CurrencyConverter
{
    // صنف مجرد: ما بنقدر نعمل منه كائن مباشرة
    public abstract class Account
    {
        private string userName;

        public string UserName
        {
            get { return userName; }
        }

        public Account(string userName)
        {
            this.userName = userName;
        }

        public abstract bool CheckLogin(string name, string pass);
    }
}

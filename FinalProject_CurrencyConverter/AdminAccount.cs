using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_CurrencyConverter
{
    public class AdminAccount : Account
    {
        private string password;

        public AdminAccount() : base("Admin")
        {
            password = "123";
        }

        public override bool CheckLogin(string name, string pass)
        {
            return name == UserName && pass == password;
        }
    }
}

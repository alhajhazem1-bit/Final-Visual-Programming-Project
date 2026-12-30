using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject_CurrencyConverter
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Account account = new AdminAccount();

            if (!account.CheckLogin(txtUserName.Text.Trim(), txtPassword.Text))
            {
                Msg.Warning("اسم المستخدم أو كلمة المرور غير صحيحة");
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            txtPassword.Clear();
            this.Hide();

            FrmMain main = new FrmMain();
            main.ShowDialog();

            if (main.IsLogout)
            {
                this.Show();
                txtPassword.Focus();
            }
            else
            {
                this.Close();
            }
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

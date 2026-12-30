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
    public partial class FrmMain : Form
    {
        private BasePage currentPage;

        public bool IsLogout { get; private set; }

        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            if (AppData.Archive.Count == 0)
            {
                string errors = AppData.LoadStartFiles();
                if (errors != "")
                    Msg.Error(errors);
            }

            OpenPage(new FrmHome(), btnHome);
        }

        // بتعرض أي شاشة داخل pnlContent
        private void OpenPage(BasePage page, Button button)
        {
            if (currentPage != null)
                currentPage.Close();

            currentPage = page;
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            page.Show();
            page.LoadData();

            foreach (Control item in pnlButtons.Controls)
            {
                item.BackColor = Color.FromArgb(18, 60, 74);
            }
            button.BackColor = Color.FromArgb(31, 111, 139);
        }

        public void OpenConvert(string from, string to)
        {
            OpenPage(new FrmConvert(from, to), btnConvertPage);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (pnlButtons.Visible)
            {
                pnlButtons.Visible = false;
                pnlMenu.Width = 50;
                btnMenu.Text = "☰";
            }
            else
            {
                pnlButtons.Visible = true;
                pnlMenu.Width = 200;
                btnMenu.Text = "☰  القائمة";
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            OpenPage(new FrmHome(), btnHome);
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            OpenPage(new FrmRates(), btnRates);
        }

        private void btnConvertPage_Click(object sender, EventArgs e)
        {
            OpenPage(new FrmConvert(), btnConvertPage);
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            OpenPage(new FrmFavorites(this), btnFavorites);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            OpenPage(new FrmHistory(), btnHistory);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            AppData.Favorites.Clear();
            IsLogout = true;
            this.Close();
        }
    }
}

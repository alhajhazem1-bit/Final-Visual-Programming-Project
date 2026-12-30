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
    public partial class FrmFavorites : BasePage
    {
        private FrmMain main;

        public FrmFavorites(FrmMain main)
        {
            InitializeComponent();
            this.main = main;
        }

        public override void LoadData()
        {
            dgvFavorites.Rows.Clear();
            foreach (Tuple<string, string> pair in AppData.Favorites.GetPairs())
            {
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
            }
        }

        private void UsePair()
        {
            if (dgvFavorites.CurrentRow == null)
            {
                Msg.Warning("اختر زوجاً من الجدول أولاً");
                return;
            }

            int index = dgvFavorites.CurrentRow.Index;
            Tuple<string, string> pair = AppData.Favorites.GetPairs()[index];
            main.OpenConvert(pair.Item1, pair.Item2);
        }

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            UsePair();
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // رقم صف العنوان هو -1
            if (e.RowIndex < 0)
                return;

            UsePair();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null)
            {
                Msg.Warning("اختر زوجاً من الجدول أولاً");
                return;
            }

            AppData.Favorites.Remove(dgvFavorites.CurrentRow.Index);
            LoadData();
        }
    }
}

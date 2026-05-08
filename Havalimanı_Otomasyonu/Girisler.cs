using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Havalimanı_Otomasyonu
{
    public partial class Girisler: Form
    {
        public Girisler()
        {
            InitializeComponent();
        }

        private void BtnYolcu_Click(object sender, EventArgs e)
        {
            FrmYolcuGiris frm = new FrmYolcuGiris();
            frm.Show();
            this.Hide();
        }

        private void BtnPersonel_Click(object sender, EventArgs e)
        {
            FrmPersonelGiris frm = new FrmPersonelGiris();
            frm.Show();
            this.Hide();
        }

        private void BtnYonetici_Click(object sender, EventArgs e)
        {
            FrmYoneticiGiris frm = new FrmYoneticiGiris();
            frm.Show();
            this.Hide();
        }
    }
}

using System;
using System.Windows.Forms;

namespace Havalimanı_Otomasyonu
{
    public partial class FrmYolcuDetay : Form
    {
        public FrmYolcuDetay()
        {
            InitializeComponent();
        }

         // Giriş ekranından gelen TC bilgisi
        private void LoadUserControl(UserControl uc)
        {
            PnlGecis.Controls.Clear();   // Önceki UserControl'ü temizle
            uc.Dock = DockStyle.Fill;    // Paneli tamamen kaplasın
            PnlGecis.Controls.Add(uc);   // Yeni UserControl'ü ekle
        }
        
        public string TC;
        private void BtnAnaSayfa_Click(object sender, EventArgs e)
        {   // UserControl'ü oluştur
            YolcuAnaSayfa anaSayfa = new YolcuAnaSayfa();
            anaSayfa.yolcuTC = TC; // TC bilgisini ver
            LoadUserControl(anaSayfa); // TC bilgisini anasayfaya yükle
        }
        private void BtnUcuslarim_Click(object sender, EventArgs e)
        {
            YolcuUcuslarim ucuslarim = new YolcuUcuslarim();
            ucuslarim.yolcuTC = TC;
            LoadUserControl(ucuslarim); 
        }
        private void BtnCheckin_Click(object sender, EventArgs e)
        {
            LoadUserControl(new YolcuCheck_in());
        }
        private void BtnBilgilerim_Click(object sender, EventArgs e)
        {
            YolcuBilgilerim bilgilerim = new YolcuBilgilerim();
            bilgilerim.yolcuTC = TC;
            LoadUserControl(bilgilerim);
        }
    }
}

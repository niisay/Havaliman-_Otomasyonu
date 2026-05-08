using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Havalimanı_Otomasyonu
{
    public partial class FrmYolcuKoltukSecimi : Form
    {
        public FrmYolcuKoltukSecimi()
        {
            InitializeComponent();
        }

        public string TC;
        public string ucakNo;
        public int ucusId;
        sql_baglantisi bgl = new sql_baglantisi();
        private Button seciliKoltukBtn = null;
        private void FrmYolcuKoltukSecimi_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 10; i++)
            {
                for (int j = 1; j <= 3; j++)
                {
                    Button Btn = new Button();
                    Btn.Location = new Point(25 + j * 45, 95 + i * 45);
                    Btn.Size = new System.Drawing.Size(45, 45);
                    Btn.BackColor = Color.RoyalBlue;
                    Btn.Text = $"{i}{(char)('A' + j - 1)}";
                    Btn.Name = Btn.Text;
                    this.Controls.Add(Btn);
                    Btn.Click += Koltuk_Click;
                }
            }
            for (int i = 1; i <= 10; i++)
            {
                for (int j = 1; j <= 3; j++)
                {
                    Button Btn = new Button();
                    Btn.Location = new Point(200 + j * 45, 95 + i * 45);
                    Btn.Size = new System.Drawing.Size(45, 45);
                    Btn.BackColor = Color.RoyalBlue;
                    Btn.Text = $"{i}{(char)('D' + j - 1)}";
                    Btn.Name = Btn.Text;
                    this.Controls.Add(Btn);
                    Btn.Click += Koltuk_Click;
                }
            }

            LblTC.Text = TC;
            LblUcusNo.Text = ucakNo;
            LblKoltukNo.Text = "-";
            DoluKoltuklariGoster();
        }
        private void Koltuk_Click(object sender, EventArgs e)
        {
            Button tiklanan = sender as Button;
            if (tiklanan.BackColor == Color.Gray)
            {
                MessageBox.Show("Bu koltuk zaten dolu.");
                return;
            }
            if (seciliKoltukBtn != null && seciliKoltukBtn.BackColor != Color.Gray)
            {
                seciliKoltukBtn.BackColor = Color.RoyalBlue;
            }
            tiklanan.BackColor = Color.Red;
            seciliKoltukBtn = tiklanan;
            LblKoltukNo.Text = tiklanan.Text;
        }

        private void DoluKoltuklariGoster()
        {
            SqlCommand komut = new SqlCommand("SELECT KoltukNo FROM Tbl_Biletler WHERE UcusId = @p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", ucusId);
            SqlDataReader dr = komut.ExecuteReader();

            while (dr.Read())
            {
                string koltukNo = dr[0].ToString();
                if (!string.IsNullOrWhiteSpace(koltukNo))
                {
                    Control[] bulunanlar = this.Controls.Find(koltukNo, true);
                    if (bulunanlar.Length > 0 && bulunanlar[0] is Button)
                    {
                        Button btn = (Button)bulunanlar[0];
                        btn.BackColor = Color.Gray;
                        btn.Enabled = false;
                    }
                }
            }

            bgl.baglanti().Close();
        }
        private void BtnKoltukSecimi_Click_1(object sender, EventArgs e)
        {
            string koltukNo = seciliKoltukBtn?.Text;
            if (string.IsNullOrEmpty(koltukNo))
            {
                MessageBox.Show("Lütfen bir koltuk seçiniz.");
                return;
            }
            // Aynı TC ile aynı uçuşa bilet var mı?
            SqlCommand kontrol1 = new SqlCommand("SELECT COUNT(*) FROM Tbl_Biletler WHERE UcusId = @p1 " +
                                                 "AND YolcuTC = @p2 AND KoltukNo IS NOT NULL", bgl.baglanti());
            kontrol1.Parameters.AddWithValue("@p1", ucusId);
            kontrol1.Parameters.AddWithValue("@p2", TC);
            int biletVarMi = (int)kontrol1.ExecuteScalar();
            bgl.baglanti().Close();
            if (biletVarMi > 0)
            {
                MessageBox.Show("Bu uçuş için zaten bir biletiniz var.");
                return;
            }

            // Uçuş kapasitesi kontrolü
            SqlCommand kontrol2 = new SqlCommand("SELECT COUNT(*) FROM Tbl_Biletler WHERE UcusId = @p1", bgl.baglanti());
            kontrol2.Parameters.AddWithValue("@p1", ucusId);
            int doluKoltukSayisi = (int)kontrol2.ExecuteScalar();
            bgl.baglanti().Close();

            if (doluKoltukSayisi >= 60)
            {
                MessageBox.Show("Bu uçuşun tüm koltukları dolu. Bilet alınamaz.");
                return;
            }

            // Koltuk dolu mu?
            SqlCommand kontrol3 = new SqlCommand("SELECT COUNT(*) FROM Tbl_Biletler WHERE UcusId = @p1 AND KoltukNo = @p2", bgl.baglanti());
            kontrol3.Parameters.AddWithValue("@p1", ucusId);
            kontrol3.Parameters.AddWithValue("@p2", koltukNo);
            int koltukDoluMu = (int)kontrol3.ExecuteScalar();
            bgl.baglanti().Close();

            if (koltukDoluMu > 0)
            {
                MessageBox.Show("Seçilen koltuk zaten dolu, lütfen başka koltuk seçiniz.");
                return;
            }

            // Kayıt işlemi
            SqlCommand komut = new SqlCommand("UPDATE Tbl_Biletler SET KoltukNo = @p3 WHERE YolcuTC = @p1 AND UcusId = @p2 AND KoltukNo IS NULL", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", TC);
            komut.Parameters.AddWithValue("@p2", ucusId);
            komut.Parameters.AddWithValue("@p3", koltukNo);
            int sonuc = komut.ExecuteNonQuery();
            bgl.baglanti().Close();

            if (sonuc > 0)
            {
                MessageBox.Show("Koltuk başarıyla atandı.");
            }
            else
            {
                MessageBox.Show("Koltuk ataması yapılamadı. Belki bu yolcunun bu uçuş için zaten koltuğu atanmıştır.");
            }

            bgl.baglanti().Close();

            MessageBox.Show("Koltuk başarıyla atandı.");

        }

    }
}

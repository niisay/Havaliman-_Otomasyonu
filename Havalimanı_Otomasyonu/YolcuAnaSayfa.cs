using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Havalimanı_Otomasyonu
{
    public partial class YolcuAnaSayfa : UserControl
    {
        public YolcuAnaSayfa()
        {
            InitializeComponent();
        }

        sql_baglantisi bgl = new sql_baglantisi();
        public string yolcuTC;
        private void YolcuAnaSayfa_Load(object sender, EventArgs e)
        {
            label1.Text = yolcuTC.ToString();
            SqlCommand komutNerden = new SqlCommand("SELECT DISTINCT UcusNerden FROM Tbl_Ucuslar", bgl.baglanti());
            SqlDataReader drNerden = komutNerden.ExecuteReader();
            while (drNerden.Read())
            {
                CmbNerden.Items.Add(drNerden[0].ToString());
            }
            bgl.baglanti().Close();
            SqlCommand komutNereye = new SqlCommand("SELECT DISTINCT UcusNereye FROM Tbl_Ucuslar", bgl.baglanti());
            SqlDataReader drNereye = komutNereye.ExecuteReader();
            while (drNereye.Read())
            {
                CmbNereye.Items.Add(drNereye[0].ToString());
            }
            bgl.baglanti().Close();
        }

        private void BtnUcusAra_Click(object sender, EventArgs e)
        {
            DateTime tarih;//Geçersiz tarih girişi yapıldıysa
            if (!DateTime.TryParse(MskGidisTarihi.Text, out tarih))
            {
                MessageBox.Show("Lütfen geçerli bir tarih giriniz (örnek: 15.06.2025)");
                return;
            }
            SqlCommand komut = new SqlCommand(@"SELECT U.UcusId, U.UcusNerden, U.UcusNereye, U.UcusTarihi 
            FROM Tbl_Ucuslar U WHERE U.UcusNerden = @p1 AND U.UcusNereye = @p2 
            AND CAST(U.UcusTarihi AS DATE) = @p3 AND U.UcusId NOT IN 
            (SELECT UcusId FROM Tbl_Biletler GROUP BY UcusId HAVING COUNT(*) >= 60)
            AND U.UcusId NOT IN (SELECT UcusId FROM Tbl_Biletler WHERE YolcuTC = @tc)", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", CmbNerden.Text);
            komut.Parameters.AddWithValue("@p2", CmbNereye.Text);
            komut.Parameters.AddWithValue("@p3", tarih.Date);
            komut.Parameters.AddWithValue("@tc", label1.Text);  // Yolcunun TC'si
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                FrmYolcuUcakArama fr = new FrmYolcuUcakArama();
                fr.nerden = CmbNerden.Text;
                fr.nereye = CmbNereye.Text;
                fr.tarih = DateTime.ParseExact(MskGidisTarihi.Text, "dd/MM/yyyy", null);
                fr.yolcuTC = label1.Text;
                fr.ShowDialog();
            }
            else
            {
                MessageBox.Show("Kayıtlı veya uygun uçuş bulunamadı. Kapasite dolmuş olabilir ya da zaten bilet almışsınız.");
            }

            bgl.baglanti().Close();
        }
    }

}    


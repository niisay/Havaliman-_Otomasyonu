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
    public partial class FrmYoneticiDetay: Form
    {
        public FrmYoneticiDetay()
        {
            InitializeComponent();
        }
        sql_baglantisi bgl = new sql_baglantisi();
        public string TC;
        private void FrmYoneticiDetay_Load(object sender, EventArgs e)
        { 
            // Bilgilerim Kısımın Verilerini Çekme
            LblTC.Text = TC;
            SqlCommand komut = new SqlCommand("Select YoneticiAd, YoneticiSoyad from " +
                                              "Tbl_Yoneticiler where YoneticiTC=@f1", bgl.baglanti());
            komut.Parameters.AddWithValue("@f1", TC);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                LblAd.Text = dr[0].ToString();
                LblSoyad.Text = dr[1].ToString();
            }
            // Personel Tablosunu Çekme
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter("Select * From Tbl_Personeller",bgl.baglanti());
            da1.Fill(dt1);
            dataGridView1.DataSource = dt1;
            // Uçuşlar Tablosunu Çekme
            DataTable dt2 = new DataTable();
            SqlDataAdapter da2 = new SqlDataAdapter("Select * From Tbl_Ucuslar", bgl.baglanti());
            da2.Fill(dt2);
            dataGridView2.DataSource = dt2;          
            dr.Close();
            bgl.baglanti().Close();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            Txtid.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            TxtAd.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            TxtSoyad.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            TxtSifre.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            TxtTC.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            TxtTelefon.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString(); 
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            SqlCommand komutkaydet = new SqlCommand("insert into Tbl_Personeller " +
                                                    "(PersonelAd,PersonelSoyad,PersonelSifre,PersonelTC,PersonelTelefon) " +
                                                    "values (@atama1,@atama2,@atama3,@atama4,@atama5)", bgl.baglanti());
            komutkaydet.Parameters.AddWithValue("@atama1", TxtAd.Text);
            komutkaydet.Parameters.AddWithValue("@atama2", TxtSoyad.Text);
            komutkaydet.Parameters.AddWithValue("@atama3", TxtSifre.Text);
            komutkaydet.Parameters.AddWithValue("@atama4", TxtTC.Text);
            komutkaydet.Parameters.AddWithValue("@atama5", TxtTelefon.Text);
            komutkaydet.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Personel Eklendi");
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            SqlCommand komutsil = new SqlCommand("Delete from Tbl_Personeller where Personelid=@p1", bgl.baglanti());
            komutsil.Parameters.AddWithValue("@p1", Txtid.Text);
            komutsil.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Kayıt Silindi", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }
        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            SqlCommand komutguncelle = new SqlCommand("Update Tbl_Personeller set PersonelAd=@p1,PersonelSoyad=@p2," +
                                                      "PersonelSifre=@p3,PersonelTC=@p4,PersonelTelefon=@p5 where Personelid=@p6"
                                                      , bgl.baglanti());
            komutguncelle.Parameters.AddWithValue("@p1", TxtAd.Text);
            komutguncelle.Parameters.AddWithValue("@p2", TxtSoyad.Text);
            komutguncelle.Parameters.AddWithValue("@p3", TxtSifre.Text);
            komutguncelle.Parameters.AddWithValue("@p4", TxtTC.Text);
            komutguncelle.Parameters.AddWithValue("@p5", TxtTelefon.Text);
            komutguncelle.Parameters.AddWithValue("@p6", Txtid.Text);
            
            komutguncelle.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Kayıt Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnYenile_Click(object sender, EventArgs e)
        {
            // Toplam yolcu sayısı
            SqlCommand komutyolcu = new SqlCommand("Select count(UcusId) From Tbl_Ucuslar",bgl.baglanti());
            SqlDataReader dr1 = komutyolcu.ExecuteReader();
            while (dr1.Read())
            {
                LblYolcuSayisi.Text = dr1[0].ToString();
            }
            //Toplam personel sayısı
            SqlCommand komutpersonel = new SqlCommand("Select count(*) From Tbl_Personeller",bgl.baglanti());
            SqlDataReader dr2 = komutpersonel.ExecuteReader();
            while (dr2.Read())
            {
                LblPersonelSayisi.Text = dr2[0].ToString();
            }
            //Toplam Uçuş SayısıD
            SqlCommand komutucus = new SqlCommand("Select count(UcusId) From Tbl_Ucuslar",bgl.baglanti());
            SqlDataReader dr3 = komutucus.ExecuteReader();
            while (dr3.Read())
            {
                LblUcusSayisi.Text = dr3[0].ToString();
            }
        }
        private void BtnGoruntule_Click(object sender, EventArgs e)
        {
            SqlCommand komutgoruntule = new SqlCommand("Select Duyuru From Tbl_Duyurular", bgl.baglanti());
            SqlDataReader dr4 = komutgoruntule.ExecuteReader();
            while (dr4.Read())
            {
                RchDuyuru.Text = dr4[0].ToString();
            }
        }
        private void BtnBilgiGuncelle_Click(object sender, EventArgs e)
        {
            FrmYoneticiBilgiDuzenle frm = new FrmYoneticiBilgiDuzenle();
            frm.TC = LblTC.Text;
            frm.ShowDialog();
        }
    }
}

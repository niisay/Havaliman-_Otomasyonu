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
    public partial class FrmPersonelDetay : Form
    {
        public FrmPersonelDetay()
        {
            InitializeComponent();
        }

        public string TC;
        sql_baglantisi bgl = new sql_baglantisi();

        private void FrmPersonelDetay_Load(object sender, EventArgs e)
        {
            LblTC.Text = TC;

            // Ad Soyad, TC veri çekme
            SqlCommand komut1 = new SqlCommand("Select PersonelAd, PersonelSoyad from Tbl_Personeller where PersonelTC=@p1", bgl.baglanti());
            komut1.Parameters.AddWithValue("@p1", TC);
            SqlDataReader dr1 = komut1.ExecuteReader();
            while (dr1.Read())
            {
                LblAdSoyad.Text = dr1[0].ToString() + "  " + dr1[1].ToString();
            }
            bgl.baglanti().Close();

            // Uçuşları datagride çekme
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter("Select * From Tbl_Ucuslar", bgl.baglanti());
            da1.Fill(dt1);
            dataGridView1.DataSource = dt1;

            DataTable dt2 = new DataTable();
            SqlDataAdapter da2 = new SqlDataAdapter("Select * From Tbl_Biletler", bgl.baglanti());
            da2.Fill(dt2);
            dataGridView2.DataSource = dt2;

            // Nereden ve Nereye comcoboxlara veri çekme
            SqlCommand komutNerden = new SqlCommand("SELECT DISTINCT UcusNerden FROM Tbl_Ucuslar", bgl.baglanti());
            SqlDataReader drNerden = komutNerden.ExecuteReader();
            while (drNerden.Read())
            {
                CmbNereden.Items.Add(drNerden[0].ToString());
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen1 = dataGridView1.SelectedCells[0].RowIndex;
            TxtUcusidU.Text = dataGridView1.Rows[secilen1].Cells[0].Value.ToString();
            TxtUcusNo.Text = dataGridView1.Rows[secilen1].Cells[1].Value.ToString();
            CmbNereden.Text = dataGridView1.Rows[secilen1].Cells[2].Value.ToString();
            CmbNereye.Text = dataGridView1.Rows[secilen1].Cells[3].Value.ToString();

            if (dataGridView1.Rows[secilen1].Cells[4].Value != DBNull.Value)
            {
                DateTime ucusTarihi = Convert.ToDateTime(dataGridView1.Rows[secilen1].Cells[4].Value);
                MskUcusTarihi.Text = ucusTarihi.ToString("dd.MM.yyyy");
            }
            else
            {
                MskUcusTarihi.Text = ""; // veya "01.01.2025" gibi bir varsayılan tarih
            }

            MskUcusSaati.Text = dataGridView1.Rows[secilen1].Cells[5].Value.ToString();
            MskVarisSaati.Text = dataGridView1.Rows[secilen1].Cells[6].Value.ToString();    
        }
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen2 = dataGridView2.SelectedCells[0].RowIndex;
            TxtBiletid.Text = dataGridView2.Rows[secilen2].Cells[0].Value.ToString();
            TxtUcusidB.Text = dataGridView2.Rows[secilen2].Cells[1].Value.ToString();
            MskTC.Text = dataGridView2.Rows[secilen2].Cells[2].Value.ToString();
            TxtKoltukNo.Text = dataGridView2.Rows[secilen2].Cells[3].Value.ToString();
        }
        private void BtnEkle_Click(object sender, EventArgs e)
        {
            SqlCommand komutkaydet = new SqlCommand("insert into Tbl_Ucuslar (UcusNo,UcusNerden,UcusNereye,UcusTarihi,UcusSaati,VarisSaati) values (@atama1,@atama2,@atama3,@atama4,@atama5,@atama6)", bgl.baglanti());
            komutkaydet.Parameters.AddWithValue("@atama1", TxtUcusNo.Text);
            komutkaydet.Parameters.AddWithValue("@atama2", CmbNereden.Text);
            komutkaydet.Parameters.AddWithValue("@atama3", CmbNereye.Text);
            komutkaydet.Parameters.AddWithValue("@atama4", Convert.ToDateTime(MskUcusTarihi.Text)); // Tarihi DateTime olarak al
            komutkaydet.Parameters.AddWithValue("@atama5", MskUcusSaati.Text);
            komutkaydet.Parameters.AddWithValue("@atama6", MskVarisSaati.Text);
            komutkaydet.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Uçuş Eklendi");
        }
        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            SqlCommand komutguncelle = new SqlCommand("Update Tbl_Ucuslar set UcusNo=@u1,UcusNerden=@u2,UcusNereye=@u3,UcusTarihi=@u4,UcusSaati=@u5,VarisSaati=@u6 where UcusId=@u7", bgl.baglanti());
            komutguncelle.Parameters.AddWithValue("@u1", TxtUcusNo.Text);
            komutguncelle.Parameters.AddWithValue("@u2", CmbNereden.Text);
            komutguncelle.Parameters.AddWithValue("@u3", CmbNereye.Text);
            komutguncelle.Parameters.AddWithValue("@u4", Convert.ToDateTime(MskUcusTarihi.Text)); // Güncellemede de tarih dönüşümü
            komutguncelle.Parameters.AddWithValue("@u5", MskUcusSaati.Text);
            komutguncelle.Parameters.AddWithValue("@u6", MskVarisSaati.Text);
            komutguncelle.Parameters.AddWithValue("@u7", TxtUcusidU.Text);
            komutguncelle.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Kayıt Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void BtnYolcuEkleme_Click(object sender, EventArgs e)
        {
            SqlCommand komutyolcu = new SqlCommand("insert into Tbl_Biletler (UcusId,YolcuTC,KoltukNo) values (@a1,@a2,@a3)", bgl.baglanti());
            komutyolcu.Parameters.AddWithValue("@a1", TxtUcusidB.Text);
            komutyolcu.Parameters.AddWithValue("@a2", MskTC.Text);
            komutyolcu.Parameters.AddWithValue("@a3", TxtKoltukNo.Text);
            komutyolcu.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Yolcu Eklendi");
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            SqlCommand komutsil = new SqlCommand("Delete from Tbl_Biletler where YolcuTC=@p1", bgl.baglanti());
            komutsil.Parameters.AddWithValue("@p1", MskTC.Text);
            komutsil.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Kayıt Silindi", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void BtnOlustur_Click(object sender, EventArgs e)
        {
            SqlCommand komut = new SqlCommand("insert into Tbl_Duyurular (duyuru) values (@duyuru1)", bgl.baglanti());
            komut.Parameters.AddWithValue("@duyuru1", RchDuyuru.Text);
            komut.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Duyuru Oluşturuldu");
        }
       
    }
}


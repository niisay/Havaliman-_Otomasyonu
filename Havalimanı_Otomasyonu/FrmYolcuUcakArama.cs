using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Havalimanı_Otomasyonu
{
    public partial class FrmYolcuUcakArama : Form
    {
        public FrmYolcuUcakArama()
        {
            InitializeComponent();
        }

        public string nerden;
        public string nereye;
        public DateTime tarih;
        public string yolcuTC;

        sql_baglantisi bgl = new sql_baglantisi();

        private void FrmYolcuUcakArama_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            SqlCommand komut = new SqlCommand(
                "SELECT * FROM Tbl_Ucuslar WHERE UcusNerden = @p1 AND UcusNereye = @p2 AND CAST(UcusTarihi AS DATE) = @p3",
                bgl.baglanti());

            komut.Parameters.AddWithValue("@p1", nerden);
            komut.Parameters.AddWithValue("@p2", nereye);
            komut.Parameters.AddWithValue("@p3", tarih.Date);

            SqlDataAdapter da = new SqlDataAdapter(komut);
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            bgl.baglanti().Close();
        }

        private void BtnBiletAl_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var secilen = dataGridView1.SelectedRows[0];
                int ucusId = Convert.ToInt32(secilen.Cells["UcusId"].Value);

                // 1. Uçuş kapasitesi kontrolü
                SqlCommand kapasiteKontrol = new SqlCommand(
                    "SELECT COUNT(*) FROM Tbl_Biletler WHERE UcusId = @p1",
                    bgl.baglanti());
                kapasiteKontrol.Parameters.AddWithValue("@p1", ucusId);
                int biletSayisi = (int)kapasiteKontrol.ExecuteScalar();
                bgl.baglanti().Close();

                if (biletSayisi >= 60)
                {
                    MessageBox.Show("Bu uçuşta boş koltuk kalmamıştır.");
                    return;
                }

                // 2. Yolcunun daha önce bu uçuşa bilet alıp almadığı
                SqlCommand yolcuKontrol = new SqlCommand(
                    "SELECT COUNT(*) FROM Tbl_Biletler WHERE UcusId = @p1 AND YolcuTC = @p2",
                    bgl.baglanti());
                yolcuKontrol.Parameters.AddWithValue("@p1", ucusId);
                yolcuKontrol.Parameters.AddWithValue("@p2", yolcuTC);
                int yolcuVarMi = (int)yolcuKontrol.ExecuteScalar();
                bgl.baglanti().Close();

                if (yolcuVarMi > 0)
                {
                    MessageBox.Show("Bu uçuş için zaten bilet aldınız.");
                    return;
                }

                // 3. Bilet kaydını ekle (koltukNo boş bırakılır)
                SqlCommand biletEkle = new SqlCommand(
                    "INSERT INTO Tbl_Biletler (UcusId, YolcuTC, KoltukNo) VALUES (@p1, @p2, NULL)",
                    bgl.baglanti());
                biletEkle.Parameters.AddWithValue("@p1", ucusId);
                biletEkle.Parameters.AddWithValue("@p2", yolcuTC);

                int sonuc = biletEkle.ExecuteNonQuery();
                bgl.baglanti().Close();

                if (sonuc > 0)
                {
                    MessageBox.Show("Bilet başarıyla alındı.");
                    this.Close(); // Formu kapat
                }
                else
                {
                    MessageBox.Show("Bilet alma işlemi başarısız.");
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir uçuş seçiniz.");
            }
        }

    }
}


using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Havalimanı_Otomasyonu
{
    public partial class YolcuUcuslarim : UserControl
    {
        public YolcuUcuslarim()
        {
            InitializeComponent();
        }

        sql_baglantisi bgl = new sql_baglantisi();
        public string yolcuTC;  // Dışarıdan atanmalı (login sonrası)

        private void YolcuUcuslarim_Load(object sender, EventArgs e)
        {
            AktifUcuslariGetir();
            GecmisUcuslariGetir();

            // Kolonlar otomatik gelsin
            dataGridView1.AutoGenerateColumns = true;
            dataGridView2.AutoGenerateColumns = true;
        }

        private void AktifUcuslariGetir()
        {
            DataTable dtAktif = new DataTable();

            SqlCommand komut = new SqlCommand(@"
                SELECT 
                    U.UcusNo,
                    U.UcusNerden AS [Nereden],
                    U.UcusNereye AS [Nereye],
                    U.UcusTarihi AS [Tarih],
                    U.UcusSaati AS [UcusSaati],
                    U.VarisSaati AS [VarisSaati],
                    B.KoltukNo AS [Koltuk]
                FROM Tbl_Biletler B
                INNER JOIN Tbl_Ucuslar U ON B.UcusId = U.UcusId
                WHERE B.YolcuTC = @tc
                AND CAST(U.UcusTarihi AS DATE) >= @bugun
                ORDER BY U.UcusTarihi ASC", bgl.baglanti());

            komut.Parameters.AddWithValue("@tc", yolcuTC);
            komut.Parameters.AddWithValue("@bugun", DateTime.Today);

            SqlDataAdapter da = new SqlDataAdapter(komut);
            da.Fill(dtAktif);
            dataGridView1.DataSource = dtAktif;
            bgl.baglanti().Close();
        }

        private void GecmisUcuslariGetir()
        {
            DataTable dtGecmis = new DataTable();

            SqlCommand komut = new SqlCommand(@"
                SELECT 
                    U.UcusNo,
                    U.UcusNerden AS [Nereden],
                    U.UcusNereye AS [Nereye],
                    U.UcusTarihi AS [Tarih],
                    U.UcusSaati AS [UcusSaati],
                    U.VarisSaati AS [VarisSaati],
                    B.KoltukNo AS [Koltuk]
                FROM Tbl_Biletler B
                INNER JOIN Tbl_Ucuslar U ON B.UcusId = U.UcusId
                WHERE B.YolcuTC = @tc
                AND CAST(U.UcusTarihi AS DATE) < @bugun
                ORDER BY U.UcusTarihi DESC", bgl.baglanti());

            komut.Parameters.AddWithValue("@tc", yolcuTC);
            komut.Parameters.AddWithValue("@bugun", DateTime.Today);

            SqlDataAdapter da = new SqlDataAdapter(komut);
            da.Fill(dtGecmis);
            dataGridView2.DataSource = dtGecmis;
            bgl.baglanti().Close();
        }
    }
}


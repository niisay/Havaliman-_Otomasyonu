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
    public partial class FrmBilgiDuzenle: Form
    {
        public FrmBilgiDuzenle()
        {
            InitializeComponent();
        }
        public string TC;

        sql_baglantisi bgl = new sql_baglantisi();

        private void FrmBilgiDuzenle_Load(object sender, EventArgs e)
        {
            MskTC.Text = TC;
            SqlCommand komut = new SqlCommand("Select * from Tbl_Yolcular where YolcuTC=@p1", bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", MskTC.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                TxtYolcuAd.Text = dr[1].ToString();
                TxtYolcuSoyad.Text = dr[2].ToString();
                TxtSifre.Text = dr[3].ToString();
                MskTel.Text = dr[5].ToString();
               
            }

        }
        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            SqlCommand komut2 = new SqlCommand("update Tbl_Yolcular set YolcuAd=@p1, YolcuSoyad=@p2, YolcuTC=@p3, YolcuSifre=@p4 where YolcuTel=@p5", bgl.baglanti());
            komut2.Parameters.AddWithValue("@p1", TxtYolcuAd.Text);
            komut2.Parameters.AddWithValue("@p2", TxtYolcuSoyad.Text);
            komut2.Parameters.AddWithValue("@p3", MskTC.Text);
            komut2.Parameters.AddWithValue("@p4", TxtSifre.Text);
            komut2.Parameters.AddWithValue("@p5", MskTel.Text);
            komut2.ExecuteNonQuery();
            bgl.baglanti().Close();
            MessageBox.Show("Bilgileriniz Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

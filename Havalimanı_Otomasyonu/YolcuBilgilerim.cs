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
    public partial class YolcuBilgilerim: UserControl
    {
        
        public YolcuBilgilerim()
        {
            InitializeComponent();
        }
        

        sql_baglantisi bgl = new sql_baglantisi();

        public string yolcuTC;
        public void YolcuBilgilerim_Load(object sender, EventArgs e)
        {
            
            SqlCommand komut = new SqlCommand("Select YolcuAd,YolcuSoyad,YolcuSifre,YolcuTC,YolcuTelefon,YolcuCinsiyet From Tbl_Yolcular where YolcuTC=@p1",bgl.baglanti());
            komut.Parameters.AddWithValue("@p1",yolcuTC);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                LblAd.Text = dr[0].ToString();
                LblSoyad.Text = dr[1].ToString();
                LblSifre.Text = dr[2].ToString();
                LblTC.Text = dr[3].ToString();
                LblTel.Text = dr[4].ToString();
                LblCinsiyet.Text = dr[5].ToString();
            }
            bgl.baglanti().Close();
        }

        private void LnkBilgiDuzenle_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmBilgiDuzenle frm = new FrmBilgiDuzenle();
            frm.TC = LblTC.Text;
            frm.Show();
        }
    }
}

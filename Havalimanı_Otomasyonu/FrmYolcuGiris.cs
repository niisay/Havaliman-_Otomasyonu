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
    public partial class FrmYolcuGiris: Form
    {
        public FrmYolcuGiris()
        {
            InitializeComponent();
        }
        
        private void LnkUyeOl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmUyelikOlusturma frm = new FrmUyelikOlusturma();
            frm.ShowDialog();  
        }

        sql_baglantisi bgl = new sql_baglantisi();
        private void BtnGirisYap_Click(object sender, EventArgs e)
        {
             SqlCommand komut = new SqlCommand("Select * From Tbl_Yolcular Where YolcuTC=@p1 and YolcuSifre=@p2" ,bgl.baglanti());
            komut.Parameters.AddWithValue("@p1", MskTC.Text);
            komut.Parameters.AddWithValue("@p2", TxtSifre.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                FrmYolcuDetay frm = new FrmYolcuDetay();
                frm.TC = MskTC.Text;
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı TC veya Şifre Girişi");
            }
            bgl.baglanti().Close();
        }

    }
}

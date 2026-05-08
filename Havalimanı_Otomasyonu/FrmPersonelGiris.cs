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
    public partial class FrmPersonelGiris: Form
    {
        public FrmPersonelGiris()
        {
            InitializeComponent();
        }
        sql_baglantisi bgl = new sql_baglantisi();
   

        private void BtnGirisYap_Click(object sender, EventArgs e)
        {
           
            SqlCommand komut = new SqlCommand("SELECT * FROM Tbl_Personeller WHERE PersonelTC = @p1 AND PersonelSifre = @p2", bgl.baglanti());

           
            komut.Parameters.AddWithValue("@p1", MskTC.Text);
            komut.Parameters.AddWithValue("@p2", TxtSifre.Text);

            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                FrmPersonelDetay frm = new FrmPersonelDetay();
                frm.TC = MskTC.Text;
                frm.Show();
                
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı TC ya da Şifre");
            }
            bgl.baglanti().Close(); 
        }

    }
}

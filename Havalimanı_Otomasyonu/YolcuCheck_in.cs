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
    public partial class YolcuCheck_in: UserControl
    {
        public YolcuCheck_in()
        {
            InitializeComponent();
        }

        sql_baglantisi bgl = new sql_baglantisi();
        private void BtnCheck_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtUcusNo.Text) || string.IsNullOrWhiteSpace(TxtTC.Text))
            {
                MessageBox.Show("Lütfen Uçak No ve TC giriniz.");
                return;
            }
            if (bgl.baglanti().State == ConnectionState.Closed)
                bgl.baglanti().Open();
            SqlCommand komut = new SqlCommand(@"SELECT U.UcusId, U.UcusTarihi FROM Tbl_Ucuslar 
                                              U INNER JOIN Tbl_Biletler B ON U.UcusId = B.UcusId 
                                              WHERE B.YolcuTC = @tc AND U.UcusNo = @ucakno", bgl.baglanti());
            komut.Parameters.AddWithValue("@tc", TxtTC.Text);
            komut.Parameters.AddWithValue("@ucakno", TxtUcusNo.Text);

            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                DateTime ucusTarihi = Convert.ToDateTime(dr["UcusTarihi"]);
                int ucusId = Convert.ToInt32(dr["UcusId"]);
                if ((ucusTarihi - DateTime.Today).TotalDays <= 1)
                {
                    FrmYolcuKoltukSecimi frm = new FrmYolcuKoltukSecimi();
                    frm.TC = TxtTC.Text;
                    frm.ucakNo = TxtUcusNo.Text;
                    frm.ucusId = ucusId ;
                    frm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Check-in için henüz erken. Uçuştan 1 gün önce yapılabilir.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Bu bilgilere ait kayıtlı bir bilet bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            bgl.baglanti().Close();
        }
    }
}

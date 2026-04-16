using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HastaTakipSistemi
{
    public partial class frmIstatistic : Form
    {
        public frmIstatistic()
        {
            InitializeComponent();
        }
        frmSqlBaglanti bgl = new frmSqlBaglanti();

        private void frmIstatistic_Load(object sender, EventArgs e)
        {
            toplamHasta();
            yasOrtalama();
            erkekSayısı();
            kadınSayısı();
            exSayısı();
        }
        private void toplamHasta()
        {
            SqlCommand toplam = new SqlCommand("select Count(*) from tbl_HastaBilgileri",bgl.baglan());
            SqlDataReader dr = toplam.ExecuteReader();
            while (dr.Read())
            {
                lblToplamHasta.Text = dr[0].ToString();
            }
        }
        private void yasOrtalama()
        {
            SqlCommand ortalama = new SqlCommand("select AVG(hYas) from tbl_HastaBilgileri", bgl.baglan());
            SqlDataReader dr = ortalama.ExecuteReader();
            while (dr.Read())
            {
                lblYasOrtalaması.Text = dr[0].ToString();
            }
        }
        private void erkekSayısı()
        {
            SqlCommand erkekSayısı = new SqlCommand("select COUNT(*) from tbl_HastaBilgileri where hCinsiyet ='Erkek'", bgl.baglan());
            SqlDataReader dr = erkekSayısı.ExecuteReader();
            while (dr.Read())
            {
                lblErkekHasta.Text = dr[0].ToString();
            }
        }
        private void kadınSayısı()
        {
            SqlCommand kadınSayısı = new SqlCommand("select COUNT(*) from tbl_HastaBilgileri where hCinsiyet ='Kadın'", bgl.baglan());
            SqlDataReader dr = kadınSayısı.ExecuteReader();
            while (dr.Read())
            {
                lblKadınHasta.Text = dr[0].ToString();
            }
        }
        private void exSayısı()
        {
            SqlCommand exSayısı = new SqlCommand("select COUNT(*) from tbl_HastaBilgileri where hExMi = 1", bgl.baglan());
            SqlDataReader dr = exSayısı.ExecuteReader();
            while (dr.Read())
            {
                lblExHasta.Text = dr[0].ToString();
            }
        }
    }
}

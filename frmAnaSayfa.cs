using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaTakipSistemi
{
    public partial class frmAnaSayfa : Form
    {
        public frmAnaSayfa()
        {
            InitializeComponent();
        }
        frmSqlBaglanti bgl = new frmSqlBaglanti();

        private void frmAnaSayfa_Load(object sender, EventArgs e)
        {
            Listele();
            durumDoldur();
            bolumDoldur();

        }
        private void Listele ()
        {
            SqlCommand liste = new SqlCommand("listele",bgl.baglan());
            SqlDataAdapter da = new SqlDataAdapter(liste);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void durumDoldur()
        {
            SqlCommand durum = new SqlCommand("durumDoldur", bgl.baglan());
            SqlDataAdapter da = new SqlDataAdapter(durum);
            DataTable dt = new DataTable();
            da.Fill(dt);
            txtDurum.DataSource = dt;
            txtDurum.DisplayMember = "durumAD";
            txtDurum.ValueMember = "durumID";
        }
        private void bolumDoldur()
        {
            SqlCommand bolum = new SqlCommand("bolumDoldur", bgl.baglan());
            SqlDataAdapter da = new SqlDataAdapter(bolum);
            DataTable dt = new DataTable();
            da.Fill(dt);
            txtBolum.DataSource = dt;
            txtBolum.DisplayMember = "bolumAd";
            txtBolum.ValueMember = "bolumID";

        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtID.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            txtAD.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtSoyad.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            txtTC.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtTelefon.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            txtYas.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
            txtCinsiyet.Text = dataGridView1.Rows[secilen].Cells[6].Value.ToString();
            txtSikayet.Text =dataGridView1.Rows[secilen].Cells[7].Value.ToString();
            txtTarih.Text = dataGridView1.Rows[secilen].Cells[8].Value.ToString();
            txtDurum.SelectedValue = dataGridView1.Rows[secilen].Cells[9].Value.ToString();
            txtBolum.SelectedValue = dataGridView1.Rows[secilen].Cells[10].Value.ToString();
            lblEx.Text= dataGridView1.Rows[secilen].Cells[11].Value.ToString();



        }

        private void rbEvet_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEvet.Checked == true)
            {
                lblEx.Text = "True";
            }
            else
            {
                lblEx.Text = "False";
            }
        }
        private void lblEx_TextChanged(object sender, EventArgs e)
        {
            if (lblEx.Text == "True")
            {
                rbEvet.Checked = true;
            }
            else
            {
                rbHayir.Checked = true;
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtAD.Text != "" && txtSoyad.Text != "" && txtBolum.Text != "" && txtCinsiyet.Text != "" && txtSikayet.Text != "" && txtBolum.Text != "" && txtTC.Text != "" && txtTelefon.Text !="" && txtYas.Text !="") 
            {
                kaydet();
            }
            else
            {
                MessageBox.Show("Lütfen İlgili Tüm Alanları Doldurunuz!","Kayıt Başarısız",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            
        }
        private void kaydet()
        {
            SqlCommand kaydet = new SqlCommand("kaydet", bgl.baglan());
            kaydet.CommandType = CommandType.StoredProcedure;
            kaydet.Parameters.AddWithValue("ad", txtAD.Text.ToString());
            kaydet.Parameters.AddWithValue("soyad", txtSoyad.Text.ToString());
            kaydet.Parameters.AddWithValue("tc", txtTC.Text.ToString());
            kaydet.Parameters.AddWithValue("tel", txtTelefon.Text.ToString());
            kaydet.Parameters.AddWithValue("yas", int.Parse(txtYas.Text.ToString()));
            kaydet.Parameters.AddWithValue("cinsiyet", txtCinsiyet.Text.ToString());
            kaydet.Parameters.AddWithValue("sikayet", txtSikayet.Text.ToString());
            kaydet.Parameters.AddWithValue("tarih", DateTime.Now);
            kaydet.Parameters.AddWithValue("durum", txtDurum.SelectedValue.ToString());
            kaydet.Parameters.AddWithValue("bolum", txtBolum.SelectedValue.ToString());

            if (lblEx.Text == "True")
            {
                kaydet.Parameters.AddWithValue("ex", 1);
            }
            else
            {
                kaydet.Parameters.AddWithValue("ex", 0);
            }
            kaydet.ExecuteNonQuery();
            MessageBox.Show("Kayıt Başarıyla Eklendi", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            sil();
        }
        private void sil ()
        {
            DialogResult dr = MessageBox.Show($"{txtID.Text} numaralı kayıt silinecek. Onaylıyor musunuz ?","Onay",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                SqlCommand sil = new SqlCommand("sil", bgl.baglan());
                sil.CommandType = CommandType.StoredProcedure;
                sil.Parameters.AddWithValue("id", int.Parse(txtID.Text));
                sil.ExecuteNonQuery();
               MessageBox.Show("Kayıt Başarıyla Silindi","Silme Başarılı",MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
            }


        }

        private void btnGüncelle_Click(object sender, EventArgs e)
        {
          guncelle();
            Listele();
        }
        private void guncelle()
        {
            DialogResult dr = MessageBox.Show($"{txtID.Text} numaralı kayıt güncellenecek. Onaylıyor musunuz ?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                SqlCommand guncelle = new SqlCommand("guncelle", bgl.baglan());
                guncelle.CommandType = CommandType.StoredProcedure;
                guncelle.Parameters.AddWithValue("id", int.Parse(txtID.Text));
                guncelle.Parameters.AddWithValue("ad", txtAD.Text.ToString());
                guncelle.Parameters.AddWithValue("soyad", txtSoyad.Text.ToString());
                guncelle.Parameters.AddWithValue("tc", txtTC.Text.ToString());
                guncelle.Parameters.AddWithValue("tel", txtTelefon.Text.ToString());
                guncelle.Parameters.AddWithValue("yas", int.Parse(txtYas.Text.ToString()));
                guncelle.Parameters.AddWithValue("cinsiyet", txtCinsiyet.Text.ToString());
                guncelle.Parameters.AddWithValue("sikayet", txtSikayet.Text.ToString());
                guncelle.Parameters.AddWithValue("tarih", DateTime.Now);
                guncelle.Parameters.AddWithValue("durum", txtDurum.SelectedValue);
                guncelle.Parameters.AddWithValue("bolum", txtBolum.SelectedValue);
                if (lblEx.Text == "True")
                {
                    guncelle.Parameters.AddWithValue("ex", 1);

                }
                else
                {
                    guncelle.Parameters.AddWithValue("ex", 0);
                }
                guncelle.ExecuteNonQuery();
                MessageBox.Show("Güncelleme İşlemi Başarılı !", "Güncelleme", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
        private void temizle()
        {
            txtAD.Text = "";
            txtSoyad.Text = "";
            txtBolum.Text = "";
            txtCinsiyet.Text = "";
            txtCinsiyet.Text = "";
            txtDurum.Text = "";
            txtSikayet.Text = "";
            txtID.Text = "";
            txtTarih.Text = "";
            txtTC.Text = "";
            txtTelefon.Text = "";
            txtYas.Text = "";
            rbHayir.Checked = false;
            lblEx.Text = "False";
        }

        private void btnFormuTemizle_Click(object sender, EventArgs e)
        {
            temizle();
        }

        private void btnİstatistik_Click(object sender, EventArgs e)
        {
            frmIstatistic frm = new frmIstatistic();
            frm.Show();

        }
    }
}

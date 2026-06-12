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

namespace Kutuphane_Otomasyonu
{
    public partial class KitapListelefrm : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=Kutuphane_Otomasyonu;Integrated Security=True");
        DataSet daset = new DataSet();
        public KitapListelefrm()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtBarkodNo.Text = dataGridView1.CurrentRow.Cells["barkodno"].Value.ToString();
            txtKitapAdi.Text = dataGridView1.CurrentRow.Cells["kitapadi"].Value.ToString();
            txtYazar.Text = dataGridView1.CurrentRow.Cells["yazari"].Value.ToString();
            txtYayinevi.Text = dataGridView1.CurrentRow.Cells["yayinevi"].Value.ToString();
            txtSayfaSayisi.Text = dataGridView1.CurrentRow.Cells["sayfasayisi"].Value.ToString();
            comboTuru.Text = dataGridView1.CurrentRow.Cells["turu"].Value.ToString();
            txtStokSayisi.Text = dataGridView1.CurrentRow.Cells["stoksayisi"].Value.ToString();
            txtRafNo.Text = dataGridView1.CurrentRow.Cells["rafno"].Value.ToString();
            txtAciklama.Text = dataGridView1.CurrentRow.Cells["aciklama"].Value.ToString();
        }

        private void KitapListelefrm_Load(object sender, EventArgs e)
        {
            KitapListele();
        }
        private void KitapListele()
        {
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select * from Kitap", baglanti);
            if (daset.Tables["Kitap"] != null) daset.Tables["Kitap"].Clear();
            adtr.Fill(daset, "Kitap");
            dataGridView1.DataSource = daset.Tables["Kitap"];
            baglanti.Close();
        }

        private void txtAraTc_TextChanged(object sender, EventArgs e)
        {
            daset.Tables["Kitap"].Clear();
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select * from Kitap where kitapadi like '%" + txtKitapAdi.Text + "%'", baglanti);
            adtr.Fill(daset, "Kitap");
            dataGridView1.DataSource = daset.Tables["Kitap"];
            baglanti.Close();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update Kitap set barkodno=@barkodno, yazari=@yazari, yayinevi=@yayinevi, sayfasayisi=@sayfasayisi, turu=@turu, stoksayisi=@stoksayisi, rafno=@rafno, aciklama=@aciklama where kitapadi=@kitapadi", baglanti);

            komut.Parameters.AddWithValue("@barkodno", txtBarkodNo.Text);
            komut.Parameters.AddWithValue("@kitapadi", txtKitapAdi.Text);
            komut.Parameters.AddWithValue("@yazari", txtYazar.Text);
            komut.Parameters.AddWithValue("@yayinevi", txtYayinevi.Text);
            komut.Parameters.AddWithValue("@sayfasayisi", txtSayfaSayisi.Text);
            komut.Parameters.AddWithValue("@turu", comboTuru.Text);
            komut.Parameters.AddWithValue("@stoksayisi", txtStokSayisi.Text);
            komut.Parameters.AddWithValue("@rafno", txtRafNo.Text);
            komut.Parameters.AddWithValue("@aciklama", txtAciklama.Text);

            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kitap bilgileri güncellendi.");
            KitapListele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("delete from Kitap where barkodno=@barkodno", baglanti);
            komut.Parameters.AddWithValue("@barkodno", txtBarkodNo.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kitap silindi.");
            KitapListele();
            Temizle();
        }
        private void Temizle()
        {
            foreach (Control item in Controls)
            {
                if (item is TextBox) item.Text = "";
            }
        }
        private void btnIptal_Click(object sender, EventArgs e) { this.Close(); }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnIptal_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

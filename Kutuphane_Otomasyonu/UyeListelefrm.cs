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
    public partial class UyeListelefrm : Form
    {
        // 1. Bağlantı ve DataSet tanımlamaları
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=Kutuphane_Otomasyonu;Integrated Security=True");
        DataSet daset = new DataSet();

        public UyeListelefrm()
        {
            InitializeComponent();
        }

        private void UyeListelefrm_Load(object sender, EventArgs e)
        {
            uyelistele();
        }

        private void uyelistele()
        {
            // Tabloyu güvenli şekilde hazırla
            if (!daset.Tables.Contains("Uye")) daset.Tables.Add("Uye");
            daset.Tables["Uye"].Clear();

            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select * from Uye", baglanti);
            adtr.Fill(daset, "Uye");
            dataGridView1.DataSource = daset.Tables["Uye"];
            baglanti.Close();
        }

        private void txtTC_TextChanged(object sender, EventArgs e)
        {
            // TC ile arama yapıldığında ilgili kutuları otomatik doldurur
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from Uye where tc like @tc", baglanti);
            komut.Parameters.AddWithValue("@tc", txtTC.Text);
            SqlDataReader read = komut.ExecuteReader();

            while (read.Read())
            {
                txtAdSoyad.Text = read["adsoyad"].ToString();
                txtYas.Text = read["yas"].ToString();
                comboCinsiyet.Text = read["cinsiyet"].ToString();
                txtTelefon.Text = read["telefon"].ToString();
                txtAdres.Text = read["adres"].ToString();
                txtMail.Text = read["email"].ToString();
                txtOkunanKitap.Text = read["okukitapsayisi"].ToString();
            }
            baglanti.Close();
        }

        private void txtAraTc_TextChanged(object sender, EventArgs e)
        {
            // Grid'de anlık filtreleme yapar
            daset.Tables["Uye"].Clear();
            baglanti.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("select * from Uye where tc like '%" + txtAraTc.Text + "%'", baglanti);
            adtr.Fill(daset, "Uye");
            dataGridView1.DataSource = daset.Tables["Uye"];
            baglanti.Close();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("update Uye set adsoyad=@adsoyad, yas=@yas, cinsiyet=@cinsiyet, telefon=@telefon, adres=@adres, email=@email, okukitapsayisi=@okukitapsayisi where tc=@tc", baglanti);
            komut.Parameters.AddWithValue("@tc", txtTC.Text);
            komut.Parameters.AddWithValue("@adsoyad", txtAdSoyad.Text);
            komut.Parameters.AddWithValue("@yas", txtYas.Text);
            komut.Parameters.AddWithValue("@cinsiyet", comboCinsiyet.Text);
            komut.Parameters.AddWithValue("@telefon", txtTelefon.Text);
            komut.Parameters.AddWithValue("@adres", txtAdres.Text);
            komut.Parameters.AddWithValue("@email", txtMail.Text);
            komut.Parameters.AddWithValue("@okukitapsayisi", int.Parse(txtOkunanKitap.Text));
            komut.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Güncelleme başarılı.");
            uyelistele();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("delete from Uye where tc=@tc", baglanti);
            komut.Parameters.AddWithValue("@tc", dataGridView1.CurrentRow.Cells["tc"].Value.ToString());
            komut.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Silme İşlemi gerçekleşti");
            uyelistele();
            Temizle();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtTC.Text = dataGridView1.CurrentRow.Cells["tc"].Value.ToString();
        }

        private void Temizle()
        {
            foreach (Control item in Controls)
            {
                if (item is TextBox) item.Text = "";
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtAdSoyad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtYas_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboCinsiyet_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtTelefon_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAdres_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtOkunanKitap_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

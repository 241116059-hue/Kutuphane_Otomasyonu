using DevExpress.XtraEditors.TextEditController.Utils;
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
public partial class EmanetKitapVerfrm : Form
    {
        public EmanetKitapVerfrm()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=Kutuphane_Otomasyonu;Integrated Security=True");
        DataSet daset = new DataSet();
        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void sepetlistele()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                daset.Tables.Clear();
                SqlDataAdapter adtr = new SqlDataAdapter("select * from sepet", baglanti);
                adtr.Fill(daset, "sepet");
                dataGridView1.DataSource = daset.Tables["sepet"];
            }
            catch (Exception ex) { MessageBox.Show("Listeleme Hatası: " + ex.Message); }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            int kSayisi;
            if (!int.TryParse(txtKitapSayisi.Text, out kSayisi))
            {
                MessageBox.Show("Lütfen kitap sayısı kısmına geçerli bir rakam giriniz!", "Hatalı Giriş");
                txtKitapSayisi.Focus();
                return;
            }

            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                SqlCommand komut = new SqlCommand("insert into Sepet(barkodno,kitapadi,yazari,yayinevi,sayfasayisi,kitapsayisi,teslimtarihi,iadetarihi) values(@barkodno,@kitapadi,@yazari,@yayinevi,@sayfasayisi,@kitapsayisi,@teslimtarihi,@iadetarihi)", baglanti);

                komut.Parameters.AddWithValue("@barkodno", txtBarkodNo.Text);
                komut.Parameters.AddWithValue("@kitapadi", txtKitapAdi.Text);
                komut.Parameters.AddWithValue("@yazari", txtYazan.Text);
                komut.Parameters.AddWithValue("@yayinevi", txtYayinevi.Text);
                komut.Parameters.AddWithValue("@sayfasayisi", txtSayfaSayisi.Text);
                komut.Parameters.AddWithValue("@kitapsayisi", kSayisi);
                komut.Parameters.AddWithValue("@teslimtarihi", dtTeslim.Text);
                komut.Parameters.AddWithValue("@iadetarihi", dtIade.Text);

                komut.ExecuteNonQuery();
                MessageBox.Show("Kitap(lar) sepete eklendi.", "Ekleme İşlemi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }

            sepetlistele();
            kitapsayisi();

            foreach (Control item in grpKitapBilgi.Controls)
            {
                if (item is TextBox && item != txtKitapSayisi)
                {
                    item.Text = "";
                }
            }
            txtKitapSayisi.Text = "1";
        }

        private void btnTeslimEt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lblKitapSayisi.Text) || lblKitapSayisi.Text == "0")
            {
                MessageBox.Show("Önce sepete kitap eklemelisiniz!", "Uyarı");
                return;
            }

            if (int.Parse(lblKitapSayisi.Text) > 3)
            {
                MessageBox.Show("Emanet kitap sayısı 3'ten fazla olamaz!", "Uyarı");
                return;
            }

            if (string.IsNullOrEmpty(txtTCAra.Text))
            {
                MessageBox.Show("Üye seçimi yapmalısınız!", "Uyarı");
                return;
            }

            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["barkodno"].Value == null) continue;

                    SqlCommand komut = new SqlCommand("insert into emanetkitaplar(tc, adsoyad, yas, telefon, barkodno, kitapadi, yazari, yayinevi, sayfasayisi, kitapsayisi, teslimtarihi, iadetarihi) values(@tc, @adsoyad, @yas, @telefon, @barkodno, @kitapadi, @yazari, @yayinevi, @sayfasayisi, @kitapsayisi, @teslimtarihi, @iadetarihi)", baglanti);

                    komut.Parameters.AddWithValue("@tc", txtTCAra.Text);
                    komut.Parameters.AddWithValue("@adsoyad", txtAdSoyad.Text);
                    komut.Parameters.AddWithValue("@yas", txtYas.Text);
                    komut.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                    komut.Parameters.AddWithValue("@barkodno", row.Cells["barkodno"].Value.ToString());
                    komut.Parameters.AddWithValue("@kitapadi", row.Cells["kitapadi"].Value.ToString());
                    komut.Parameters.AddWithValue("@yazari", row.Cells["yazari"].Value.ToString());
                    komut.Parameters.AddWithValue("@yayinevi", row.Cells["yayinevi"].Value.ToString());
                    komut.Parameters.AddWithValue("@sayfasayisi", row.Cells["sayfasayisi"].Value.ToString());
                    komut.Parameters.AddWithValue("@kitapsayisi", row.Cells["kitapsayisi"].Value.ToString());
                    komut.Parameters.AddWithValue("@teslimtarihi", row.Cells["teslimtarihi"].Value.ToString());
                    komut.Parameters.AddWithValue("@iadetarihi", row.Cells["iadetarihi"].Value.ToString());

                    komut.ExecuteNonQuery();
                }

                SqlCommand sil = new SqlCommand("delete from sepet", baglanti);
                sil.ExecuteNonQuery();

                MessageBox.Show("Kitaplar başarıyla teslim edildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }

            sepetlistele();
            kitapsayisi();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                SqlCommand komut = new SqlCommand("delete from sepet where barkodno=@barkodno", baglanti);
                komut.Parameters.AddWithValue("@barkodno", dataGridView1.CurrentRow.Cells["barkodno"].Value.ToString());
                komut.ExecuteNonQuery();
                MessageBox.Show("Silme işlemi yapıldı.", "Silme İşlemi");
                sepetlistele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }
        private void kitapsayisi()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                SqlCommand komut = new SqlCommand("select sum(kitapsayisi) from sepet", baglanti);
                object sonuc = komut.ExecuteScalar();
                lblKitapSayisi.Text = (sonuc != DBNull.Value) ? sonuc.ToString() : "0";
            }
            catch { }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }
        private void EmanetKitapVerfrm_Load(object sender, EventArgs e)
        {
            sepetlistele();
        }

        private void txtTCAra_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTCAra.Text))
            {
                foreach (Control item in grpUyeBilgi.Controls) if (item is TextBox) item.Text = "";
                lblKayitliKitapSayisi.Text = "";
                return;
            }

            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                SqlCommand komut = new SqlCommand("select * from uye where tc like @tc", baglanti);
                komut.Parameters.AddWithValue("@tc", txtTCAra.Text);
                SqlDataReader read = komut.ExecuteReader();

                if (read.Read())
                {
                    txtAdSoyad.Text = read["adsoyad"].ToString();
                    txtYas.Text = read["yas"].ToString();
                    txtTelefon.Text = read["telefon"].ToString();
                    read.Close();

                    SqlCommand komut2 = new SqlCommand("select sum(kitapsayisi) from emanetkitaplar where tc=@tc", baglanti);
                    komut2.Parameters.AddWithValue("@tc", txtTCAra.Text);
                    object sonuc = komut2.ExecuteScalar();
                    lblKayitliKitapSayisi.Text = (sonuc != DBNull.Value) ? sonuc.ToString() : "0";
                }
                else { read.Close(); }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        private void txtBarkodNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                SqlCommand komut = new SqlCommand("select * from kitap where barkodno like @barkodno", baglanti);
                komut.Parameters.AddWithValue("@barkodno", txtBarkodNo.Text);

                SqlDataReader read = komut.ExecuteReader();
                if (read.Read())
                {
                    txtKitapAdi.Text = read["kitapadi"].ToString();
                    txtYazan.Text = read["yazari"].ToString();
                    txtYayinevi.Text = read["yayinevi"].ToString();
                    txtSayfaSayisi.Text = read["sayfasayisi"].ToString();
                }
                read.Close();
            }
            catch { }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }
    }
}

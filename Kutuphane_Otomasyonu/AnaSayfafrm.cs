using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kutuphane_Otomasyonu
{
    public partial class AnaSayfafrm : Form
    {
        public AnaSayfafrm()
        {
            InitializeComponent();
        }

        private void btnUyeEkleme_Click(object sender, EventArgs e)
        {
            UyeEklefrm uyeekle = new UyeEklefrm();
            uyeekle.ShowDialog();
        }

        private void btnLıstele_Click(object sender, EventArgs e)
        {
            UyeListelefrm uyeliste = new UyeListelefrm();
            uyeliste.ShowDialog();
        }

        private void btnKapa_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnKitapEkleme_Click(object sender, EventArgs e)
        {
            KitapEklefrm kitapekle = new KitapEklefrm();
            kitapekle.ShowDialog();
        }

        private void btnKitapListeleme_Click(object sender, EventArgs e)
        {
            KitapListelefrm kitaplistele = new KitapListelefrm();
            kitaplistele.ShowDialog();
        }

        private void btnEmanetKitap_Click(object sender, EventArgs e)
        {
            EmanetKitapVerfrm emanetkitapver = new EmanetKitapVerfrm();
            emanetkitapver.ShowDialog();
        }

        private void btnEmanetKitapListele_Click(object sender, EventArgs e)
        {
            EmanetKitapListelefrm emanetkitaplistele = new EmanetKitapListelefrm();
            emanetkitaplistele.ShowDialog();
        }

        private void btnEmanetKitapIade_Click(object sender, EventArgs e)
        {
            EmanetKitapIadefrm emanetkitapiade = new EmanetKitapIadefrm();
            emanetkitapiade.ShowDialog();
        }

        private void btnSıralama_Click(object sender, EventArgs e)
        {
            Sıralamafrm sirala = new Sıralamafrm();
            sirala.ShowDialog();
        }

        private void btnGrafikler_Click(object sender, EventArgs e)
        {
            Grafikfrm grafik = new Grafikfrm ();
            grafik .ShowDialog();
        }
    }
}

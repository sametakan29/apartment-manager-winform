
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.IO;
using donem2_proje_1.Oturanlar;

namespace donem2_proje_1.Forms
{
    public partial class OturanForm : Form
    {
        public OturanForm()
        {
            InitializeComponent();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string kayit = txtAd.Text + "-" + txtSoyad.Text + "-" + txtDaire.Text + "-" + cmbTip.Text;
            System.IO.File.AppendAllText("Oturan.txt", kayit + Environment.NewLine);
            System.IO.File.AppendAllText("Odeme.txt", kayit + Environment.NewLine);
            Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                var lines = System.IO.File.ReadAllLines("Oturan.txt").ToList();
                lines.RemoveAt(listBox1.SelectedIndex);
                System.IO.File.WriteAllLines("Oturan.txt", lines);
                Listele();
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                string kayit = txtAd.Text + "-" + txtSoyad.Text + "-" + txtDaire.Text + "-" + cmbTip.Text;
                var lines = System.IO.File.ReadAllLines("Oturan.txt").ToList();
                lines[listBox1.SelectedIndex] = kayit;
                System.IO.File.WriteAllLines("Oturan.txt", lines);
                Listele();
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnRaporla_Click(object sender, EventArgs e)
        {
            int toplam = System.IO.File.ReadAllLines("Oturan.txt").Length;
            MessageBox.Show("Toplam oturan sayısı: " + toplam);
        }

        void Listele()
        {
            listBox1.Items.Clear();
            if (System.IO.File.Exists("Oturan.txt"))
                listBox1.Items.AddRange(System.IO.File.ReadAllLines("Oturan.txt"));
        }

        private void OturanForm_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void txtAd_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSoyad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDaire_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbTip_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

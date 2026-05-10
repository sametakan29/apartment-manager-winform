
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace donem2_proje_1.Forms
{
    public partial class MekanForm : Form
    {
        public MekanForm()
        {
            InitializeComponent();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string mekanAdi = txtMekanAdi.Text;
            string mekanTip = txtMekanTip.Text;
            if (!string.IsNullOrWhiteSpace(mekanAdi) && !string.IsNullOrWhiteSpace(mekanTip))
            {
                string kayit = mekanAdi + ";" + mekanTip;
                System.IO.File.AppendAllText("Mekan.txt", kayit + Environment.NewLine);
                Listele();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                var lines = System.IO.File.ReadAllLines("Mekan.txt").ToList();
                lines.RemoveAt(listBox1.SelectedIndex);
                System.IO.File.WriteAllLines("Mekan.txt", lines);
                Listele();
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                string mekanAdi = txtMekanAdi.Text;
                string mekanTip = txtMekanTip.Text;
                var lines = System.IO.File.ReadAllLines("Mekan.txt").ToList();
                lines[listBox1.SelectedIndex] = mekanAdi + ";" + mekanTip;
                System.IO.File.WriteAllLines("Mekan.txt", lines);
                Listele();
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        void Listele()
        {
            listBox1.Items.Clear();
            if (System.IO.File.Exists("Mekan.txt"))
                listBox1.Items.AddRange(System.IO.File.ReadAllLines("Mekan.txt"));
        }

        private void MekanForm_Load(object sender, EventArgs e)
        {
            Listele();
        }
    }
}

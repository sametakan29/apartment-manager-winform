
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
    public partial class OdemeForm : Form
    {
        public OdemeForm()
        {
            InitializeComponent();
        }

        private void OdemeForm_Load(object sender, EventArgs e)
        {

            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string kayit = txtDaire.Text + " - Borç: " + txtBorc.Text + " TL";
            System.IO.File.AppendAllText("Odeme.txt", kayit + Environment.NewLine);
            Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                var lines = System.IO.File.ReadAllLines("Odeme.txt").ToList();
                lines.RemoveAt(listBox1.SelectedIndex);
                System.IO.File.WriteAllLines("Odeme.txt", lines);
                Listele();
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                string kayit = txtDaire.Text + " - Borç: " + txtBorc.Text + " TL";
                var lines = System.IO.File.ReadAllLines("Odeme.txt").ToList();
                lines[listBox1.SelectedIndex] = kayit;
                System.IO.File.WriteAllLines("Odeme.txt", lines);
                Listele();
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnRaporla_Click(object sender, EventArgs e)
        {
            int toplamBorc = 0;
            foreach (var line in System.IO.File.ReadAllLines("Odeme.txt"))
            {
                var parts = line.Split(':');
                if (parts.Length > 1 && int.TryParse(parts[1].Replace("TL", "").Trim(), out int borc))
                    toplamBorc += borc;
            }
            MessageBox.Show("Toplam borç: " + toplamBorc + " TL");
        }

        void Listele()
        {
            listBox1.Items.Clear();
            if (System.IO.File.Exists("Odeme.txt"))
                listBox1.Items.AddRange(System.IO.File.ReadAllLines("Odeme.txt"));
        }
    }
}

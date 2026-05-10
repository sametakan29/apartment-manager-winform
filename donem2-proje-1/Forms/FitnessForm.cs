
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
    public partial class FitnessForm : Form
    {
        public FitnessForm()
        {
            InitializeComponent();
        }

        private void FitnessForm_Load(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if (System.IO.File.Exists("Oturan.txt"))
            {
                foreach (var line in System.IO.File.ReadAllLines("Oturan.txt"))
                {
                    var parts = line.Split('-');
                    if (parts.Length >= 4)
                    {
                        string adSoyad = parts[0] + " " + parts[1];
                        string daire = parts[2];
                        string tip = parts[3].Trim();
                        listBox1.Items.Add($"{adSoyad} - {daire} ({tip})");
                    }
                }
            }
        }

        private void btnKullan_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir daire seçin.");
                return;
            }

            string selected = listBox1.SelectedItem.ToString();
            string[] split = selected.Split('-');
            if (split.Length < 2)
            {
                MessageBox.Show("Seçim biçimi hatalı.");
                return;
            }

            string adSoyad = split[0].Trim();
            string daire = split[1].Split('(')[0].Trim();
            string tip = split[1].Split('(')[1].Replace(")", "").Trim();
            string not = "kullandırılamadı";

            if (tip == "Misafir")
            {
                not = "kullandırıldı";
            }
            else if (tip == "AileReisi")
            {
                bool borcYok = true;
                if (System.IO.File.Exists("Odeme.txt"))
                {
                    foreach (var line in System.IO.File.ReadAllLines("Odeme.txt"))
                    {
                        if (line.StartsWith(daire) && line.Contains("Borç:"))
                        {
                            var parts = line.Split(':');
                            if (parts.Length > 1 &&
                                int.TryParse(parts[1].Replace("TL", "").Trim(), out int borc) && borc > 0)
                            {
                                borcYok = false;
                                break;
                            }
                        }
                    }
                }

                if (borcYok)
                    not = "kullandırıldı";
            }

            System.IO.File.AppendAllText("Fitness.txt", $"{adSoyad};{daire};{tip};{not}{Environment.NewLine}");
            MessageBox.Show($"{adSoyad} - {daire} ({tip}) için: {not}");
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}


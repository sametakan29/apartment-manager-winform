namespace donem2_proje_1.Forms
{
    partial class OturanForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtDaire = new TextBox();
            cmbTip = new ComboBox();
            btnEkle = new Button();
            btnSil = new Button();
            btnDuzenle = new Button();
            btnListele = new Button();
            btnRaporla = new Button();
            listBox1 = new ListBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Location = new Point(37, 63);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(150, 27);
            txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(207, 63);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(150, 27);
            txtSoyad.TabIndex = 1;
            // 
            // txtDaire
            // 
            txtDaire.Location = new Point(377, 63);
            txtDaire.Name = "txtDaire";
            txtDaire.Size = new Size(100, 27);
            txtDaire.TabIndex = 2;
            // 
            // cmbTip
            // 
            cmbTip.Items.AddRange(new object[] { "AileReisi", "Misafir" });
            cmbTip.Location = new Point(497, 63);
            cmbTip.Name = "cmbTip";
            cmbTip.Size = new Size(100, 28);
            cmbTip.TabIndex = 3;
            cmbTip.SelectedIndexChanged += cmbTip_SelectedIndexChanged;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(49, 156);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(100, 30);
            btnEkle.TabIndex = 4;
            btnEkle.Text = "Ekle";
            btnEkle.Click += btnEkle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(159, 156);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 30);
            btnSil.TabIndex = 5;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Location = new Point(269, 156);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(100, 30);
            btnDuzenle.TabIndex = 6;
            btnDuzenle.Text = "Düzelt";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(379, 156);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(100, 30);
            btnListele.TabIndex = 7;
            btnListele.Text = "Listele";
            btnListele.Click += btnListele_Click;
            // 
            // btnRaporla
            // 
            btnRaporla.Location = new Point(489, 156);
            btnRaporla.Name = "btnRaporla";
            btnRaporla.Size = new Size(100, 30);
            btnRaporla.TabIndex = 8;
            btnRaporla.Text = "Raporla";
            btnRaporla.Click += btnRaporla_Click;
            // 
            // listBox1
            // 
            listBox1.Location = new Point(59, 236);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(560, 144);
            listBox1.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(78, 40);
            label1.Name = "label1";
            label1.Size = new Size(31, 20);
            label1.TabIndex = 10;
            label1.Text = "Ad:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(254, 40);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 11;
            label2.Text = "Soyad:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(399, 40);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 12;
            label3.Text = "Daire:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(502, 40);
            label4.Name = "label4";
            label4.Size = new Size(87, 20);
            label4.TabIndex = 13;
            label4.Text = "Reis/Misafir";
            // 
            // OturanForm
            // 
            ClientSize = new Size(668, 392);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAd);
            Controls.Add(txtSoyad);
            Controls.Add(txtDaire);
            Controls.Add(cmbTip);
            Controls.Add(btnEkle);
            Controls.Add(btnSil);
            Controls.Add(btnDuzenle);
            Controls.Add(btnListele);
            Controls.Add(btnRaporla);
            Controls.Add(listBox1);
            Name = "OturanForm";
            Text = "Oturan İşlemleri";
            Load += OturanForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtDaire;
        private System.Windows.Forms.ComboBox cmbTip;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnDuzenle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnRaporla;
        private System.Windows.Forms.ListBox listBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
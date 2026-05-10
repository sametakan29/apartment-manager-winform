namespace donem2_proje_1.Forms
{
    partial class OdemeForm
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
            txtDaire = new TextBox();
            txtBorc = new TextBox();
            btnEkle = new Button();
            btnSil = new Button();
            btnDuzenle = new Button();
            btnListele = new Button();
            btnRaporla = new Button();
            listBox1 = new ListBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtDaire
            // 
            txtDaire.Location = new Point(190, 130);
            txtDaire.Name = "txtDaire";
            txtDaire.Size = new Size(150, 27);
            txtDaire.TabIndex = 0;
            // 
            // txtBorc
            // 
            txtBorc.Location = new Point(360, 130);
            txtBorc.Name = "txtBorc";
            txtBorc.Size = new Size(150, 27);
            txtBorc.TabIndex = 1;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(102, 211);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(100, 30);
            btnEkle.TabIndex = 2;
            btnEkle.Text = "Ekle";
            btnEkle.Click += btnEkle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(212, 211);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 30);
            btnSil.TabIndex = 3;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Location = new Point(322, 211);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(100, 30);
            btnDuzenle.TabIndex = 4;
            btnDuzenle.Text = "Düzelt";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(432, 211);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(100, 30);
            btnListele.TabIndex = 5;
            btnListele.Text = "Listele";
            btnListele.Click += btnListele_Click;
            // 
            // btnRaporla
            // 
            btnRaporla.Location = new Point(542, 211);
            btnRaporla.Name = "btnRaporla";
            btnRaporla.Size = new Size(100, 30);
            btnRaporla.TabIndex = 6;
            btnRaporla.Text = "Raporla";
            btnRaporla.Click += btnRaporla_Click;
            // 
            // listBox1
            // 
            listBox1.Location = new Point(30, 277);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(678, 144);
            listBox1.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(240, 107);
            label1.Name = "label1";
            label1.Size = new Size(48, 20);
            label1.TabIndex = 8;
            label1.Text = "Daire:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(410, 107);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 9;
            label2.Text = "Miktar:";
            // 
            // OdemeForm
            // 
            ClientSize = new Size(731, 433);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtDaire);
            Controls.Add(txtBorc);
            Controls.Add(btnEkle);
            Controls.Add(btnSil);
            Controls.Add(btnDuzenle);
            Controls.Add(btnListele);
            Controls.Add(btnRaporla);
            Controls.Add(listBox1);
            Name = "OdemeForm";
            Text = "Ödeme İşlemleri";
            Load += OdemeForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtDaire;
        private System.Windows.Forms.TextBox txtBorc;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnDuzenle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnRaporla;
        private System.Windows.Forms.ListBox listBox1;
        private Label label1;
        private Label label2;
    }
}
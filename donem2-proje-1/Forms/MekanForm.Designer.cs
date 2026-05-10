namespace donem2_proje_1.Forms
{
    partial class MekanForm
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
            txtMekanAdi = new TextBox();
            txtMekanTip = new TextBox();
            btnEkle = new Button();
            btnSil = new Button();
            btnDuzenle = new Button();
            btnListele = new Button();
            listBox1 = new ListBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtMekanAdi
            // 
            txtMekanAdi.Location = new Point(200, 146);
            txtMekanAdi.Name = "txtMekanAdi";
            txtMekanAdi.Size = new Size(150, 27);
            txtMekanAdi.TabIndex = 0;
            // 
            // txtMekanTip
            // 
            txtMekanTip.Location = new Point(370, 146);
            txtMekanTip.Name = "txtMekanTip";
            txtMekanTip.Size = new Size(150, 27);
            txtMekanTip.TabIndex = 1;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(140, 210);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(100, 30);
            btnEkle.TabIndex = 2;
            btnEkle.Text = "Ekle";
            btnEkle.Click += btnEkle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(250, 210);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 30);
            btnSil.TabIndex = 3;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Location = new Point(360, 210);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(100, 30);
            btnDuzenle.TabIndex = 4;
            btnDuzenle.Text = "Düzelt";
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(470, 210);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(100, 30);
            btnListele.TabIndex = 5;
            btnListele.Text = "Listele";
            btnListele.Click += btnListele_Click;
            // 
            // listBox1
            // 
            listBox1.Location = new Point(60, 280);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(630, 144);
            listBox1.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(250, 123);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 7;
            label1.Text = "Adı:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(420, 123);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 8;
            label2.Text = "Türü:";
            // 
            // MekanForm
            // 
            ClientSize = new Size(757, 436);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtMekanAdi);
            Controls.Add(txtMekanTip);
            Controls.Add(btnEkle);
            Controls.Add(btnSil);
            Controls.Add(btnDuzenle);
            Controls.Add(btnListele);
            Controls.Add(listBox1);
            Name = "MekanForm";
            Text = "Mekan İşlemleri";
            Load += MekanForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtMekanAdi;
        private System.Windows.Forms.TextBox txtMekanTip;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnDuzenle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.ListBox listBox1;
        private Label label1;
        private Label label2;
    }
}
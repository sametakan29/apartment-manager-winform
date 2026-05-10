namespace donem2_proje_1.Forms
{
    partial class FitnessForm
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
            listBox1 = new ListBox();
            btnKullan = new Button();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.Location = new Point(30, 106);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(316, 104);
            listBox1.TabIndex = 0;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // btnKullan
            // 
            btnKullan.Location = new Point(352, 124);
            btnKullan.Name = "btnKullan";
            btnKullan.Size = new Size(120, 67);
            btnKullan.TabIndex = 1;
            btnKullan.Text = "Kullanımı Kaydet";
            btnKullan.Click += btnKullan_Click;
            // 
            // FitnessForm
            // 
            ClientSize = new Size(563, 322);
            Controls.Add(listBox1);
            Controls.Add(btnKullan);
            Name = "FitnessForm";
            Text = "Fitness Kullanımı";
            Load += FitnessForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button btnKullan;
    }
}
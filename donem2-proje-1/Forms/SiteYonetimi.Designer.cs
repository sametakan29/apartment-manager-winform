namespace donem2_proje_1
{
    partial class SiteYonetimi
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(117, 69);
            button1.Name = "button1";
            button1.Size = new Size(248, 59);
            button1.TabIndex = 0;
            button1.Text = "mekan islemleri";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(506, 69);
            button2.Name = "button2";
            button2.Size = new Size(246, 59);
            button2.TabIndex = 1;
            button2.Text = "oturan islemleri";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(117, 199);
            button3.Name = "button3";
            button3.Size = new Size(248, 59);
            button3.TabIndex = 2;
            button3.Text = "odeme islemleri";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(506, 199);
            button4.Name = "button4";
            button4.Size = new Size(246, 59);
            button4.TabIndex = 3;
            button4.Text = "havuz kullanımı";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(117, 351);
            button5.Name = "button5";
            button5.Size = new Size(248, 59);
            button5.TabIndex = 4;
            button5.Text = "fitness kullanımı";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(506, 331);
            button6.Name = "button6";
            button6.Size = new Size(296, 99);
            button6.TabIndex = 5;
            button6.Text = "kapat";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // SiteYonetimi
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(883, 501);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            Margin = new Padding(5);
            Name = "SiteYonetimi";
            Text = "Site Yönetimi";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
    }
}

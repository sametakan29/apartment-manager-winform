/****************************************************************************
**					SAKARYA ÜNÝVERSÝTESÝ
**				BÝLGÝSAYAR VE BÝLÝÞÝM BÝLÝMLERÝ FAKÜLTESÝ
**				    BÝLGÝSAYAR MÜHENDÝSLÝÐÝ BÖLÜMÜ
**				   NESNEYE DAYALI PROGRAMLAMA DERSÝ
**					2024-2025 BAHAR DÖNEMÝ
**	
**				ÖDEV NUMARASI:dönem-2_proje-1
**				ÖÐRENCÝ ADI:Abdülsamet AKAN
**				ÖÐRENCÝ NUMARASI:b241210060
**              DERSÝN ALINDIÐI GRUP:1.öðretim b grubu
****************************************************************************/
using donem2_proje_1.Forms;

namespace donem2_proje_1
{
    public partial class SiteYonetimi : Form
    {
        public SiteYonetimi()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MekanForm formMekan = new MekanForm();
            formMekan.ShowDialog();  // MekanForm'yi modal olarak aç
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OturanForm formOturan = new OturanForm();
            formOturan.ShowDialog();  // OturanForm'yi modal olarak aç
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OdemeForm formOdeme = new OdemeForm();
            formOdeme.ShowDialog();  // OdemeForm'yi modal olarak aç
        }

        private void button4_Click(object sender, EventArgs e)
        {
            HavuzForm formHavuz = new HavuzForm();
            formHavuz.ShowDialog();  // HavuzForm'yi modal olarak aç
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FitnessForm formFitness = new FitnessForm();
            formFitness.ShowDialog();  // FitnessForm'yi modal olarak aç
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

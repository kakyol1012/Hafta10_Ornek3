namespace Hafta10_Ornek3
{
    public partial class Form1 : Form
    {
        String metin;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Interval = Convert.ToInt32(textBox1.Text);
            timer1.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = metin + " Zaman:" + textBox1.Text;
            metin= textBox2.Text;
            if (checkBox1.Checked)
            {
                metin += System.DateTime.Now.ToString();
            }
            listBox1.Items.Add(metin);
            label2.Text = "Toplam mesaj sayýsý:"+listBox1.Items.Count.ToString();
        }
    }
}

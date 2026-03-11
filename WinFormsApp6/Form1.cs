namespace WinFormsApp6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int vize = Convert.ToInt16(textBox1.Text);
            int arasinav = Convert.ToInt16(textBox2.Text);
            int final = Convert.ToInt16(textBox3.Text);
            int a = vize + arasinav + final ;
            int b = a / 3;
            label5.Visible = true;
            label5.Text = b.ToString();


          

        }
    }
}

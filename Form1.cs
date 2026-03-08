namespace TP_MODUL3_103022400023
{
    public partial class Form1 : Form
    {
        int a = 0;
        int b = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            textBox1.Text += btn.Text; 
        }


        private void button10_Click(object sender, EventArgs e)
        {
            a = int.Parse(textBox1.Text);
            textBox1.Text = "";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            b = int.Parse(textBox1.Text);
            textBox1.Text = (a + b).ToString();
        }
    }
}

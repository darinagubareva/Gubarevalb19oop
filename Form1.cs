namespace Gubarevalb19oop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text;

            string result = text.Replace(" ", "");

            label2.Text = "Результат: " + result;
        }
    }
}

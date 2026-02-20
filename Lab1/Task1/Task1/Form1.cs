namespace Task1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Ушел_Click(object sender, EventArgs e)
        {

        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.Text = "Пришел";
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.Text = "Ушел";
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            button2.Text = "Пришел";
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.Text = "Ушел";
        }
    }
}

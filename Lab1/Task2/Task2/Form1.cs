namespace Task2
{
    public partial class Form1 : Form
    {
        Random rand = new Random();
        int speed = 0;
        int width = 128;
        int height = 128;

        public Form1()
        {
            InitializeComponent();
        }
        
        public void SendSpeed(object  sender, EventArgs e)
        {
            bool Success = Int32.TryParse(textBox1.Text, out speed);
            if (Success)
            {
                button1.Text = $"Скорость есть такая - {speed}";
            }
            else
            {
                button1.Text = "Только числа буквы не нада";
            }
            
        }
        private void TimerEvent(object sender, EventArgs e)
        {
            if (speed != 0)
            {
                int direction = rand.Next(1, 5);
                if ((direction == 1) && (pictureBox1.Top - speed > 0))
                {
                    pictureBox1.Top -= speed;
                }
                else if ((direction == 2) && (pictureBox1.Left + width + speed < this.ClientSize.Width))
                {
                    pictureBox1.Left += speed;
                }
                else if ((direction == 3) && (pictureBox1.Top + height + speed < this.ClientSize.Height))
                {
                    pictureBox1.Top += speed;
                }
                else if ((direction == 4) && (pictureBox1.Left - speed > 0))
                {
                    pictureBox1.Left -= speed;
                }                                                               
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            speed = 0;
        } 
    }
}

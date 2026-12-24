using static rollingball.Form1;

namespace rollingball
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        public Image originalImage;

        public bool isRotating = false;

        private void button1_Click(object sender, EventArgs e)
        {
            originalImage = pictureBox1.Image;
            if (!isRotating)
            {
                isRotating = true;
                timer1.Start();
                timer2.Start();
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Bitmap b = new Bitmap(pictureBox1.Image);
            //b.RotateFlip(RotateFlipType.Rotate90FlipXY);
            b.RotateFlip(RotateFlipType.Rotate90FlipNone);
            pictureBox1.Image = b;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (isRotating)
            {
                isRotating = false;
                timer1.Stop();
                timer2.Stop();
                pictureBox1.Image = originalImage;
            }
        }



        private void timer2_Tick(object sender, EventArgs e)
        {
            this.Invoke(new Action(() =>
            {
                int currentX = pictureBox1.Location.X;
                int currentY = pictureBox1.Location.Y;

                pictureBox1.Location = new Point(currentX, currentY+10);

            }));
        }
    }
}

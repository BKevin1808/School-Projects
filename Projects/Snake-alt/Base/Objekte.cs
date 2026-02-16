using System;
using System.Drawing;
using System.Windows.Forms;

namespace Snake_alt.Base
{
    public class Objekte
    {
        private int ballWidth = 75;
        private int ballHeight = 75;
        private int ballPosX;
        private int ballPosY;

        public void InitializePosition(int formWidth, int formHeight)
        {
            ballPosX = (formWidth - ballWidth) / 2;
            ballPosY = (formHeight - ballHeight) / 2;
        }
        public void Move(int deltaX, int deltaY, int formWidth, int formHeight)
        {
            ballPosX += deltaX;
            ballPosY += deltaY;

            CheckCollisionWithBorder(formWidth, formHeight);

            if (ballPosX < 0)
            {
                ballPosX = 0;
            }
            if (ballPosX + ballWidth > formWidth)
            {
                ballPosX = formWidth - ballWidth;
            }
            if (ballPosY < formHeight / 16)
            {
                ballPosY = formHeight / 16;
            }
            if (ballPosY + ballHeight > formHeight)
            {
                ballPosY = formHeight - ballHeight;
            }
        }
        public void PaintCircle(object sender, PaintEventArgs e)
        {
            Color color = Color.FromArgb(255, 199, 233, 192);
            Pen pen = new Pen(color);
            Brush brush = new SolidBrush(color);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.FillEllipse(brush, ballPosX, ballPosY, ballWidth, ballHeight);
            e.Graphics.DrawEllipse(pen, ballPosX, ballPosY, ballWidth, ballHeight);
        }







        public bool borderTouched = false;

        public bool CheckCollisionWithApple()
        {
            Rectangle BallRect = new Rectangle(ballPosX, ballPosY, ballWidth, ballHeight);
            Rectangle ApfelRect = new Rectangle(Apfel.Location.X, Apfel.Location.Y, Apfel.Width - 7, Apfel.Height - 7);

            if (BallRect.IntersectsWith(ApfelRect))
            {
                if (Apfel != null && Apfel.Parent != null)
                {
                    Apfel.Parent.Controls.Remove(Apfel);
                    Apfel = null;
                }
                return true;
            }
            return false;
        }
        public bool CheckCollisionWithSkull()
        {
            Rectangle BallRect = new Rectangle(ballPosX, ballPosY, ballWidth, ballHeight);
            Rectangle SkullRect = new Rectangle(Skull.Location.X, Skull.Location.Y, Skull.Width - 30, Skull.Height - 15);

            if (BallRect.IntersectsWith(SkullRect))
            {
                if (Skull != null && Skull.Parent != null)
                {
                    Skull.Parent.Controls.Remove(Skull);
                    Skull = null;
                }
                return true;
            }
            return false;
        }
        public bool CheckCollisionWithBorder(int formWidth, int formHeight)
        {
            if (ballPosX < 0)
            {
                borderTouched = true;
            }
            if (ballPosY < formHeight / 16)
            {
                borderTouched = true;
            }
            if (ballPosX + ballWidth > formWidth)
            {
                borderTouched = true;
            }
            if (ballPosY + ballHeight > formHeight)
            {
                borderTouched = true;
            }

            return borderTouched;
        }








        private Random Random = new Random();
        public PictureBox Apfel;

        public int X { get; private set; }
        public int Y { get; private set; }

        public void GeneratePosition(int formWidth, int formHeight)
        {
                X = Random.Next(0, formWidth - 60);
                Y = Random.Next(formHeight / 16, formHeight - 60);
        }
        public void SpawnApple(int formWidth, int formHeight)
        {
            if (Apfel == null)
            {
                GeneratePosition(formWidth, formHeight);

                Apfel = new PictureBox
                {
                    Size = new Size(60, 60),
                    BackColor = Color.Transparent,
                    Image = Image.FromFile(@"E:\Schul - Daten\BKT - Siegen\Mittelstufe\SOF - REU_ZIE_GER\Labor\Projekte\Snake-alt\Bilder\Apple-Icon.png"),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Location = new Point(X, Y)
                };
            }
        }
        public void AddAppleToContainer(Control containerApple, int formWidth, int formHeight)
        {
            if (Apfel == null)
            {
                SpawnApple(formWidth, formHeight);
            }

            if (Apfel != null)
            {
                containerApple.Controls.Add(Apfel);
                Apfel.BringToFront();
                containerApple.Invalidate();
            }
        }






        public PictureBox Skull;

        public void SpawnSkull(int formWidth, int formHeight)
        {
            if (Skull == null)
            {
                GeneratePosition(formWidth, formHeight);

                Skull = new PictureBox
                {
                    Size = new Size(100, 60),
                    BackColor = Color.Transparent,
                    Image = Image.FromFile(@"E:\Schul - Daten\BKT - Siegen\Mittelstufe\SOF - REU_ZIE_GER\Labor\Projekte\Snake-alt\Bilder\Skull-Emoji.png"),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Location = new Point(X, Y)
                };
            }
        }
        public void AddSkullToContainer(Control containerSkull, int formWidth, int formHeight)
        {
            if (Skull == null)
            {
                SpawnSkull(formWidth, formHeight);
            }

            if (Skull != null)
            {
                containerSkull.Controls.Add(Skull);
                Skull.BringToFront();
                containerSkull.Invalidate();
            }
        }
    }
}

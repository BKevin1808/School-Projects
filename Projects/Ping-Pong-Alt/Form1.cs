using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Ball_Kollision_Test
{
    public partial class Form1 : Form
    {

        // Ball Variablen
        private int ballWidth = 20;
        private int ballHeight = 20;
        private int ballPosX = 0;
        private int ballPosY = 0;
        public int moveStepX = 10;
        public int moveStepY = 10;

        // Strich Variablen
        bool moveUpLinks, moveDownLinks;
        bool moveUpRechts, moveDownRechts;
        int speed = 10;
        int score = 0;

        // Spieler Liste
        List<string> SpielerListe = new List<string>();


        public Form1()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(15, 15, 15);
            SpielTimer.Stop();

            if (SpielerListe.Count != 2)
            {
                Introduce_Players();
            }

            // Double Buffer
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            this.UpdateStyles();
        }

        private void Introduce_Players()
        {
            SpielerListe.Add(Interaction.InputBox("Hey! Hier ist Pong-Spiel!\nSpieler 1! Wie ist dein Name?", "Input Required", ""));
            SpielerListe.Add(Interaction.InputBox("Hey! Hier ist Pong-Spiel!\nSpieler 2! Wie ist dein Name?", "Input Required", ""));

            SpielTimer.Start();
        }

        private void PaintCircle(object sender, PaintEventArgs e)
        {
            // Smoother Rand des Kreises
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Wenn ein Kreis auf der Form schon gezeichnet wurde, wird der gelöscht!
            e.Graphics.Clear(this.BackColor);

            // Draw the paddles (if you have them drawn here)
            e.Graphics.FillRectangle(Brushes.White, Strich_Links.Bounds);
            e.Graphics.FillRectangle(Brushes.White, Strich_Rechts.Bounds);

            // Scan lines
            DrawScanLines(e.Graphics);

            // Kreis
            e.Graphics.FillEllipse(Brushes.LawnGreen, ballPosX, ballPosY, ballWidth, ballHeight);

            // Rand des Kreises
            e.Graphics.DrawEllipse(Pens.White, ballPosX, ballPosY, ballWidth, ballHeight);
        }

        private void DrawScanLines(Graphics g)
        {
            Color scanLineColor = Color.FromArgb(50, 1, 40, 1);
            using (Pen pen = new Pen(scanLineColor, 1))
            {
                for (int y = 0; y < this.ClientSize.Height; y += 4)
                {
                    g.DrawLine(pen, 0, y, this.ClientSize.Width, y);
                }
            }
        }

        // Tastatur Knöpfe werden gedrückt
        private void key_ist_down(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                moveUpRechts = true;
            }
            if (e.KeyCode == Keys.Down)
            {
                moveDownRechts = true;
            }

            if (e.KeyCode == Keys.W)
            {
                moveUpLinks = true;
            }
            if (e.KeyCode == Keys.S)
            {
                moveDownLinks = true;
            }
        }

        // Tastatur Knöpfe werden nicht gedrückt
        private void key_ist_up(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                moveUpRechts = false;
            }
            if (e.KeyCode == Keys.Down)
            {
                moveDownRechts = false;
            }

            if (e.KeyCode == Keys.W)
            {
                moveUpLinks = false;
            }
            if (e.KeyCode == Keys.S)
            {
                moveDownLinks = false;
            }
        }

        // Tick Funktion mit dem gesetzten Intervall von 1ms
        private void TickHappening(object sender, EventArgs e)
        {
            // Striche Prüfung der Position | Rechts
            if (moveUpRechts == true && Strich_Rechts.Top > 0)
            {
                Strich_Rechts.Top -= speed;
            }
            if (moveDownRechts == true && Strich_Rechts.Top < this.ClientSize.Height - Strich_Rechts.Height)
            {
                Strich_Rechts.Top += speed;
            }

            // Striche Prüfung der Position | Links
            if (moveUpLinks == true && Strich_Links.Top > 0)
            {
                Strich_Links.Top -= speed;
            }
            if (moveDownLinks == true && Strich_Links.Top < this.ClientSize.Height - Strich_Links.Height)
            {
                Strich_Links.Top += speed;
            }

            // Ball Koordinaten
            ballPosX += moveStepX;
            ballPosY += moveStepY;

            // Rechtecke für die Objekte, um nachzuprüfen ob sie kollidieren
            Rectangle ballRect = new Rectangle(ballPosX, ballPosY, ballWidth, ballHeight);
            Rectangle leftPaddleRect = new Rectangle(Strich_Links.Left, Strich_Links.Top, Strich_Links.Width, Strich_Links.Height);
            Rectangle rightPaddleRect = new Rectangle(Strich_Rechts.Left, Strich_Rechts.Top, Strich_Rechts.Width, Strich_Rechts.Height);

            // Kollision mit dem Linken Strich
            if (ballRect.IntersectsWith(leftPaddleRect))
            {
                moveStepX = -moveStepX;
                ballPosX = leftPaddleRect.Right;

                score = ++score;
            }

            // Kollision mit dem Rechten Strich
            if (ballRect.IntersectsWith(rightPaddleRect))
            {
                moveStepX = -moveStepX;
                ballPosX = rightPaddleRect.Left - ballWidth;

                score = ++score;
            }

            Label_Actual_Score.Text = Convert.ToString(score);

            if (ballPosX < 0 || ballPosX + ballWidth > this.ClientSize.Width)
            {
                if (ballPosX < 750)
                {
                    SpielTimer.Stop();
                    MessageBox.Show($"Spieler - {SpielerListe[1]} hat gewonnen!!!");
                }
                else if (ballPosX > 750)
                {
                    SpielTimer.Stop();
                    MessageBox.Show($"Spieler - {SpielerListe[0]} hat gewonnen!!!");
                }
            }

            if (ballPosY < 0 || ballPosY + ballHeight > this.ClientSize.Height)
            {
                moveStepY = -moveStepY;
            }

            label2.Text = Convert.ToString(ballPosY);
            label1.Text = Convert.ToString(ballPosX);

            this.Refresh();
        }
    }
}

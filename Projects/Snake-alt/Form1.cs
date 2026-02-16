using Snake_alt.Base;
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;


namespace Snake_alt
{
    public partial class Form1 : Form
    {
        private Objekte Objekte;        // Platzhalter um Klassen Funktionen zu benutzen
        private Interface Interface;    // Platzhalter um Klassen Funktionen zu benutzen
        private string LastKey = string.Empty;      //  Letzter gedrückter Key 
        private int score = 0;                      //  Score vom Spieler







        public Form1()
        {
            InitializeComponent();

            Objekte = new Objekte();        // Instanz der Klasse
            Interface = new Interface();    // Instanz der Klasse

            this.Controls.Add(Interface);   // Add von der Interface

            Objekte.AddAppleToContainer(this, this.ClientSize.Width, this.ClientSize.Height);   // Konvertierung von Picturebox auf Container
            Objekte.SpawnApple(this.ClientSize.Width, this.ClientSize.Height);                  // Apfel wird gespawnt
            Objekte.AddSkullToContainer(this, this.ClientSize.Width, this.ClientSize.Height);   // Konvertierung von Picturebox auf Container
            Objekte.SpawnSkull(this.ClientSize.Width, this.ClientSize.Height);                  // Totenkopf wird gespawnt

            // Double Buffer
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            this.UpdateStyles();

            // Spiel Timer wird gestartet
            SpielTimer.Start();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1200, 900);                        // Größe des Clients
            this.FormBorderStyle = FormBorderStyle.FixedSingle;     // Client Größe kann nicht verändert werden

            Objekte.InitializePosition(this.ClientSize.Width, this.ClientSize.Height);      // Ball wird in der Mitte gespawnt

            this.Invalidate();                                                              // Alles wird neu gezeichnet
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            this.BackColor = Color.FromArgb(65, 171, 93);
            Objekte.PaintCircle(sender, e);         // Ball wird gezeichnet
        }







        string EingabeSpieler = string.Empty;   // Eingabe des Spielers

        private void UpdateScore()
        {
            score++;
            foreach (Control control in Interface.Controls)
            {
                if (control is PictureBox container && container.Controls.Count > 0)
                {
                    if (container.Controls[0] is Label scoreLabel)
                    {
                        scoreLabel.Text = score.ToString();
                    }
                }
            }
        }
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                LastKey = "Up";
            }
            if (e.KeyCode == Keys.Down)
            {
                LastKey = "Down";
            }
            if (e.KeyCode == Keys.Right)
            {
                LastKey = "Right";
            }
            if (e.KeyCode == Keys.Left)
            {
                LastKey = "Left";
            }
        }
        private void TickAction(object sender, EventArgs e)
        {
            int formWidth = this.ClientSize.Width;      // Breite vom Client
            int formHeight = this.ClientSize.Height;    // Höhe vom Client

            if (LastKey == "Up") Objekte.Move(0, -7, formWidth, formHeight);        // Bewegung - Up
            else if (LastKey == "Down") Objekte.Move(0, 7, formWidth, formHeight);  // Bewegung - Down
            else if (LastKey == "Right") Objekte.Move(7, 0, formWidth, formHeight); // Bewegung - Right
            else if (LastKey == "Left") Objekte.Move(-7, 0, formWidth, formHeight); // Bewegung - Left

            if (Objekte.CheckCollisionWithApple() == true)
            {
                UpdateScore();
                Objekte.SpawnApple(formWidth, formHeight);
                Objekte.AddAppleToContainer(this, this.ClientSize.Width, this.ClientSize.Height);
            }

            if (Objekte.borderTouched == true || Objekte.CheckCollisionWithSkull() == true)
            {
                SpielTimer.Stop();

                EingabeSpieler = Interaction.InputBox($"Game Over!\n\nDeine Score ist {score}!\n\nWillst du nochmal spielen?", "Input Required", "");

                if (EingabeSpieler == "Ja" || EingabeSpieler == "ja")
                {
                    Objekte.InitializePosition(this.ClientSize.Width, this.ClientSize.Height);
                    this.Invalidate();

                    score = 0;
                    foreach (Control control in Interface.Controls)
                    {
                        if (control is PictureBox container && container.Controls.Count > 0)
                        {
                            if (container.Controls[0] is Label scoreLabel)
                            {
                                scoreLabel.Text = score.ToString();
                            }
                        }
                    }

                    if (Objekte.Apfel != null && Objekte.Apfel.Parent != null)
                    {
                        Objekte.Apfel.Parent.Controls.Remove(Objekte.Apfel);
                    }

                    Objekte.SpawnApple(this.ClientSize.Width, this.ClientSize.Height);
                    Objekte.AddAppleToContainer(this, this.ClientSize.Width, this.ClientSize.Height);
                    Objekte.SpawnSkull(this.ClientSize.Width, this.ClientSize.Height);
                    Objekte.AddSkullToContainer(this, this.ClientSize.Width, this.ClientSize.Height);

                    Objekte.borderTouched = false;
                    SpielTimer.Start();

                    EingabeSpieler = string.Empty;
                }
                else if (EingabeSpieler == "Nein" || EingabeSpieler == "nein")
                {
                    Application.Exit();
                }
                else
                {
                    Application.Exit();
                }
            }
            this.Invalidate();
        }
    }
}
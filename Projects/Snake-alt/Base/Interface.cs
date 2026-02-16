using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Snake_alt.Base
{
    public class Interface : Panel
    {
        private List<PictureBox> PictureBoxListe;

        public Interface()
        {
            this.Size = new Size(1200, 900 / 16);
            PictureBoxListe = new List<PictureBox>();

            CreateLayoutDeco();
            CreateLayout();
        }

        public void CreateLayout()
        {
            // Top Navigation Bar - PictureBox
            PictureBox TopNavBar = new PictureBox();
            TopNavBar.Size = new Size(1200, 900 / 16);
            TopNavBar.Location = new Point(0, 0);
            TopNavBar.BackColor = Color.FromArgb(35, 139, 69);
            TopNavBar.BorderStyle = BorderStyle.None;

            // Background - PictureBox
            PictureBox Background = new PictureBox();
            Background.Size = new Size(1200, 900);
            Background.Location = new Point(0, 900 / 16);
            Background.BackColor = Color.FromArgb(161, 217, 155);
            Background.BorderStyle = BorderStyle.None;

            // Alle PictureBoxes werden zum Programm ergänzt
            //this.Controls.Add(Background);
            //Background.SendToBack();
            //PictureBoxListe.Add(Background);
            this.Controls.Add(TopNavBar);
            TopNavBar.SendToBack();
            PictureBoxListe.Add(TopNavBar);
        }
        public void CreateLayoutDeco()
        {
            // Container PictureBox für Transparenz
            PictureBox labelContainer = new PictureBox();
            labelContainer.Size = new Size(200, 35);
            labelContainer.Location = new Point(ClientSize.Width / 2, 18);
            labelContainer.BackColor = Color.FromArgb(35, 139, 69); // Hintergrund des Containers anpassen

            Label Score = new Label();
            Score.Text = "0";
            Score.ForeColor = Color.White; // Schriftfarbe
            Score.BackColor = Color.Transparent; // Transparent innerhalb des Containers
            Score.Size = new Size(200, 25);
            Score.Font = new Font("Teletactile", 14, FontStyle.Bold);

            labelContainer.Controls.Add(Score); // Label in den Container legen
            this.Controls.Add(labelContainer); // Container zum Haupt-Control hinzufügen
        }
    }
}
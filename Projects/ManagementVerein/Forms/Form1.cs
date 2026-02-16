using ManagementVerein;
using ManagementVerein.Classes.Verwaltung;
using System;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Windows.Forms;

// Guide für die Sidebar
// https://youtu.be/Ns0pBlbBZmE?si=u98N7ELM6EDpxxk1
// Guide für die Drag & Drop Funktion
// https://www.youtube.com/watch?v=oBUNH47hMxs //

namespace ManagementVerein
{
    public partial class Form1 : Form
    {
        // Form-Objekte // - - - > // Form-Objekte für die Mdi-Container //
        FormHome formHome;
        FormSearch formSearch;
        FormSub1 formSub1;
        FormSub2 formSub2;

        // IOController-Objekt // - - - > // IOController-Objekt für die Datenbankverbindung //
        IOController ioc = new IOController();

        // Variablen // - - - > // Variablen für die Animationen //
        bool menuExpand = false;
        bool sidebarExpand = true;
        // bool sidebarExpand = true; // Sidebar-Animation // - - - > // Sidebar wird ein- und ausgeblendet //
        // bool menuExpand = false; // Untermenü-Animation // - - - > // Untermenü wird ein- und ausgeblendet //

        // Form1 Konstruktor // - - - > // Initialisierung der Form1 //
        public Form1()
        {
            InitializeComponent();

            this.MaximizeBox = false;

            menuTransition.Stop();
            mdiProp();

            BtnHome_Click(this, null);
        }









        // Drag & Drop Funktion // - - - > // Fenster verschieben //
        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hwnd, int wMsg, int wParam, int lParam);
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }



        // ???? // - - - > // MdiClient-Container Eigenschaften //
        private void mdiProp()
        {
            this.SetBevel(false);
            Controls.OfType<MdiClient>().FirstOrDefault().BackColor = Color.FromArgb(255, 255, 255);
        }










        // Untermenü-Animation // - - - > // Untermenü wird ein- und ausgeblendet //
        private void menuTransition_Tick(object sender, EventArgs e)
        {
            if (menuExpand == false)
            {
                menuContainer.Height += 10;
                if (menuContainer.Height >= 230)
                {
                    menuTransition.Stop();
                    menuExpand = true;
                }
            }
            else
            {
                menuContainer.Height -= 10;
                if (menuContainer.Height <= 70)
                {
                    menuTransition.Stop();
                    menuExpand = false;
                }
            }
        }
        private void BtnManage_Click(object sender, EventArgs e)
        {
            menuTransition.Start();
        }



        // Sidebar-Animation // - - - > // Sidebar wird ein- und ausgeblendet //
        private void sidebarTransition_Tick(object sender, EventArgs e)
        {
            if (sidebarExpand)
            {
                Sidebar.Width -= 20;
                if (Sidebar.Width <= 80)
                {
                    sidebarExpand = false;
                    sidebarTransition.Stop();

                    pnHome.Width = Sidebar.Width;
                    pnSearch.Width = Sidebar.Width;
                    menuContainer.Width = Sidebar.Width;
                }
            }
            else
            {
                Sidebar.Width += 20;
                if (Sidebar.Width >= 320)
                {
                    sidebarExpand = true;
                    sidebarTransition.Stop();

                    pnHome.Width = Sidebar.Width;
                    pnSearch.Width = Sidebar.Width;
                    menuContainer.Width = Sidebar.Width;
                }
            }
        }
        private void BtnHam_Click(object sender, EventArgs e)
        {
            sidebarTransition.Start();
        }












        // Form Öffnen // - - - > // Form wird in den Mdi-Containers angezeigt //
        private void BtnHome_Click(object sender, EventArgs e)
        {
            if (formHome == null)
            {
                formHome = new FormHome();
                formHome.FormClosed += FormHome_Formclosed;
                formHome.MdiParent = this;
                formHome.Dock = DockStyle.Fill;
                formHome.Show();
            }
            else
            {
                formHome.Activate();
            }
        }
        private void FormHome_Formclosed(object sender, FormClosedEventArgs e)
        {
            formHome = null;
        }
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (formSearch == null)
            {
                formSearch = new FormSearch();
                formSearch.FormClosed += FormSearch_Formclosed;
                formSearch.MdiParent = this;
                formSearch.Dock = DockStyle.Fill;
                formSearch.Show();
            }
            else
            {
                formSearch.Activate();
            }
        }
        private void FormSearch_Formclosed(object sender, FormClosedEventArgs e)
        {
            formSearch = null;
        }
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (formSub1 == null)
            {
                formSub1 = new FormSub1();
                formSub1.FormClosed += FormSub1_Formclosed;
                formSub1.MdiParent = this;
                formSub1.Dock = DockStyle.Fill;
                formSub1.Show();
            }
            else
            {
                formSub1.Activate();
            }
        }
        private void FormSub1_Formclosed(object sender, FormClosedEventArgs e)
        {
            formSub1 = null;
        }
        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (formSub2 == null)
            {
                formSub2 = new FormSub2();
                formSub2.FormClosed += FormSub2_Formclosed;
                formSub2.MdiParent = this;
                formSub2.Dock = DockStyle.Fill;
                formSub2.Show();
            }
            else
            {
                
                formSub2.Activate();
            }
        }
        private void FormSub2_Formclosed(object sender, FormClosedEventArgs e)
        {
            formSub2 = null;
        }


















        // Mdi-Client-Container Breite und Höhe in der Konsole anzeigen // - - - > // Nur im Debug-Modus Sichtbar //
        // Nur zum Testen //
        private void airButton1_Click(object sender, EventArgs e)
        {
            MdiClient mdiClient = null;

            foreach (Control control in this.Controls)
            {
                if (control is MdiClient)
                {
                    mdiClient = control as MdiClient;
                    break;
                }
            }

            if (mdiClient != null)
            {
                int mdiContainerWidth = mdiClient.ClientSize.Width;
                int mdiContainerHeight = mdiClient.ClientSize.Height;

                Console.WriteLine($"MDI Container Client Width: {mdiContainerWidth}");
                Console.WriteLine($"MDI Container Client Height: {mdiContainerHeight}");
            }
        }
    }
}




// Zusätzliche Information // - - - > //     MDI Container Client Width: 1515     /|\     MDI Container Client Height: 950     //
//                                           (Bei geöffneter Sidebar)             \|/                                          \\
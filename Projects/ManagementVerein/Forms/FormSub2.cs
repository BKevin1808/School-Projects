using ManagementVerein.Classes;
using ManagementVerein.Classes.Verwaltung;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using static ManagementVerein.Classes.Robotik;

namespace ManagementVerein
{
    public partial class FormSub2 : Form
    {
        RobotikVerwaltung rVerwaltung = new RobotikVerwaltung();
        SoftwareentwicklungVerwaltung sVerwaltung = new SoftwareentwicklungVerwaltung();

        DateTime localDate;
        string cultureName = "de-DE";
        CultureInfo culture = new CultureInfo("de-DE");

        int recentID;

        // Konstruktor // - - - > // Initialisierung der FormSub2 //
        public FormSub2()
        {
            InitializeComponent();
            DataGridCreate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            DataGridCreate.DataSource = null;
        }


        // Timer für die Uhr // - - - > // Zeit im Top-Dock Create //
        private void Updater_Tick(object sender, EventArgs e)
        {
            localDate = DateTime.Now;
            TopDockCreateTime.Text = localDate.ToString(culture);

            //Console.WriteLine("{0}:", culture.NativeName);
            //Console.WriteLine("   Local date and time: {0}, {1:G}", localDate.ToString(culture), localDate.Kind);
        }



        // Panel - Transition // - - - > // Panelbereich wird ein- und ausgeblendet //
        private void panelTransition_Tick(object sender, EventArgs e)
        {
            switch (CB_Mitglieder.SelectedItem)
            {
                case "Softwareentwicklung":
                    FlowLayoutPanelForm.Height += 20;
                    if (FlowLayoutPanelForm.Height >= 510)
                    {
                        panelTransition.Stop();
                    }
                    break;
                case "Robotik":
                    FlowLayoutPanelForm.Height -= 20;
                    if (FlowLayoutPanelForm.Height <= 290)
                    {
                        panelTransition.Stop();
                    }
                    break;
            }
        }




        // ComboBox - Mitglieder // - - - > // ComboBox für die Abteilungen //
        private void CB_Mitglieder_SelectedValueChanged(object sender, EventArgs e)
        {
            // Initial Height 507px
            // Robotik Height 293px

            panelTransition.Start();

            switch (CB_Mitglieder.SelectedItem)
            {
                case "Softwareentwicklung":
                    
                    sVerwaltung.OutputAll(DataGridCreate, softwareentwicklungBindingSource);

                    recentID = sVerwaltung.getLastID();
                    TB_MID.Text = Convert.ToString(recentID + 1);
                    TB_AID.Text = "2"; // AbteilungsID für Softwareentwicklung

                    break;

                case "Robotik":

                    rVerwaltung.OutputAll(DataGridCreate, robotikBindingSource);

                    recentID = rVerwaltung.getLastID();
                    TB_MID.Text = Convert.ToString(recentID + 1);
                    TB_AID.Text = "1"; // AbteilungsID für Softwareentwicklung

                    break;
            }

            DataGridCreate.DataBindings.Clear(); // Clear any existing data bindings
        }




        bool checkedForNulls = false;

        // Submit - Button // - - - > // Submit Funktion für die Eingabefelder //
        private void BtnSubmitCreateForm_Click(object sender, EventArgs e)
        {
            switch (CB_Mitglieder.SelectedItem)
            {
                case "Softwareentwicklung":

                    // Check if required fields are empty
                    if (string.IsNullOrWhiteSpace(CB_Status.Text) ||
                        string.IsNullOrWhiteSpace(TB_Vorname.Text) ||
                        string.IsNullOrWhiteSpace(TB_Nachname.Text) ||
                        string.IsNullOrWhiteSpace(TB_EMail.Text) ||
                        string.IsNullOrWhiteSpace(TB_Ort.Text) ||
                        string.IsNullOrWhiteSpace(TB_PLZ.Text) ||
                        (!int.TryParse(TB_PLZ.Text, out _)))
                    {
                        System.Windows.Forms.MessageBox.Show("Bitte füllen Sie alle erforderlichen Felder aus.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        checkedForNulls = true;
                    }

                    break;

                case "Robotik":

                    // Check if required fields are empty
                    if (string.IsNullOrWhiteSpace(CB_Status.Text) ||
                        string.IsNullOrWhiteSpace(TB_Vorname.Text) ||
                        string.IsNullOrWhiteSpace(TB_Nachname.Text) ||
                        string.IsNullOrWhiteSpace(TB_EMail.Text))
                    {
                        System.Windows.Forms.MessageBox.Show("Bitte füllen Sie alle erforderlichen Felder aus.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        checkedForNulls = true;
                    }

                    break;
                default:
                    break;
            }




            if (checkedForNulls == true)
            {
                var temp = Enum.TryParse(CB_Status.Text, true, out Status status) ? status : Status.Aktiv; // Default to Aktiv if parsing fails;

                switch (CB_Mitglieder.SelectedItem)
                {
                    case "Softwareentwicklung":

                        recentID++;
                        TB_MID.Text = Convert.ToString(recentID);

                        Softwareentwicklung sMitarbeiter = new Softwareentwicklung
                        {
                            MitarbeiterID = Convert.ToInt32(TB_MID.Text),
                            AbteilungsID = Convert.ToInt32(TB_AID.Text),
                            Vorname = TB_Vorname.Text,
                            Nachname = TB_Nachname.Text,
                            EMail = TB_EMail.Text,
                            Ort = TB_Ort.Text,
                            PLZ = Convert.ToInt32(TB_PLZ.Text),
                            ProgrammierSprache = TB_Programmiersprachen.Text,
                            RobotikStatus = (Softwareentwicklung.Status)temp
                        };

                        sVerwaltung.Create_Mitarbeiter(sMitarbeiter);
                        checkedForNulls = false;

                        break;
                    case "Robotik":

                        recentID++;
                        TB_MID.Text = Convert.ToString(recentID);

                        Robotik rMitarbeiter = new Robotik
                        {
                            MitarbeiterID = Convert.ToInt32(TB_MID.Text),
                            AbteilungsID = Convert.ToInt32(TB_AID.Text),
                            Vorname = TB_Vorname.Text,
                            Nachname = TB_Nachname.Text,
                            EMail = TB_EMail.Text,
                            RobotikStatus = (Robotik.Status)temp
                        };

                        rVerwaltung.Create_Mitarbeiter(rMitarbeiter);
                        checkedForNulls = false;

                        break;
                    default:
                        Console.WriteLine("Invalid");
                        break;
                }
            }
        }







        // Clear // - - - > // Clear Funktion für die Eingabefelder //
        private void ClearFormFields()
        {
            // Clear all TextBox controls  
            TB_MID.Text = "";
            TB_AID.Text = "";
            TB_Vorname.Text = "";
            TB_Nachname.Text = "";
            TB_Ort.Text = "";
            TB_PLZ.Text = "";
            TB_EMail.Text = "";
            TB_Programmiersprachen.Text = "";

            // Clear all ComboBox controls  
            CB_Status.Text = "";
            CB_Mitglieder.Text = "";
        }
        private void FormSub2_Activated(object sender, EventArgs e)
        {
            // Call the method to clear all fields  
            ClearFormFields();
        }


        // Clear // - - - > // Clear Funktion für die DataGrid //
        private void ClearDataGridView()
        {
            DataGridCreate.DataSource = null;
            DataGridCreate.Rows.Clear();
            DataGridCreate.Refresh();
        }
    }
}
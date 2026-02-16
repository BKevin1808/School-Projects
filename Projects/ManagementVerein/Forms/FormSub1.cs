using ManagementVerein.Classes.Verwaltung;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace ManagementVerein
{
    public partial class FormSub1 : Form
    {
        RobotikVerwaltung rVerwaltung = new RobotikVerwaltung();
        SoftwareentwicklungVerwaltung sVerwaltung = new SoftwareentwicklungVerwaltung();

        DateTime localDate;
        string cultureName = "de-DE";
        CultureInfo culture = new CultureInfo("de-DE");




        // FormSub1 Konstruktor // - - - > // Initialisierung der FormSub1 //
        public FormSub1()
        {
            InitializeComponent();
        }








        // Timer für die Uhr // - - - > // Zeit im Top-Dock Create //
        private void Updater_Tick(object sender, EventArgs e)
        {
            localDate = DateTime.Now;
            TopDockCreateTime.Text = localDate.ToString(culture);

            //Console.WriteLine("{0}:", culture.NativeName);
            //Console.WriteLine("   Local date and time: {0}, {1:G}", localDate.ToString(culture), localDate.Kind);
        }







        // Button-Submit-Click // - - - > // Wenn der Button "Submit" geklickt wird //
        private void BtnSubmitDeleteForm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TB_MID.Text))
            {
                System.Windows.Forms.MessageBox.Show("Bitte füllen Sie alle erforderlichen Felder aus!", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (TB_MID.Text == "0")
            {
                System.Windows.Forms.MessageBox.Show("Indexwert kann nicht 0 sein!", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                switch (CB_Mitglieder.SelectedItem)
                {
                    case "Softwareentwicklung":

                        sVerwaltung.DeleteMitarbeiter(Convert.ToInt32(TB_MID.Text));

                        break;

                    case "Robotik":

                        rVerwaltung.DeleteMitarbeiter(Convert.ToInt32(TB_MID.Text));

                        break;
                }
            }
        }







        // Wird bei Änderung der ComboBox aufgerufen // - - - > // Ausgewählter ComboBox-Item wurde geändert //
        private void CB_Mitglieder_SelectedValueChanged(object sender, EventArgs e)
        {

        }







        // TextChanged-Event für die TextBox // - - - > // Wenn der Text in der TextBox geändert wird //
        private void TB_MID_TextChanged(object sender, EventArgs e)
        {
            if (TB_MID.Text == "0" || string.IsNullOrWhiteSpace(TB_MID.Text))
            {
                return;
            }
            else
            {
                switch (CB_Mitglieder.SelectedItem)
                {
                    case "Softwareentwicklung":

                        sVerwaltung.ShowMitarbeiterByID(Convert.ToInt32(TB_MID.Text), DataGridDelete, softwareentwicklungBindingSource);

                        break;

                    case "Robotik":

                        rVerwaltung.ShowMitarbeiterByID(Convert.ToInt32(TB_MID.Text), DataGridDelete, robotikBindingSource);

                        break;
                }
            }
        }
    }
}

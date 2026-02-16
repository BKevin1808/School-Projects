using ManagementVerein.Classes.Verwaltung;
using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ManagementVerein
{
    public partial class FormSearch : Form
    {
        RobotikVerwaltung rVerwaltung = new RobotikVerwaltung();
        SoftwareentwicklungVerwaltung sVerwaltung = new SoftwareentwicklungVerwaltung();

        DateTime localDate;
        string cultureName = "de-DE";
        CultureInfo culture = new CultureInfo("de-DE");



        // FormSearch Konstruktor // - - - > // Initialisierung der FormSearch //
        public FormSearch()
        {
            InitializeComponent();
        }

        // Form-Laden // - - - > // FormSearch wird geladen //
        private void FormSearch_Load(object sender, EventArgs e)
        {
            DataGridSearch.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            DataGridSearch.DataSource = null;
        }









        // Timer für die Uhr // - - - > // Zeit im Top-Dock Create //
        private void Updater_Tick(object sender, EventArgs e)
        {
            localDate = DateTime.Now;
            TopDockCreateTime.Text = localDate.ToString(culture);

            //Console.WriteLine("{0}:", culture.NativeName);
            //Console.WriteLine("   Local date and time: {0}, {1:G}", localDate.ToString(culture), localDate.Kind);
        }








        // Wird bei Änderung der ComboBox aufgerufen // - - - > // Ausgewählter ComboBox-Item wurde geändert //
        private void CB_Mitglieder_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (CB_Mitglieder.SelectedItem)
            {
                case "Softwareentwicklung":

                    sVerwaltung.OutputAll(DataGridSearch, softwareentwicklungBindingSource);

                    break;

                case "Robotik":

                    rVerwaltung.OutputAll(DataGridSearch, robotikBindingSource);

                    break;
            }
        }











        // TextChanged-Event für die TextBox // - - - > // Wenn der Text in der TextBox geändert wird //
        private void TB_MID_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(TB_MID.Text, @"^\d*$"))
            {
                MessageBox.Show("Nur Zahlen eingeben!.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }
            if (TB_MID.Text == "0")
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(TB_MID.Text))
            {
                CB_Mitglieder_SelectedIndexChanged(sender, e);
            }
            else
            {
                switch (CB_Mitglieder.SelectedItem)
                {
                    case "Softwareentwicklung":
                        sVerwaltung.ShowMitarbeiterByID(Convert.ToInt32(TB_MID.Text), DataGridSearch, softwareentwicklungBindingSource);
                        break;

                    case "Robotik":
                        rVerwaltung.ShowMitarbeiterByID(Convert.ToInt32(TB_MID.Text), DataGridSearch, robotikBindingSource);
                        break;
                }
            }
        }
    }
}

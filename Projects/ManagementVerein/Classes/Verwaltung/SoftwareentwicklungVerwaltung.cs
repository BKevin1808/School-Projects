using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace ManagementVerein.Classes.Verwaltung
{
    internal class SoftwareentwicklungVerwaltung
    {
        internal List<Softwareentwicklung> ListSoftwareentwicklung = new List<Softwareentwicklung>();
        private DB_Connection dbc = new DB_Connection();


        // Letzter MitarbeiterID
        public int getLastID()
        {
            string qry = $"SELECT MAX(MitarbeiterID) FROM mitgliedersoftwareentwicklung;";
            DataTable result = dbc.getData(qry);

            if (result.Rows.Count > 0 && result.Rows[0][0] != DBNull.Value)
            {
                return Convert.ToInt32(result.Rows[0][0]);
            }

            return 0; // Return 0 if no rows or null value is found  
        }


        // Mitarbeiter wird erstellt
        public List<Softwareentwicklung> Create_Mitarbeiter(Softwareentwicklung Mitarbeiter)
        {
            if (Mitarbeiter != null)
            {
                string qry = $"INSERT INTO mitgliedersoftwareentwicklung (" +
                             $"MitarbeiterID, AbteilungsID, Vorname, Nachname, EMail, Ort, PLZ, Status, Programmiersprache)" +
                             $"VALUES ('{Mitarbeiter.MitarbeiterID + 1}', '{Mitarbeiter.AbteilungsID}', '{Mitarbeiter.Vorname}', '{Mitarbeiter.Nachname}', '{Mitarbeiter.EMail}', '{Mitarbeiter.Ort}', '{Mitarbeiter.PLZ}', '{Mitarbeiter.RobotikStatus}', '{Mitarbeiter.ProgrammierSprache}');";
                dbc.setData(qry);
                ListSoftwareentwicklung.Add(Mitarbeiter);
            }
            return ListSoftwareentwicklung;
        }


        // Alle Mitarbeiter werden angezeigt
        public void OutputAll(DataGridView dataGrid, BindingSource bindingsource)
        {
            string qry = "SELECT * FROM mitgliedersoftwareentwicklung;";
            DataTable result = dbc.getData(qry);

            if (result != null && result.Rows.Count > 0)
            {
                bindingsource.DataSource = result; // Bind the result to the BindingSource
                dataGrid.DataSource = bindingsource; // Set the BindingSource as the DataSource for the DataGridView
            }
            else
            {
                bindingsource.DataSource = null; // Clear the BindingSource if no data is found
                dataGrid.DataSource = bindingsource;
            }
        }


        // Einzelner Mitarbeiter wird angezeigt
        public void ShowMitarbeiterByID(int mitarbeiterID, DataGridView dataGrid, BindingSource bindingsource)
        {
            string qry1 = $"SELECT * FROM mitgliedersoftwareentwicklung WHERE MitarbeiterID = {mitarbeiterID};";
            DataTable result = dbc.getData(qry1);

            if (result != null && result.Rows.Count > 0)
            {
                bindingsource.DataSource = result; // Bind the result to the BindingSource
                dataGrid.DataSource = bindingsource; // Set the BindingSource as the DataSource for the DataGridView
            }
            else
            {
                bindingsource.DataSource = null; // Clear the BindingSource if no data is found
                dataGrid.DataSource = bindingsource;
            }
        }


        // Mitarbeiter wird gelöscht
        public void DeleteMitarbeiter(int mitarbeiterID)
        {
            string qry2 = $"DELETE FROM mitgliedersoftwareentwicklung WHERE MitarbeiterID = {mitarbeiterID};";
            dbc.setData(qry2);
        }
    }
}

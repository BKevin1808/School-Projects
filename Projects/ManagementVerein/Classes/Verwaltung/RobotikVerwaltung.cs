using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace ManagementVerein.Classes.Verwaltung
{
    internal class RobotikVerwaltung
    {
        internal List<Robotik> ListRobotik = new List<Robotik>();
        private DB_Connection dbc = new DB_Connection();


        // Letzter MitarbeiterID
        public int getLastID()
        {
            string qry = $"SELECT MAX(MitarbeiterID) FROM mitgliederrobotik;";
            DataTable result = dbc.getData(qry);

            if (result.Rows.Count > 0 && result.Rows[0][0] != DBNull.Value)
            {
                return Convert.ToInt32(result.Rows[0][0]);
            }

            return 0; // Return 0 if no rows or null value is found  
        }


        // Mitarbeiter wird erstellt
        public List<Robotik> Create_Mitarbeiter(Robotik Mitarbeiter)
        {
            if (Mitarbeiter != null)
            {
                string qry = $"INSERT INTO mitgliederrobotik (" +
                             $"MitarbeiterID, AbteilungsID, Vorname, Nachname, EMail, Status)" +
                             $"VALUES ('{Mitarbeiter.MitarbeiterID + 1}', '{Mitarbeiter.AbteilungsID}', '{Mitarbeiter.Vorname}', '{Mitarbeiter.Nachname}', '{Mitarbeiter.EMail}', '{Mitarbeiter.RobotikStatus}');";
                dbc.setData(qry);
                ListRobotik.Add(Mitarbeiter);
            }
            return ListRobotik;
        }


        // Alle Mitarbeiter werden angezeigt
        public void OutputAll(DataGridView dataGrid, BindingSource bindingsource)
        {
            string qry = "SELECT * FROM mitgliederrobotik;";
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
            string qry1 = $"SELECT * FROM mitgliederrobotik WHERE MitarbeiterID = {mitarbeiterID};";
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
            string qry2 = $"DELETE FROM mitgliederrobotik WHERE MitarbeiterID = {mitarbeiterID};";
            dbc.setData(qry2);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementVerein.Classes
{
    internal class Robotik
    {
        public int MitarbeiterID { get; set; }
        public int AbteilungsID { get; set; }
        public string Vorname { get; set; }
        public string Nachname { get; set; }
        public string EMail { get; set; }
        public enum Status
        {
            Aktiv,
            Inaktiv,
            Beurlaubt
        }
        public Status RobotikStatus { get; set; }



        // Konstruktoren
        public Robotik() { }
        public Robotik(int mitarbeiterID, int abteilungsID, string vorname, string nachname, string email, Status status)
        {
            this.MitarbeiterID = mitarbeiterID;
            this.AbteilungsID = abteilungsID;
            this.Vorname = vorname;
            this.Nachname = nachname;
            this.EMail = email;
            this.RobotikStatus = status;
        }
    }
}

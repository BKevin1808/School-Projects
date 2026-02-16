using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementVerein.Classes.Verwaltung
{
    internal class Softwareentwicklung
    {
        public int MitarbeiterID { get; set; }
        public int AbteilungsID { get; set; }
        public string Vorname { get; set; }
        public string Nachname { get; set; }
        public string EMail { get; set; }
        public string Ort { get; set; }
        public int PLZ { get; set; }
        public enum Status
        {
            Aktiv,
            Inaktiv,
            Beurlaubt
        }
        public Status RobotikStatus { get; set; }
        public string ProgrammierSprache { get; set; }





        // Konstruktoren
        public Softwareentwicklung() { }
        public Softwareentwicklung(int mitarbeiterID, int abteilungsID, string vorname, string nachname, string email, string ort, int plz, string programmierSprache, Status status)
        {
            this.MitarbeiterID = mitarbeiterID;
            this.AbteilungsID = abteilungsID;
            this.Vorname = vorname;
            this.Nachname = nachname;
            this.EMail = email;
            this.Ort = ort;
            this.PLZ = plz;
            this.ProgrammierSprache = programmierSprache;
            this.RobotikStatus = status;
        }
    }
}

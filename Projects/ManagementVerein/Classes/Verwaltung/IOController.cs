using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementVerein.Classes.Verwaltung
{
    internal class IOController
    {
        internal RobotikVerwaltung rVerwaltung { get; set; } = new RobotikVerwaltung();
        internal Softwareentwicklung sVerwaltung { get; set; } = new Softwareentwicklung();
    }
}

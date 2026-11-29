using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace Projet_final.Models
{
    internal class Seance
    {

        public int Id_Seance { get; set; }
        public DateTime Date_Seance { get; set; }
        public TimeOnly Heure_Debut { get; set; }
        public TimeOnly Heure_Fin { get; set; }
        public int Places_Max { get; set; }
        public int Places_Occupees { get; set; }
        public int Id_Activite { get; set; }

        public int Place_Disponibles()
        {
            return Places_Max-Places_Occupees;
        }


    }
}

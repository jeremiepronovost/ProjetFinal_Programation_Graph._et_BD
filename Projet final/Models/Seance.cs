using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace Projet_final.Models
{
    public class Seance
    {

        public int IdSeance { get; set; }
        public DateTime DateSeance { get; set; }
        public TimeOnly HeureDebut { get; set; }
        public TimeOnly HeureFin { get; set; }
        public int PlacesMax { get; set; }
        public int PlacesOccupees { get; set; }
        public int IdActivite { get; set; }

        public int PlacesDisponibles => PlacesMax - PlacesOccupees;
        public string DateAffichee => DateSeance.ToString("yyyy-MM-dd");
        public string DateAfficheeMois => DateSeance.ToString("MMMM");
        public string HeureDebutAffichee => HeureDebut.ToString("HH:mm");
        public string HeureFinAffichee => HeureFin.ToString("HH:mm");


    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Projet_final.Models
{
    public class SeanceActivite
    {
        public int IdActivite { get; set; }
        public int IdSeance { get; set; }
        public string NomActivite { get; set; }
        public DateTime DateSeance { get; set; }
        public TimeOnly HeureDebut { get; set; }
        public TimeOnly HeureFin { get; set; }
        public int PlacesMax { get; set; }
        public int PlacesOccupees { get; set; }
        public double PrixVente { get; set; }
        public string UrlImgActivite { get; set; }
        public string NomCategorie { get; set; }
        
        public double NoteAppreciation { get; set; } = -1;


        public int PlacesDisponibles => PlacesMax - PlacesOccupees;
        public string DateAffichee => DateSeance.ToString("D");
        public string DateAfficheeMois => DateSeance.ToString("MMMM");
        public string HeureDebutAffichee => HeureDebut.ToString("HH\\:mm");
        public string HeureFinAffichee => HeureFin.ToString("HH\\:mm");
    }
}

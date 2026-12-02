using System;
using System.Collections.Generic;
using System.Text;

namespace Projet_final.Models
{
    public class DetailInscription
    {
        public int IdSeance { get; set; }
        public string NomActivite { get; set; }
        public DateTime DateSeance { get; set; }
        public TimeOnly HeureDebut { get; set; }
        public TimeOnly HeureFin { get; set; }
        public int? NoteAppreciation { get; set; }

        // Propriétés calculées pour l'affichage.
        public string DateAffichee => DateSeance.ToString("yyyy-MM-dd");

        public string Horaire => HeureDebut.ToString("HH:mm")
            + " - " + HeureFin.ToString("HH:mm");

        public string NoteAffichee => NoteAppreciation == null
            ? "Non évaluée" : NoteAppreciation + "/5";
    }
}

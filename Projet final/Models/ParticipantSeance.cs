using System;
using System.Collections.Generic;
using System.Text;

namespace Projet_final.Models
{
    public class ParticipantSeance
    {
        public string NumeroAdherent { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public int? NoteAppreciation { get; set; }

        // Affichage de la note d'appréciation.
        public string NoteAffichee => NoteAppreciation == null ? "Non évaluée" : NoteAppreciation + "/5";
    }
}

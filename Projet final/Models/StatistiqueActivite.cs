using System;
using System.Collections.Generic;
using System.Text;

namespace Projet_final.Models
{
    public class StatistiqueActivite
    {
        public string NomActivite { get; set; }
        public double? NoteMoyenne { get; set; }
        public int NombreParticipants { get; set; }

        // Affichage de la note moyenne de l'activité

        public string NoteMoyenneAffichee => NoteMoyenne == null ? "Non Évaluée" : NoteMoyenne.Value.ToString("F2") + "/5";
    }
}

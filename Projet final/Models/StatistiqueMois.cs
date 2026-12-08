using System;
using System.Collections.Generic;
using System.Text;

namespace Projet_final.Models
{
    public class StatistiqueMois
    {
        public int Mois { get; set; }
        public double MoyenneParticipants { get; set; }

        // Affichage de la moyenne

        public string MoyenneAffichee => MoyenneParticipants.ToString("F2");
    }
}

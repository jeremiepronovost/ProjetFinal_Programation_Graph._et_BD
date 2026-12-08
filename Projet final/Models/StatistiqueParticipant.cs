using System;
using System.Collections.Generic;
using System.Text;

namespace Projet_final.Models
{
    public class StatistiqueParticipant
    {
        public string NumeroAdherent { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public int NombreSeances { get; set; }
        public double PrixMoyen { get; set; }
        // Propriété pour l'affichage
        public string NomComplet => $"{Prenom} {Nom}";
        public string PrixMoyenAffiche => PrixMoyen.ToString("F2") + " $";
    }
}

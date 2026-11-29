using System;
using System.Collections.Generic;
using System.Text;

namespace Projet_final.Models
{
    internal class Adherent
    {
        public string Numero_Adherent { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Adresse { get; set; }
        public DateTime Date_Naissance { get; set; }
        public int Age { get; set; }
    }
}

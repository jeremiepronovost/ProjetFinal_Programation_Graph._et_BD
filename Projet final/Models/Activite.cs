using System;
using System.Collections.Generic;
using System.Text;

namespace Projet_final.Models
{
    internal class Activite
    {

        public int IdActivite { get; set; }
        public string NomActivite { get; set; }
        public double CoutOrganisation { get; set; }
        public double PrixVente { get; set; }
        public string UrlImgActivite { get; set; }
        public int IdCategorie { get; set; }
        public string NomCategorie { get; set; }
        public double NoteMoyenne { get; set; }


    }
}

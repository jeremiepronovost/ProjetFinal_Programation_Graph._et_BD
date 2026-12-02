using Projet_final.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projet_final.Singletons
{
    public class GestionSession
    {
        private static GestionSession instance = null;

        // Appel du singleton gestion BD pour les connections
        private GestionBD gestionBD = GestionBD.GetInstance();

        public Administrateur AdministrateurConnecte { get; set; }

        public Adherent AdherentConnecte { get; set; }

        public bool EstAdministrateur => AdministrateurConnecte != null;
        public bool EstAdherent => AdherentConnecte != null;
        public bool EstConnecte => EstAdministrateur || EstAdherent;

        private GestionSession()
        {
        }

        public static GestionSession getInstance()
        {
            if (instance == null)
            {
                instance = new GestionSession();
            }
            return instance;
        }

        // connexion administrateur

        public bool connecterAdministrateur(string nomUtilisateur,
            string motDePasse)
        {
            if (EstConnecte)
            {
                return false;
            }

            AdministrateurConnecte =
                gestionBD.rechercherAdministrateur(nomUtilisateur, motDePasse);

            return AdministrateurConnecte != null;
        }


        // connexion adherent

        public bool connecterAdherent(string numeroAdherent)
        {
            if (EstConnecte)
            {
                return false;
            }

            AdherentConnecte =
                gestionBD.rechercherAdherent(numeroAdherent);

            return AdherentConnecte != null;
        }


        // Déconnexion

        public void Deconnecter()
        {
            AdministrateurConnecte = null;
            AdherentConnecte = null;
        }
    }
}

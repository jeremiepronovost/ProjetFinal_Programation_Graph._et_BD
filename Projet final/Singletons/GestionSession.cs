using Projet_final.Models;
using System;

namespace Projet_final.Singletons
{
    public class GestionSession
    {
        private static GestionSession instance = null;

        public event Action SessionChangee;

        private GestionBD gestionBD = GestionBD.GetInstance();

        public Administrateur AdministrateurConnecte { get; private set; }

        public Adherent AdherentConnecte { get; private set; }

        public bool EstAdministrateur => AdministrateurConnecte != null;
        public bool EstAdherent => AdherentConnecte != null;
        public bool EstConnecte => EstAdministrateur || EstAdherent;

        private GestionSession()
        {
        }

        public static MainWindow FenetrePrincipale { get; set; }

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

            if (AdministrateurConnecte != null)
            {
                SessionChangee?.Invoke();
                return true;
            }

            return false;
        }

        // connexion adherent

        public bool connecterAdherent(string numeroAdherent)
        {
            if (EstConnecte)
            {
                return false;
            }

            AdherentConnecte = gestionBD.rechercherAdherent(numeroAdherent);

            if (AdherentConnecte != null)
            {
                SessionChangee?.Invoke();
                return true;
            }

            return false;
        }

        // Déconnexion

        public void Deconnecter()
        {
            AdministrateurConnecte = null;
            AdherentConnecte = null;
            SessionChangee?.Invoke();
        }
    }
}
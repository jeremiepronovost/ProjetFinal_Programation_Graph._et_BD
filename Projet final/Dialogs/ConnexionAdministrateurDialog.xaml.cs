using Microsoft.UI.Xaml.Controls;
using Projet_final.Singletons;

namespace Projet_final.Dialogs
{
    public sealed partial class ConnexionAdministrateurDialog : ContentDialog
    {
        private GestionSession session = GestionSession.getInstance();

        public ConnexionAdministrateurDialog()
        {
            this.InitializeComponent();
        }


        // VALIDATION DES CHAMPS

        private bool validerChamps()
        {
            bool valide = true;

            tbErreurNomUtilisateur.Text = "";
            tbErreurMotDePasse.Text = "";
            tbErreurConnexion.Text = "";

            if (txtNomUtilisateur.Text.Trim() == "")
            {
                tbErreurNomUtilisateur.Text =
                    "Veuillez entrer votre nom d'utilisateur.";

                valide = false;
            }

            if (pbMotDePasse.Password.Trim() == "")
            {
                tbErreurMotDePasse.Text =
                    "Veuillez entrer votre mot de passe.";

                valide = false;
            }

            return valide;
        }


        // AUTHENTIFICATION

        private void cdConnexionAdministrateur_PrimaryButtonClick(
            ContentDialog sender,
            ContentDialogButtonClickEventArgs args)
        {
            if (!validerChamps())
            {
                // Empêche la fermeture du dialogue en cas d'erreur.
                args.Cancel = true;
                return;
            }

            if (!session.connecterAdministrateur(
                txtNomUtilisateur.Text.Trim(),
                pbMotDePasse.Password))
            {
                tbErreurConnexion.Text =
                    "Le nom d'utilisateur ou le mot de passe est incorrect.";

                args.Cancel = true;
            }
        }
    }
}
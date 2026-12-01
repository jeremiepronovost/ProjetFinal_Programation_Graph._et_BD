using Microsoft.UI.Xaml.Controls;
using Projet_final.Singletons;
using System.Text.RegularExpressions;

namespace Projet_final.Dialogs
{
    public sealed partial class ConnexionAdherentDialog : ContentDialog
    {
        private GestionSession session = GestionSession.getInstance();

        public ConnexionAdherentDialog()
        {
            this.InitializeComponent();
        }


        // VALIDATION DU NUMERO D'IDENTIFICATION

        private bool validerChamps()
        {
            tbErreurNumeroAdherent.Text = "";

            if (txtNumeroAdherent.Text.Trim() == "")
            {
                tbErreurNumeroAdherent.Text =
                    "Veuillez entrer votre numéro d'identification.";

                return false;
            }

            if (!Regex.IsMatch(txtNumeroAdherent.Text.Trim(),
                @"^\p{L}{2}-\d{4}-\d{3}$"))
            {
                tbErreurNumeroAdherent.Text =
                    "Format obligatoire : AT-2003-152.";

                return false;
            }

            return true;
        }


        // AUTHENTIFICATION

        private void cdConnexionAdherent_PrimaryButtonClick(
            ContentDialog sender,
            ContentDialogButtonClickEventArgs args)
        {
            if (!validerChamps())
            {
                args.Cancel = true;
                return;
            }

            if (!session.connecterAdherent(
                txtNumeroAdherent.Text.Trim().ToUpper()))
            {
                tbErreurNumeroAdherent.Text =
                    "Ce numéro d'identification ne correspond à aucun adhérent.";

                args.Cancel = true;
            }
        }
    }
}
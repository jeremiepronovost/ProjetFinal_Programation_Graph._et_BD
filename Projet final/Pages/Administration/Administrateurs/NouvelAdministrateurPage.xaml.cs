using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Projet_final.Singletons;
using Projet_final.Pages.Public;
using System;

namespace Projet_final.Pages.Administration.Administrateurs
{
    public sealed partial class NouvelAdministrateurPage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();


        public NouvelAdministrateurPage()
        {
            this.InitializeComponent();
        }


        // CHARGEMENT DE LA PAGE

        private void pageNouvelAdministrateur_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                Frame.Navigate(typeof(CataloguePage));
            }
        }


        // EFFACEMENT DES MESSAGES D'ERREUR

        private void viderErreurs()
        {
            tbErreurNomUtilisateur.Text = "";
            tbErreurMotDePasse.Text = "";
            tbErreurConfirmation.Text = "";
        }


        // REINITIALISATION DU FORMULAIRE

        private void viderChamps()
        {
            txtNomUtilisateur.Text = "";
            pbMotDePasse.Password = "";
            pbConfirmation.Password = "";

            viderErreurs();
        }


        // VALIDATION DU FORMULAIRE

        private bool validerChamps()
        {
            viderErreurs();

            bool valide = true;


            // NOM D'UTILISATEUR

            if (txtNomUtilisateur.Text.Trim() == "")
            {
                tbErreurNomUtilisateur.Text =
                    "Veuillez entrer un nom d'utilisateur.";

                valide = false;
            }


            // MOT DE PASSE

            if (pbMotDePasse.Password.Trim() == "")
            {
                tbErreurMotDePasse.Text =
                    "Veuillez entrer un mot de passe.";

                valide = false;
            }


            // CONFIRMATION DU MOT DE PASSE

            if (pbConfirmation.Password == "")
            {
                tbErreurConfirmation.Text =
                    "Veuillez confirmer le mot de passe.";

                valide = false;
            }
            else if (pbConfirmation.Password != pbMotDePasse.Password)
            {
                tbErreurConfirmation.Text =
                    "Les mots de passe ne correspondent pas.";

                valide = false;
            }

            return valide;
        }


        // AJOUT D'UN ADMINISTRATEUR

        private async void btnAjouter_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                return;
            }

            if (!validerChamps())
            {
                return;
            }

            string nomUtilisateur = txtNomUtilisateur.Text.Trim();
            string motDePasse = pbMotDePasse.Password;

            ContentDialog dialogue = new ContentDialog();

            dialogue.XamlRoot = this.XamlRoot;
            dialogue.CloseButtonText = "Fermer";

            btnAjouter.IsEnabled = false;

            try
            {
                await gestionBD.ajouterAdministrateur(
                    nomUtilisateur, motDePasse);
            }
            catch (Exception ex)
            {
                // Afficher le message d'erreur envoyé par MySQL.
                dialogue.Title = "Erreur d'ajout";
                dialogue.Content = ex.Message;

                await dialogue.ShowAsync();

                btnAjouter.IsEnabled = true;

                return;
            }

            dialogue.Title = "Ajout réussi";
            dialogue.Content =
                "Le nouvel administrateur a été créé avec succès.";

            await dialogue.ShowAsync();

            viderChamps();

            btnAjouter.IsEnabled = true;
        }


        // ANNULATION

        private void btnAnnuler_Click(
            object sender, RoutedEventArgs e)
        {
            viderChamps();
        }
    }
}
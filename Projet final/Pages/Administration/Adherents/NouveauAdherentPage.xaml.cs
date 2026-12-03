
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Projet_final.Models;
using AdherentModele = Projet_final.Models.Adherent;
using Projet_final.Singletons;
using Projet_final.Pages.Public;
using System;
using System.Text.RegularExpressions;

namespace Projet_final.Pages.Administration.Adherents
{
    public sealed partial class NouveauAdherentPage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        private DateTime dateNaissance;

        public NouveauAdherentPage()
        {
            this.InitializeComponent();
        }


        // VERIFICATION DES PERMISSIONS

        private void pageNouveauAdherent_Loaded(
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
            tbErreurNom.Text = "";
            tbErreurPrenom.Text = "";
            tbErreurAdresse.Text = "";
            tbErreurDateNaissance.Text = "";
        }


        // VALIDATION DU FORMULAIRE

        private bool validerChamps()
        {
            viderErreurs();

            bool valide = true;


            // NOM

            if (txtNom.Text.Trim() == "")
            {
                tbErreurNom.Text = "Veuillez entrer le nom.";
                valide = false;
            }


            // PRENOM

            if (txtPrenom.Text.Trim() == "")
            {
                tbErreurPrenom.Text = "Veuillez entrer le prénom.";
                valide = false;
            }


            // ADRESSE

            if (txtAdresse.Text.Trim() == "")
            {
                tbErreurAdresse.Text = "Veuillez entrer l'adresse.";
                valide = false;
            }


            // DATE DE NAISSANCE

            if (txtDateNaissance.Text.Trim() == "")
            {
                tbErreurDateNaissance.Text =
                    "Veuillez entrer la date de naissance.";

                valide = false;
            }
            else if (!Regex.IsMatch(txtDateNaissance.Text.Trim(),
                @"^\d{4}-\d{2}-\d{2}$"))
            {
                tbErreurDateNaissance.Text =
                    "Format obligatoire : AAAA-MM-JJ.";

                valide = false;
            }
            else if (!DateTime.TryParse(
                txtDateNaissance.Text.Trim(), out dateNaissance))
            {
                tbErreurDateNaissance.Text =
                    "La date de naissance est invalide.";

                valide = false;
            }
            else if (dateNaissance > DateTime.Today)
            {
                tbErreurDateNaissance.Text =
                    "La date de naissance ne peut pas être dans le futur.";

                valide = false;
            }
            else if (dateNaissance > DateTime.Today.AddYears(-18))
            {
                tbErreurDateNaissance.Text =
                    "L'adhérent doit avoir au moins 18 ans.";

                valide = false;
            }

            return valide;
        }


        // AJOUT D'UN ADHERENT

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

            AdherentModele a = new AdherentModele
            {
                Nom = txtNom.Text.Trim(),
                Prenom = txtPrenom.Text.Trim(),
                Adresse = txtAdresse.Text.Trim(),
                Date_Naissance = dateNaissance
            };

            ContentDialog dialogue = new ContentDialog();
            dialogue.XamlRoot = this.XamlRoot;
            dialogue.CloseButtonText = "Fermer";

            try
            {
                gestionBD.ajouterAdherent(a);
            }
            catch (Exception ex)
            {
                dialogue.Title = "Erreur";
                dialogue.Content = ex.Message;

                await dialogue.ShowAsync();

                return;
            }

            dialogue.Title = "Ajout réussi";
            dialogue.Content =
                "L'adhérent a été ajouté avec succès.";

            await dialogue.ShowAsync();

            // La liste sera rechargée depuis la BDD.
            Frame.Navigate(typeof(AdherentsPage));
        }


        // ANNULATION

        private void btnAnnuler_Click(
            object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AdherentsPage));
        }


        // RETOUR

        private void btnRetour_Click(
            object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AdherentsPage));
        }
    }
}

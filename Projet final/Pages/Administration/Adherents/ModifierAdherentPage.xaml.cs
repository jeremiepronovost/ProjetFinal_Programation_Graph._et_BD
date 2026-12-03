using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Projet_final.Models;
using Projet_final.Singletons;
using Projet_final.Pages.Public;
using System;
using AdherentModele = Projet_final.Models.Adherent;
using System.Text.RegularExpressions;

namespace Projet_final.Pages.Administration.Adherents
{
    public sealed partial class ModifierAdherentPage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        private AdherentModele adherentAModifier;
        private DateTime dateNaissance;

        public ModifierAdherentPage()
        {
            this.InitializeComponent();
        }


        // RECUPERATION DE L'ADHERENT SELECTIONNE

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (!session.EstAdministrateur)
            {
                return;
            }

            adherentAModifier = e.Parameter as AdherentModele;

            if (adherentAModifier != null)
            {
                remplirChamps();
            }
        }


        // VERIFICATION DES PERMISSIONS

        private void pageModifierAdherent_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                Frame.Navigate(typeof(CataloguePage));
            }
            else if (adherentAModifier == null)
            {
                Frame.Navigate(typeof(AdherentsPage));
            }
        }


        // PRE-REMPLISSAGE DU FORMULAIRE

        private void remplirChamps()
        {
            txtNumeroAdherent.Text = adherentAModifier.Numero_Adherent;
            txtNom.Text = adherentAModifier.Nom;
            txtPrenom.Text = adherentAModifier.Prenom;
            txtAdresse.Text = adherentAModifier.Adresse;

            txtDateNaissance.Text =
                adherentAModifier.Date_Naissance.ToString("yyyy-MM-dd");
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


        // MODIFICATION DE L'ADHERENT

        private async void btnModifier_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur || adherentAModifier == null)
            {
                return;
            }

            if (!validerChamps())
            {
                return;
            }

            // Création d'un objet contenant les nouvelles informations.
            // Le numéro d'identification initial est conservé.

            AdherentModele a = new AdherentModele
            {
                Numero_Adherent = adherentAModifier.Numero_Adherent,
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
                gestionBD.modifierAdherent(a);
            }
            catch (Exception ex)
            {
                dialogue.Title = "Erreur";
                dialogue.Content = ex.Message;

                await dialogue.ShowAsync();

                return;
            }

            dialogue.Title = "Modification réussie";
            dialogue.Content =
                "Les informations de l'adhérent ont été modifiées.";

            await dialogue.ShowAsync();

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

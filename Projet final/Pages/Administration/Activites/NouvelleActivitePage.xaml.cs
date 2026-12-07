using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Projet_final.Models;
using Projet_final.Singletons;
using Projet_final.Pages.Public;
using System;
using System.Text.RegularExpressions;
using System.Globalization;

namespace Projet_final.Pages.Administration.Activites
{
    public sealed partial class NouvelleActivitePage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        private double coutOrganisation;
        private double prixVente;

        public NouvelleActivitePage()
        {
            this.InitializeComponent();
        }


        // CHARGEMENT DES CATEGORIES

        private async void pageNouvelleActivite_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                Frame.Navigate(typeof(CataloguePage));
                return;
            }

            try
            {
                gestionBD.chargerListeCategories();

                cmbCategories.ItemsSource = gestionBD.listeCategories;

                if (gestionBD.listeCategories.Count == 0)
                {
                    tbErreurCategorie.Text =
                        "Vous devez d'abord créer une catégorie.";
                }
                else
                {
                    btnAjouter.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                ContentDialog dialogue = new ContentDialog();

                dialogue.Title = "Erreur de chargement";
                dialogue.Content = ex.Message;
                dialogue.CloseButtonText = "Fermer";
                dialogue.XamlRoot = this.XamlRoot;

                await dialogue.ShowAsync();
            }
        }


        // EFFACEMENT DES MESSAGES D'ERREUR

        private void viderErreurs()
        {
            tbErreurNomActivite.Text = "";
            tbErreurCategorie.Text = "";
            tbErreurCoutOrganisation.Text = "";
            tbErreurPrixVente.Text = "";
            tbErreurUrlImage.Text = "";
        }


        // Méthode générée par ChatGPT juste pour cette fois.
        // Permet d'accepter les montants avec une virgule ou un point
        // indépendamment de la langue du système.

        private bool convertirMontant(string texte, out double montant)
        {
            texte = texte.Trim().Replace(',', '.');

            return double.TryParse(texte,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out montant) && !double.IsInfinity(montant);
        }


        // VALIDATION DU FORMULAIRE

        private bool validerChamps()
        {
            viderErreurs();

            bool valide = true;


            // NOM DE L'ACTIVITE

            if (txtNomActivite.Text.Trim() == "")
            {
                tbErreurNomActivite.Text =
                    "Veuillez entrer le nom de l'activité.";

                valide = false;
            }


            // CATEGORIE

            if (cmbCategories.SelectedItem == null)
            {
                tbErreurCategorie.Text =
                    "Veuillez sélectionner une catégorie.";

                valide = false;
            }


            // COUT D'ORGANISATION

            if (txtCoutOrganisation.Text.Trim() == "")
            {
                tbErreurCoutOrganisation.Text =
                    "Veuillez entrer le coût d'organisation.";

                valide = false;
            }
            else if (!Regex.IsMatch(txtCoutOrganisation.Text.Trim(),
                @"^\d+([.,]\d{1,2})?$"))
            {
                tbErreurCoutOrganisation.Text =
                    "Veuillez entrer un montant positif ou nul avec deux décimales maximum.";

                valide = false;
            }
            else if (!convertirMontant(txtCoutOrganisation.Text,
                out coutOrganisation))
            {
                tbErreurCoutOrganisation.Text =
                    "Le montant est invalide.";

                valide = false;
            }


            // PRIX DE VENTE

            if (txtPrixVente.Text.Trim() == "")
            {
                tbErreurPrixVente.Text =
                    "Veuillez entrer le prix de vente.";

                valide = false;
            }
            else if (!Regex.IsMatch(txtPrixVente.Text.Trim(),
                @"^\d+([.,]\d{1,2})?$"))
            {
                tbErreurPrixVente.Text =
                    "Veuillez entrer un montant positif ou nul avec deux décimales maximum.";

                valide = false;
            }
            else if (!convertirMontant(txtPrixVente.Text,
                out prixVente))
            {
                tbErreurPrixVente.Text =
                    "Le montant est invalide.";

                valide = false;
            }


            // URL DE L'IMAGE

            if (txtUrlImage.Text.Trim() == "")
            {
                tbErreurUrlImage.Text =
                    "Veuillez entrer l'URL de l'image.";

                valide = false;
            }
            else if (!Regex.IsMatch(txtUrlImage.Text.Trim(),
                @"^https?://[^\s/]+[^\s]*$"))
            {
                tbErreurUrlImage.Text =
                    "L'URL doit commencer par http:// ou https:// et être valide.";

                valide = false;
            }

            return valide;
        }


        // AJOUT DE L'ACTIVITE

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

            Categorie categorie =
                cmbCategories.SelectedItem as Categorie;

            Activite a = new Activite
            {
                NomActivite = txtNomActivite.Text.Trim(),
                CoutOrganisation = coutOrganisation,
                PrixVente = prixVente,
                IdCategorie = categorie.IdCategorie,
                UrlImgActivite = txtUrlImage.Text.Trim(),
                NomCategorie = categorie.NomCategorie
            };

            ContentDialog dialogue = new ContentDialog();

            dialogue.XamlRoot = this.XamlRoot;
            dialogue.CloseButtonText = "Fermer";

            try
            {
                gestionBD.ajouterActivite(a);
            }
            catch (Exception ex)
            {
                dialogue.Title = "Erreur d'ajout";
                dialogue.Content = ex.Message;

                await dialogue.ShowAsync();

                return;
            }

            dialogue.Title = "Ajout réussi";
            dialogue.Content =
                "L'activité a été ajoutée avec succès.";

            await dialogue.ShowAsync();

            // La liste sera rechargée depuis la BDD.
            Frame.Navigate(typeof(ActivitesPage));
        }


        // ANNULATION

        private void btnAnnuler_Click(
            object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(ActivitesPage));
        }


        // RETOUR AUX ACTIVITES

        private void btnRetour_Click(
            object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(ActivitesPage));
        }
    }
}

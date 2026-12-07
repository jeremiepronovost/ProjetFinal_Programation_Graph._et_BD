using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Projet_final.Models;
using Projet_final.Singletons;
using Projet_final.Pages.Public;
using System;
using System.Text.RegularExpressions;
using System.Globalization;

namespace Projet_final.Pages.Administration.Activites
{
    public sealed partial class ModifierActivitePage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        private Activite activiteAModifier;

        private double coutOrganisation;
        private double prixVente;

        public ModifierActivitePage()
        {
            this.InitializeComponent();
        }


        // RECUPERATION DE L'ACTIVITE SELECTIONNEE

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            activiteAModifier = e.Parameter as Activite;
        }


        // CHARGEMENT DE LA PAGE

        private async void pageModifierActivite_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                Frame.Navigate(typeof(CataloguePage));
                return;
            }

            if (activiteAModifier == null)
            {
                Frame.Navigate(typeof(ActivitesPage));
                return;
            }

            btnModifier.IsEnabled = false;

            try
            {
                gestionBD.chargerListeCategories();

                cmbCategories.ItemsSource = gestionBD.listeCategories;

                remplirChamps();

                if (gestionBD.listeCategories.Count == 0)
                {
                    tbErreurCategorie.Text =
                        "Vous devez d'abord créer une catégorie.";
                }
                else
                {
                    btnModifier.IsEnabled = true;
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


        // PRE-REMPLISSAGE DU FORMULAIRE

        private void remplirChamps()
        {
            txtIdActivite.Text =
                activiteAModifier.IdActivite.ToString();

            txtNomActivite.Text =
                activiteAModifier.NomActivite;

            txtCoutOrganisation.Text =
                activiteAModifier.CoutOrganisation.ToString("0.00");

            txtPrixVente.Text =
                activiteAModifier.PrixVente.ToString("0.00");

            txtUrlImage.Text =
                activiteAModifier.UrlImgActivite;


            // Sélection de la catégorie actuelle de l'activité.

            foreach (Categorie c in gestionBD.listeCategories)
            {
                if (c.IdCategorie == activiteAModifier.IdCategorie)
                {
                    cmbCategories.SelectedItem = c;
                    break;
                }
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
        // Permet d'accepter les montants avec une virgule ou un point.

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


        // MODIFICATION DE L'ACTIVITE

        private async void btnModifier_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur || activiteAModifier == null)
            {
                return;
            }

            if (!validerChamps())
            {
                return;
            }

            Categorie categorie =
                cmbCategories.SelectedItem as Categorie;

            // Conservation de l'identifiant de l'activité initiale.

            Activite a = new Activite
            {
                IdActivite = activiteAModifier.IdActivite,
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
                gestionBD.modifierActivite(a);
            }
            catch (Exception ex)
            {
                dialogue.Title = "Erreur de modification";
                dialogue.Content = ex.Message;

                await dialogue.ShowAsync();

                return;
            }

            dialogue.Title = "Modification réussie";
            dialogue.Content =
                "L'activité a été modifiée avec succès.";

            await dialogue.ShowAsync();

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

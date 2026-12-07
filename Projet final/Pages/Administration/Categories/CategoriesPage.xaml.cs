using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Projet_final.Models;
using Projet_final.Singletons;
using Projet_final.Pages.Public;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Projet_final.Pages.Administration.Categories
{
    public sealed partial class CategoriesPage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        private ObservableCollection<Categorie> categoriesAffichees =
            new ObservableCollection<Categorie>();

        public ObservableCollection<Categorie> CategoriesAffichees
            => categoriesAffichees;

        // Contrôles utilisés dans le dialogue d'ajout et de modification.
        private TextBox txtNomCategorie;
        private TextBlock tbErreurNomCategorie;

        private Categorie categorieAModifier;


        public CategoriesPage()
        {
            this.InitializeComponent();
        }


        // CHARGEMENT DE LA PAGE

        private async void pageCategories_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                Frame.Navigate(typeof(CataloguePage));
                return;
            }

            await chargerCategories();
        }


        // CHARGEMENT DES CATEGORIES DEPUIS LA BDD

        private async Task chargerCategories()
        {
            try
            {
                gestionBD.chargerListeCategories();

                afficherCategories(txtRecherche.Text);
            }
            catch (Exception ex)
            {
                await afficherMessage(
                    "Erreur de chargement", ex.Message);
            }
        }


        // AFFICHAGE ET FILTRAGE

        private void afficherCategories(string recherche)
        {
            categoriesAffichees.Clear();

            recherche = recherche.Trim().ToLower();

            foreach (Categorie c in gestionBD.listeCategories)
            {
                if (c.NomCategorie.ToLower().Contains(recherche))
                {
                    categoriesAffichees.Add(c);
                }
            }

            tbNombreCategories.Text =
                categoriesAffichees.Count + " catégorie(s)";

            if (categoriesAffichees.Count == 0)
            {
                tbAucunResultat.Visibility = Visibility.Visible;
            }
            else
            {
                tbAucunResultat.Visibility = Visibility.Collapsed;
            }
        }


        // RECHERCHE

        private void txtRecherche_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            if (tbNombreCategories == null || tbAucunResultat == null)
            {
                return;
            }

            if (session.EstAdministrateur)
            {
                afficherCategories(txtRecherche.Text);
            }
        }


        // AJOUT D'UNE CATEGORIE

        private async void btnAjouter_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                return;
            }

            await afficherFormulaireCategorie(null);
        }


        // MODIFICATION D'UNE CATEGORIE

        private async void btnModifier_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                return;
            }

            Button bouton = sender as Button;

            Categorie c = bouton.Tag as Categorie;

            if (c != null)
            {
                await afficherFormulaireCategorie(c);
            }
        }


        // FORMULAIRE COMMUN POUR L'AJOUT ET LA MODIFICATION

        private async Task afficherFormulaireCategorie(Categorie c)
        {
            categorieAModifier = c;

            ContentDialog dialogue = new ContentDialog();

            dialogue.XamlRoot = this.XamlRoot;
            dialogue.CloseButtonText = "Annuler";
            dialogue.DefaultButton = ContentDialogButton.Primary;

            txtNomCategorie = new TextBox();

            txtNomCategorie.Header = "Nom de la catégorie";
            txtNomCategorie.PlaceholderText = "Nom de la catégorie";

            tbErreurNomCategorie = new TextBlock();

            tbErreurNomCategorie.Foreground =
                new Microsoft.UI.Xaml.Media.SolidColorBrush(
                    Microsoft.UI.Colors.Firebrick);

            tbErreurNomCategorie.FontSize = 12;
            tbErreurNomCategorie.TextWrapping = TextWrapping.Wrap;


            if (categorieAModifier == null)
            {
                dialogue.Title = "Nouvelle catégorie";
                dialogue.PrimaryButtonText = "Ajouter";
            }
            else
            {
                dialogue.Title = "Modifier la catégorie";
                dialogue.PrimaryButtonText = "Enregistrer";

                txtNomCategorie.Text =
                    categorieAModifier.NomCategorie;
            }


            StackPanel panneau = new StackPanel();

            panneau.Spacing = 5;
            panneau.Children.Add(txtNomCategorie);
            panneau.Children.Add(tbErreurNomCategorie);

            dialogue.Content = panneau;

            // Association de l'événement au bouton principal du dialogue.
            dialogue.PrimaryButtonClick +=
                cdCategorie_PrimaryButtonClick;

            ContentDialogResult resultat = await dialogue.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                if (categorieAModifier == null)
                {
                    await afficherMessage(
                        "Ajout réussi",
                        "La catégorie a été ajoutée avec succès.");
                }
                else
                {
                    await afficherMessage(
                        "Modification réussie",
                        "La catégorie a été modifiée avec succès.");
                }

                await chargerCategories();
            }
        }


        // VALIDATION DU FORMULAIRE

        private bool validerChamps()
        {
            tbErreurNomCategorie.Text = "";

            string nom = txtNomCategorie.Text.Trim();

            if (nom == "")
            {
                tbErreurNomCategorie.Text =
                    "Veuillez entrer le nom de la catégorie.";

                return false;
            }


            // Vérification des doublons.

            foreach (Categorie c in gestionBD.listeCategories)
            {
                if (c.NomCategorie.ToLower() == nom.ToLower())
                {
                    if (categorieAModifier == null ||
                        c.IdCategorie != categorieAModifier.IdCategorie)
                    {
                        tbErreurNomCategorie.Text =
                            "Cette catégorie existe déjà.";

                        return false;
                    }
                }
            }

            return true;
        }


        // ENREGISTREMENT DE LA CATEGORIE

        private void cdCategorie_PrimaryButtonClick(
            ContentDialog sender,
            ContentDialogButtonClickEventArgs args)
        {
            if (!session.EstAdministrateur)
            {
                args.Cancel = true;
                return;
            }

            if (!validerChamps())
            {
                args.Cancel = true;
                return;
            }

            Categorie c = new Categorie();

            c.NomCategorie = txtNomCategorie.Text.Trim();

            try
            {
                if (categorieAModifier == null)
                {
                    gestionBD.ajouterCategorie(c);
                }
                else
                {
                    c.IdCategorie = categorieAModifier.IdCategorie;

                    gestionBD.modifierCategorie(c);
                }
            }
            catch (Exception ex)
            {
                // Le dialogue reste ouvert si la BDD refuse l'opération.
                tbErreurNomCategorie.Text = ex.Message;

                args.Cancel = true;
            }
        }


        // SUPPRESSION D'UNE CATEGORIE

        private async void btnSupprimer_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                return;
            }

            Button bouton = sender as Button;

            Categorie c = bouton.Tag as Categorie;

            if (c == null)
            {
                return;
            }

            ContentDialog confirmation = new ContentDialog();

            confirmation.Title = "Confirmation de suppression";

            confirmation.Content =
                "Voulez-vous vraiment supprimer la catégorie " +
                c.NomCategorie + " ?";

            confirmation.PrimaryButtonText = "Supprimer";
            confirmation.CloseButtonText = "Annuler";
            confirmation.DefaultButton = ContentDialogButton.Close;
            confirmation.XamlRoot = this.XamlRoot;

            ContentDialogResult resultat =
                await confirmation.ShowAsync();

            if (resultat != ContentDialogResult.Primary)
            {
                return;
            }

            if (!session.EstAdministrateur)
            {
                return;
            }

            try
            {
                gestionBD.supprimerCategorie(c.IdCategorie);
            }
            catch (Exception ex)
            {
                await afficherMessage(
                    "Erreur de suppression", ex.Message);

                return;
            }

            await afficherMessage(
                "Suppression réussie",
                "La catégorie a été supprimée avec succès.");

            await chargerCategories();
        }


        // AFFICHAGE DES MESSAGES

        private async Task afficherMessage(
            string titre, string message)
        {
            ContentDialog dialogue = new ContentDialog();

            dialogue.Title = titre;
            dialogue.Content = message;
            dialogue.CloseButtonText = "Fermer";
            dialogue.XamlRoot = this.XamlRoot;

            await dialogue.ShowAsync();
        }
    }
}
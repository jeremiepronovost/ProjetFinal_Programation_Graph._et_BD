using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Projet_final.Models;
using Projet_final.Singletons;
using Projet_final.Pages.Public;
using Projet_final.Pages.Administration.Seances;
using System;
using System.Collections.ObjectModel;

namespace Projet_final.Pages.Administration.Activites
{
    public sealed partial class DetailsActivitePage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        private Activite activite;

        public ObservableCollection<Seance> SeancesAffichees
            => gestionBD.listeSeances;


        public DetailsActivitePage()
        {
            this.InitializeComponent();
        }


        // RECUPERATION DE L'ACTIVITE SELECTIONNEE

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            activite = e.Parameter as Activite;
        }


        // CHARGEMENT DE LA PAGE

        private async void pageDetailsActivite_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                Frame.Navigate(typeof(CataloguePage));
                return;
            }

            if (activite == null)
            {
                Frame.Navigate(typeof(ActivitesPage));
                return;
            }

            afficherInformations();

            btnAjouterSeance.IsEnabled = true;

            try
            {
                chargerSeances();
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


        // AFFICHAGE DES INFORMATIONS DE L'ACTIVITE

        private void afficherInformations()
        {
            tbNomActivite.Text = activite.NomActivite;

            tbNomCategorie.Text = activite.NomCategorie;

            tbIdActivite.Text =
                "Activité n° " + activite.IdActivite;

            tbCoutOrganisation.Text =
                activite.CoutOrganisation.ToString("0.00") + " $";

            tbPrixVente.Text =
                activite.PrixVente.ToString("0.00") + " $";

            tbUrlImage.Text = activite.UrlImgActivite;
        }


        // CHARGEMENT DES SEANCES DE L'ACTIVITE

        private void chargerSeances()
        {
            gestionBD.listeSeances.Clear();

            gestionBD.chargerListeSeancesActivite(
                activite.IdActivite);

            tbNombreSeances.Text =
                SeancesAffichees.Count + " séance(s)";

            if (SeancesAffichees.Count == 0)
            {
                tbAucuneSeance.Visibility = Visibility.Visible;
            }
            else
            {
                tbAucuneSeance.Visibility = Visibility.Collapsed;
            }
        }


        // AJOUT D'UNE SEANCE

        private void btnAjouterSeance_Click(
            object sender, RoutedEventArgs e)
        {
            if (session.EstAdministrateur && activite != null)
            {
                // Transmission de l'activité concernée.
                Frame.Navigate(typeof(NouvelleSeancePage), activite);
            }
        }


        // DETAILS D'UNE SEANCE

        private void btnDetailsSeance_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                return;
            }

            Button bouton = sender as Button;

            Seance s = bouton.Tag as Seance;

            if (s != null)
            {
                Frame.Navigate(typeof(DetailsSeancePage), s);
            }
        }


        // MODIFICATION D'UNE SEANCE

        private void btnModifierSeance_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                return;
            }

            Button bouton = sender as Button;

            Seance s = bouton.Tag as Seance;

            if (s != null)
            {
                Frame.Navigate(typeof(ModifierSeancePage), s);
            }
        }

        // SUPPRESSION DE L'ACTIVITE
        private async void btnSupprimer_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur || activite == null)
            {
                return;
            }

            ContentDialog confirmation = new ContentDialog();

            confirmation.Title = "Confirmation de suppression";

            confirmation.Content =
                "Voulez-vous vraiment supprimer l'activité " +
                activite.NomActivite + " ?";

            confirmation.PrimaryButtonText = "Supprimer";
            confirmation.CloseButtonText = "Annuler";
            confirmation.DefaultButton = ContentDialogButton.Close;
            confirmation.XamlRoot = this.XamlRoot;

            ContentDialogResult resultat = await confirmation.ShowAsync();

            if (resultat != ContentDialogResult.Primary ||
                !session.EstAdministrateur)
            {
                return;
            }

            ContentDialog dialogue = new ContentDialog();

            dialogue.XamlRoot = this.XamlRoot;
            dialogue.CloseButtonText = "Fermer";

            try
            {
                gestionBD.supprimerActivite(activite.IdActivite);
            }
            catch (Exception ex)
            {
                dialogue.Title = "Erreur de suppression";
                dialogue.Content = ex.Message;

                await dialogue.ShowAsync();

                return;
            }

            dialogue.Title = "Suppression réussie";
            dialogue.Content = "L'activité a été supprimée avec succès.";

            await dialogue.ShowAsync();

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
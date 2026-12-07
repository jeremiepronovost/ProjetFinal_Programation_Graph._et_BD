using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Projet_final.Models;
using Projet_final.Singletons;
using Projet_final.Pages.Public;
using Projet_final.Pages.Administration.Activites;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Projet_final.Pages.Administration.Seances
{
    public sealed partial class DetailsSeancePage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        private Seance seance;

        public ObservableCollection<ParticipantSeance> ParticipantsAffiches
        { get; } = new ObservableCollection<ParticipantSeance>();


        public DetailsSeancePage()
        {
            this.InitializeComponent();
        }


        // RECUPERATION DE LA SEANCE SELECTIONNEE

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            seance = e.Parameter as Seance;
        }


        // CHARGEMENT DE LA PAGE

        private async void pageDetailsSeance_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                Frame.Navigate(typeof(CataloguePage));
                return;
            }

            if (seance == null)
            {
                retournerAuxSeances();
                return;
            }

            btnSupprimer.IsEnabled = false;

            afficherInformations();

            try
            {
                await chargerParticipants();

                btnSupprimer.IsEnabled = true;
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


        // AFFICHAGE DES INFORMATIONS DE LA SEANCE

        private void afficherInformations()
        {
            tbIdSeance.Text = "Séance n° " + seance.IdSeance;

            tbDateSeance.Text =
                seance.DateSeance.ToString("yyyy-MM-dd");

            tbHoraire.Text =
                seance.HeureDebut.ToString("HH:mm") + " - " +
                seance.HeureFin.ToString("HH:mm");

            tbPlacesMax.Text = seance.PlacesMax.ToString();

            afficherOccupation(seance.PlacesOccupees);
        }


        // AFFICHAGE DES PLACES OCCUPEES ET DISPONIBLES

        private void afficherOccupation(int placesOccupees)
        {
            tbPlacesOccupees.Text = placesOccupees.ToString();

            tbPlacesDisponibles.Text =
                (seance.PlacesMax - placesOccupees).ToString();

            if (seance.PlacesMax > 0)
            {
                pbOccupation.Value =
                    (double)placesOccupees / seance.PlacesMax * 100;
            }
            else
            {
                pbOccupation.Value = 0;
            }
        }


        // CHARGEMENT DES PARTICIPANTS

        private async Task chargerParticipants()
        {
            ParticipantsAffiches.Clear();

            ObservableCollection<ParticipantSeance> participants =
                await gestionBD.rechercherParticipantsSeance(
                    seance.IdSeance);

            foreach (ParticipantSeance participant in participants)
            {
                ParticipantsAffiches.Add(participant);
            }

            tbNombreParticipants.Text =
                ParticipantsAffiches.Count + " participant(s)";

            // Actualiser le nombre de places occupées.
            afficherOccupation(ParticipantsAffiches.Count);

            if (ParticipantsAffiches.Count == 0)
            {
                tbAucunParticipant.Visibility = Visibility.Visible;
            }
            else
            {
                tbAucunParticipant.Visibility = Visibility.Collapsed;
            }
        }


        // SUPPRESSION DE LA SEANCE

        private async void btnSupprimer_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur || seance == null)
            {
                return;
            }

            ContentDialog confirmation = new ContentDialog();

            confirmation.Title = "Confirmation de suppression";

            confirmation.Content =
                "Voulez-vous vraiment supprimer la séance du " +
                seance.DateSeance.ToString("yyyy-MM-dd") + " ?";

            confirmation.PrimaryButtonText = "Supprimer";
            confirmation.CloseButtonText = "Annuler";
            confirmation.DefaultButton = ContentDialogButton.Close;
            confirmation.XamlRoot = this.XamlRoot;

            ContentDialogResult resultat =
                await confirmation.ShowAsync();

            if (resultat != ContentDialogResult.Primary ||
                !session.EstAdministrateur)
            {
                return;
            }

            ContentDialog dialogue = new ContentDialog();

            dialogue.XamlRoot = this.XamlRoot;
            dialogue.CloseButtonText = "Fermer";

            btnSupprimer.IsEnabled = false;

            try
            {
                await gestionBD.supprimerSeance(seance.IdSeance);
            }
            catch (Exception ex)
            {
                // Afficher le message d'erreur envoyé par MySQL.
                dialogue.Title = "Erreur de suppression";
                dialogue.Content = ex.Message;

                await dialogue.ShowAsync();

                btnSupprimer.IsEnabled = true;

                return;
            }

            dialogue.Title = "Suppression réussie";
            dialogue.Content =
                "La séance a été supprimée avec succès.";

            await dialogue.ShowAsync();

            retournerAuxSeances();
        }


        // RETOUR A LA PAGE PRECEDENTE

        private void retournerAuxSeances()
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
            else
            {
                Frame.Navigate(typeof(ActivitesPage));
            }
        }


        // BOUTON RETOUR

        private void btnRetour_Click(
            object sender, RoutedEventArgs e)
        {
            retournerAuxSeances();
        }
    }
}

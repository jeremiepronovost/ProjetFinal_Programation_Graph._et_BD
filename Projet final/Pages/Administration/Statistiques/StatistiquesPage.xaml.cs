using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Projet_final.Models;
using Projet_final.Singletons;
using Projet_final.Pages.Public;
using System;
using System.Threading.Tasks;

namespace Projet_final.Pages.Administration.Statistiques
{
    public sealed partial class StatistiquesPage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        public StatistiquesPage()
        {
            this.InitializeComponent();
        }


        // CHARGEMENT DE LA PAGE

        private async void pageStatistiques_Loaded(object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                Frame.Navigate(typeof(CataloguePage));
                return;
            }

            await chargerStatistiques();
        }


        // RECUPERATION ET AFFICHAGE DES STATISTIQUES

        private async Task chargerStatistiques()
        {
            btnActualiser.IsEnabled = false;

            try
            {
                Projet_final.Models.Statistiques statistiques =
                    await gestionBD.chargerStatistiques();


                // Participants les plus actifs.

                icParticipantsPlusActifs.ItemsSource =
                    statistiques.ParticipantsPlusActifs;

                if (statistiques.ParticipantsPlusActifs.Count == 0)
                {
                    tbAucunParticipant.Visibility = Visibility.Visible;
                }
                else
                {
                    tbAucunParticipant.Visibility = Visibility.Collapsed;
                }


                // Prix moyens par participant.

                icPrixMoyensParticipants.ItemsSource =
                    statistiques.PrixMoyensParticipants;


                // Notes moyennes par activité.

                icNotesActivites.ItemsSource =
                    statistiques.NotesActivites;


                // Moyenne générale des notes.

                if (statistiques.NoteMoyenneGenerale == null)
                {
                    tbNoteMoyenneGenerale.Text = "Non évaluée";
                }
                else
                {
                    tbNoteMoyenneGenerale.Text =
                        statistiques.NoteMoyenneGenerale.Value.ToString("0.00") + " / 5";
                }


                // Nombre de participants par activité.

                icParticipantsActivites.ItemsSource =
                    statistiques.ParticipantsActivites;


                // Participation moyenne mensuelle.

                icParticipantsMois.ItemsSource =
                    statistiques.ParticipantsMois;


                // Date et heure de la dernière actualisation.

                tbDerniereActualisation.Text =
                    "Dernière actualisation : " +
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }
            catch (Exception ex)
            {
                ContentDialog dialogue = new ContentDialog();

                dialogue.Title = "Erreur";
                dialogue.Content = ex.Message;
                dialogue.CloseButtonText = "Fermer";
                dialogue.XamlRoot = this.XamlRoot;

                await dialogue.ShowAsync();
            }

            btnActualiser.IsEnabled = true;
        }


        // ACTUALISATION DES STATISTIQUES

        private async void btnActualiser_Click(object sender, RoutedEventArgs e)
        {
            if (session.EstAdministrateur)
            {
                await chargerStatistiques();
            }
        }
    }
}
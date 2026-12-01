
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MySqlX.XDevAPI;
using Projet_final.Pages.Administration.Activites;
using Projet_final.Pages.Administration.Adherents;
using Projet_final.Pages.Public;
using Projet_final.Singletons;
using System.Threading.Tasks;

namespace Projet_final
{
    public sealed partial class MainWindow : Window
    {
        private GestionSession session = GestionSession.getInstance();

        public MainWindow()
        {
            this.InitializeComponent();

            // Au démarrage, aucun utilisateur n'est connecté.

            afficherMenuVisiteur();

            // Le catalogue est la page affichée par défaut.

            navView.SelectedItem = nviCatalogue;

            mainFrame.Navigate(typeof(CataloguePage));
        }


        // NAVIGATION PRINCIPALE

        private void navView_ItemInvoked(
            NavigationView sender,
            NavigationViewItemInvokedEventArgs args)
        {
            NavigationViewItem item =
                args.InvokedItemContainer as NavigationViewItem;

            if (item == null)
                return;

            switch (item.Tag?.ToString())
            {
                case "catalogue":

                    mainFrame.Navigate(typeof(CataloguePage));

                    break;


                case "connexion":

                    flyoutConnexion.ShowAt(btnConnexion);           // affiche le flyout de connexion A verifier avec les notes de cours

                    break;


                case "adherents":
                    if (session.EstAdministrateur)
                    {
                        mainFrame.Navigate(typeof(AdherentsPage));
                    }
                   

                    break;


                case "activites":

                    mainFrame.Navigate(typeof(ActivitesPage));

                    break;
            }
        }


        // AFFICHAGE DU MENU VISITEUR

        private void afficherMenuVisiteur()
        {
            tbUtilisateur.Text = "Se connecter";

            nviConnexion.Visibility = Visibility.Visible;

            nviDeconnexion.Visibility = Visibility.Collapsed;

            nviMesInscriptions.Visibility = Visibility.Collapsed;

            afficherMenuAdministration(false);
        }


        // AFFICHAGE DES OPTIONS ADMINISTRATEUR

        private void afficherMenuAdministration(bool afficher)
        {
            Visibility visibilite;

            if (afficher)
            {
                visibilite = Visibility.Visible;
            }
            else
            {
                visibilite = Visibility.Collapsed;
            }

            nvihAdministration.Visibility = visibilite;

            nviAdherents.Visibility = visibilite;

            nviActivites.Visibility = visibilite;

            nviCategories.Visibility = visibilite;

            nviAdministrateurs.Visibility = visibilite;

            nviStatistiques.Visibility = visibilite;

            nviExportation.Visibility = visibilite;
        }


        // CONNEXION ADHERENT

        private async void mfiConnexionAdherent_Click(
            object sender,
            RoutedEventArgs e)
        {
            // À remplacer par la boîte de dialogue de connexion.

            await afficherMessage(
                "Connexion adhérent",
                "La connexion adhérent sera disponible prochainement.");
        }


        // CONNEXION ADMINISTRATEUR

        private async void mfiConnexionAdministrateur_Click(
            object sender,
            RoutedEventArgs e)
        {
            // À remplacer par la boîte de dialogue de connexion.

            await afficherMessage(
                "Connexion administrateur",
                "La connexion administrateur sera disponible prochainement.");
        }


        // AFFICHAGE D'UN MESSAGE

        private async Task afficherMessage(
            string titre,
            string message)
        {
            ContentDialog dialogue = new ContentDialog();

            dialogue.Title = titre;

            dialogue.Content = message;

            dialogue.CloseButtonText = "Fermer";

            dialogue.XamlRoot = gridPrincipal.XamlRoot;

            await dialogue.ShowAsync();
        }
    }
}

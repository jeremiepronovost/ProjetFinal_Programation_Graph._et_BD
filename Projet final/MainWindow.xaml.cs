using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Projet_final.Dialogs;
using Projet_final.Models;
using Projet_final.Pages.Adherent;
using Projet_final.Pages.Administration.Activites;
using Projet_final.Pages.Administration.Adherents;
using Projet_final.Pages.Administration.Administrateurs;
using Projet_final.Pages.Administration.Categories;
using Projet_final.Pages.Administration.Exportation;
using Projet_final.Pages.Administration.Statistiques;
using Projet_final.Pages.Connexion;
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

            GestionSession.FenetrePrincipale = this;

            session.SessionChangee += rafraichirMenu;

            // Affichage initial (aucun utilisateur connecté au démarrage).
            rafraichirMenu();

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
                    // affiche le flyout de connexion A verifier avec les notes de cours
                    flyoutConnexion.ShowAt(btnConnexion);
                    break;

                case "deconnexion":
                    deconnecter();
                    break;

                case "adherents":
                    if (session.EstAdministrateur)
                    {
                        mainFrame.Navigate(typeof(AdherentsPage));
                    }
                    break;
                case "administrateurs":

                    if (session.EstAdministrateur)
                    {
                        mainFrame.Navigate(typeof(NouvelAdministrateurPage));
                    }

                    break;
                case "categories":

                    if (session.EstAdministrateur)
                    {
                        mainFrame.Navigate(typeof(CategoriesPage));
                    }

                    break;

                case "activites":
                    mainFrame.Navigate(typeof(ActivitesPage));
                    break;

                case "statistiques":

                    if (session.EstAdministrateur)
                    {
                        mainFrame.Navigate(typeof(StatistiquesPage));
                    }

                    break;

                case "exportation":

                    if (session.EstAdministrateur)
                    {
                        mainFrame.Navigate(typeof(ExportationPage));
                    }

                    break;

                case "mesInscriptions":
                    try { 
                    string numeroAdherent = session.AdherentConnecte?.Numero_Adherent;
                    GestionBD.GetInstance().chargerListeInscriptionsAdherent(numeroAdherent);
                    } 
                    catch (Exception e) { 
                    tbErreur.Text = "Erreur lors du chargement des inscriptions : " + e.Message;
                    }


                    mainFrame.Navigate(typeof(MesInscriptionsPage));
                    break;
            }
        }


        // MISE À JOUR DU MENU SELON LA SESSION

        private void rafraichirMenu()
        {
            bool estAdherent = session.EstAdherent;
            bool estAdmin = session.EstAdministrateur;
            bool estConnecte = session.EstConnecte;

            

            nviConnexion.Visibility =
                estConnecte ? Visibility.Collapsed : Visibility.Visible;

            nviDeconnexion.Visibility =
                estConnecte ? Visibility.Visible : Visibility.Collapsed;

            mfiDeconnexion.Visibility =
                estConnecte ? Visibility.Visible : Visibility.Collapsed;

            nviMesInscriptions.Visibility =
                estAdherent ? Visibility.Visible : Visibility.Collapsed;

            mfiConnexionAdherent.Visibility = 
                estConnecte ? Visibility.Collapsed : Visibility.Visible;

            mfiConnexionAdministrateur.Visibility = 
                estConnecte ? Visibility.Collapsed : Visibility.Visible;

            
            afficherMenuAdministration(estAdmin);

            // AFFICHAGE DU NOM DE L'UTILISATEUR CONNECTE

            if (estAdherent)
            {
                tbUtilisateur.Text =
                    session.AdherentConnecte.Prenom + " " +
                    session.AdherentConnecte.Nom;
            }
            else if (estAdmin)
            {
                tbUtilisateur.Text =
                    session.AdministrateurConnecte.Nom_Utilisateur;
            }
            else
            {
                tbUtilisateur.Text = "Se connecter";
            }
        }


        // AFFICHAGE DES OPTIONS ADMINISTRATEUR

        private void afficherMenuAdministration(bool afficher)
        {
            Visibility visibilite =
                afficher ? Visibility.Visible : Visibility.Collapsed;

            

            nvihAdministration.Visibility = visibilite;
            nviAdherents.Visibility = visibilite;
            nviActivites.Visibility = visibilite;
            nviCategories.Visibility = visibilite;
            nviAdministrateurs.Visibility = visibilite;
            nviStatistiques.Visibility = visibilite;
            nviExportation.Visibility = visibilite;

        }


        


        // CONNEXION ADHERENT

        private void mfiConnexionAdherent_Click(
            object sender,
            RoutedEventArgs e)
        {
            mainFrame.Navigate(typeof(ConnexionAdherentPage));
        }


        // CONNEXION ADMINISTRATEUR

        private async void mfiConnexionAdministrateur_Click(object sender, RoutedEventArgs e)
        {
            ConnexionAdministrateurDialog dialogue = new ConnexionAdministrateurDialog();

            dialogue.XamlRoot = gridPrincipal.XamlRoot;

            await dialogue.ShowAsync();
        }

        // DÉCONNEXION

        private void mfiDeconnexionAdherent_Click(
            object sender,
            RoutedEventArgs e)
        {
            deconnecter();
        }

        private void deconnecter()
        {
            session.Deconnecter();   // déclenche rafraichirMenu()
            mainFrame.Navigate(typeof(CataloguePage));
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

     

        private void mfiDeconnexion_Click(object sender, RoutedEventArgs e)
        {
            deconnecter();
        }
    }
}
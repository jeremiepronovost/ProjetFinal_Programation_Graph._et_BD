
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Projet_final.Models;
using Projet_final.Singletons;
using Projet_final.Pages.Public;
using System;
using System.Collections.ObjectModel;

namespace Projet_final.Pages.Administration.Activites
{
    public sealed partial class ActivitesPage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        private ObservableCollection<Activite> activitesAffichees =
            new ObservableCollection<Activite>();

        public ObservableCollection<Activite> ActivitesAffichees
            => activitesAffichees;


        public ActivitesPage()
        {
            this.InitializeComponent();
        }


        // CHARGEMENT DE LA PAGE

        private async void pageActivites_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                Frame.Navigate(typeof(CataloguePage));
                return;
            }

            try
            {
                gestionBD.chargerListeActivites();

                afficherActivites(txtRecherche.Text);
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


        // AFFICHAGE ET FILTRAGE DES ACTIVITES

        private void afficherActivites(string recherche)
        {
            activitesAffichees.Clear();

            recherche = recherche.Trim().ToLower();

            // Recherche par nom ou par catégorie.

            foreach (Activite a in gestionBD.listeActivites)
            {
                if (a.NomActivite.ToLower().Contains(recherche) ||
                    a.NomCategorie.ToLower().Contains(recherche))
                {
                    activitesAffichees.Add(a);
                }
            }

            tbNombreActivites.Text =
                activitesAffichees.Count + " activité(s)";

            if (activitesAffichees.Count == 0)
            {
                tbAucunResultat.Visibility = Visibility.Visible;
            }
            else
            {
                tbAucunResultat.Visibility = Visibility.Collapsed;
            }
        }


        // RECHERCHE D'UNE ACTIVITE

        private void txtRecherche_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            if (tbAucunResultat == null || tbNombreActivites == null)
            {
                return;
            }

            if (session.EstAdministrateur)
            {
                afficherActivites(txtRecherche.Text);
            }
        }


        // AJOUT D'UNE ACTIVITE

        private void btnAjouter_Click(
            object sender, RoutedEventArgs e)
        {
            if (session.EstAdministrateur)
            {
                Frame.Navigate(typeof(NouvelleActivitePage));
            }
        }


        // DETAILS D'UNE ACTIVITE

        private void btnDetails_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                return;
            }

            Button bouton = sender as Button;

            Activite a = bouton.Tag as Activite;

            if (a != null)
            {
                Frame.Navigate(typeof(DetailsActivitePage), a);
            }
        }


        // MODIFICATION D'UNE ACTIVITE

        private void btnModifier_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                return;
            }

            Button bouton = sender as Button;

            Activite a = bouton.Tag as Activite;

            if (a != null)
            {
                Frame.Navigate(typeof(ModifierActivitePage), a);
            }
        }
    }
}

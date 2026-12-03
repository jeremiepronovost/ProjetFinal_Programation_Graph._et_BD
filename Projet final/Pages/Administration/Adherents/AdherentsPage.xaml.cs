
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using AdherentModele = Projet_final.Models.Adherent;
using Projet_final.Singletons;
using Projet_final.Pages.Public;

using System;
using System.Collections.ObjectModel;

namespace Projet_final.Pages.Administration.Adherents
{
    public sealed partial class AdherentsPage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        private ObservableCollection<AdherentModele> adherentsAffiches =
            new ObservableCollection<AdherentModele>();

        public ObservableCollection<AdherentModele> AdherentsAffiches
            => adherentsAffiches;


        public AdherentsPage()
        {
            this.InitializeComponent();
        }


        // CHARGEMENT DE LA PAGE

        private async void pageAdherents_Loaded(
            object sender, RoutedEventArgs e)
        {
            // Seul un administrateur peut accéder à cette page.

            //if (!session.EstAdministrateur)
            //{
            //    Frame.Navigate(typeof(CataloguePage));
            //    return;
            //}

            try
            {
                gestionBD.chargerListeAdherents();

                afficherAdherents(txtRecherche.Text);
            }
            catch (Exception ex)
            {
                ContentDialog dialogue = new ContentDialog();

                dialogue.Title = "Erreur";

                dialogue.Content =
                    "Impossible de charger les adhérents.\n" + ex.Message;

                dialogue.CloseButtonText = "Fermer";
                dialogue.XamlRoot = this.XamlRoot;

                await dialogue.ShowAsync();
            }
        }


        // AFFICHAGE ET FILTRAGE DES ADHERENTS

        private void afficherAdherents(string recherche)
        {
            adherentsAffiches.Clear();

            recherche = recherche.Trim().ToLower();

            foreach (AdherentModele adherent in gestionBD.listeAdherents)
            {
                string nomComplet =
                    adherent.Prenom + " " + adherent.Nom;

                if (nomComplet.ToLower().Contains(recherche) ||
                    adherent.Numero_Adherent.ToLower().Contains(recherche))
                {
                    adherentsAffiches.Add(adherent);
                }
            }

            tbNombreAdherents.Text =
                adherentsAffiches.Count + " adhérent(s)";

            if (adherentsAffiches.Count == 0)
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
            if (tbAucunResultat == null || tbNombreAdherents == null)
            {
                return;
            }

            afficherAdherents(txtRecherche.Text);
        }


        // AJOUT D'UN ADHERENT

        private void btnAjouter_Click(
            object sender, RoutedEventArgs e)
        {
            if (session.EstAdministrateur)
            {
                Frame.Navigate(typeof(NouveauAdherentPage));
            }
        }


        // DETAILS D'UN ADHERENT

        private void btnDetails_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                return;
            }

            Button bouton = sender as Button;

            AdherentModele adherent = bouton.Tag as AdherentModele;

            if (adherent != null)
            {
                Frame.Navigate(typeof(DetailsAdherentPage), adherent);
            }
        }


        // MODIFICATION D'UN ADHERENT

        private void btnModifier_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                return;
            }

            Button bouton = sender as Button;

            AdherentModele adherent = bouton.Tag as AdherentModele;

            if (adherent != null)
            {
                Frame.Navigate(typeof(ModifierAdherentPage), adherent);
            }
        }
    }
}

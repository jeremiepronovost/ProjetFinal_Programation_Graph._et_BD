
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Projet_final.Singletons;
using System;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Projet_final.Pages.Public
{
    public sealed partial class CataloguePage : Page
    {
        

        // CONSTRUCTEUR

        public CataloguePage()
        {
            this.InitializeComponent();

            GestionBD.GetInstance().chargerListeActivites();
            gvActivites.ItemsSource = GestionBD.GetInstance().listeActivites;
        }

        private void btnVoirSeances_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            int idActivite = (int)button.Tag;
            GestionBD.GetInstance().chargerListeSeancesActivite(idActivite);
            Frame.Navigate(typeof(DetailsActivitePage));
        }





        //// AFFICHAGE DES ACTIVITES

        //private void afficherActivites(string recherche)
        //{
        //    activitesAffichees.Clear();

        //    recherche = recherche.Trim().ToLower();

        //    // Recherche dans le nom et la catégorie de chaque activité.

        //    foreach (CarteActivite activite in activites)
        //    {
        //        if (activite.Nom.ToLower().Contains(recherche) ||
        //            activite.NomCategorie.ToLower().Contains(recherche))
        //        {
        //            activitesAffichees.Add(activite);
        //        }
        //    }


        //    // Affichage du message si aucun résultat n'est trouvé.

        //    if (activitesAffichees.Count == 0)
        //    {
        //        tbAucunResultat.Visibility = Visibility.Visible;
        //    }
        //    else
        //    {
        //        tbAucunResultat.Visibility = Visibility.Collapsed;
        //    }
        //}


        //// RECHERCHE D'UNE ACTIVITE

        //private void txtRecherche_TextChanged(
        //    object sender,
        //    TextChangedEventArgs e)
        //{
        //    // Vérification de l'initialisation des contrôles.

        //    if (gvActivites == null || tbAucunResultat == null)
        //    {
        //        return;
        //    }

        //    afficherActivites(txtRecherche.Text);
        //}


        //// CHARGEMENT DU GRIDVIEW

        //private void gvActivites_Loaded(
        //    object sender,
        //    RoutedEventArgs e)
        //{
        //    adapterLargeurCartes();
        //}


        //// REDIMENSIONNEMENT DU GRIDVIEW

        //private void gvActivites_SizeChanged(
        //    object sender,
        //    SizeChangedEventArgs e)
        //{
        //    adapterLargeurCartes();
        //}


        //// ADAPTATION DE LA LARGEUR DES CARTES PAR CHAT GPT

        //private void adapterLargeurCartes()
        //{
        //    // Récupération du panneau contenant les cartes du GridView.

        //    ItemsWrapGrid panneau =
        //        gvActivites.ItemsPanelRoot as ItemsWrapGrid;

        //    if (panneau == null)
        //    {
        //        return;
        //    }

        //    double largeurDisponible =
        //        gvActivites.ActualWidth - 16;

        //    if (largeurDisponible <= 0)
        //    {
        //        return;
        //    }

        //    int nombreColonnes;

        //    // Deux colonnes si la fenêtre est suffisamment large.
        //    // Sinon, les cartes sont affichées sur une seule colonne.

        //    if (largeurDisponible >= 520)
        //    {
        //        nombreColonnes = 2;
        //    }
        //    else
        //    {
        //        nombreColonnes = 1;
        //    }

        //    panneau.MaximumRowsOrColumns = nombreColonnes;

        //    panneau.ItemWidth =
        //        Math.Floor(largeurDisponible / nombreColonnes);
        //}


        //// AFFICHAGE DES SEANCES D'UNE ACTIVITE

        //private async void btnVoirSeances_Click(
        //    object sender,
        //    RoutedEventArgs e)
        //{
        //    Button bouton = sender as Button;

        //    if (bouton == null)
        //    {
        //        return;
        //    }

        //    // Récupération de l'activité associée au bouton.

        //    Activite activite =
        //        bouton.Tag as Activite;

        //    if (activite == null)
        //    {
        //        return;
        //    }


        //    // Dialogue temporaire.
        //    // Il sera remplacé par une navigation vers
        //    // la page de détails de l'activité.

        //    ContentDialog dialogue = new ContentDialog();

        //    dialogue.Title = activite.Nom;

        //    dialogue.Content =
        //        "Les séances de cette activité seront affichées ici.";

        //    dialogue.CloseButtonText = "Fermer";

        //    dialogue.XamlRoot = this.XamlRoot;

        //    await dialogue.ShowAsync();
        //}
    }


    

}
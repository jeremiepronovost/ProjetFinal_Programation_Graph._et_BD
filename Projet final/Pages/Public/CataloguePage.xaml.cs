
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

using System;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Projet_final.Pages.Public
{
    public sealed partial class CataloguePage : Page
    {
        // ATTRIBUTS

        private ObservableCollection<CarteActivite> activites =
            new ObservableCollection<CarteActivite>();

        private ObservableCollection<CarteActivite> activitesAffichees =
            new ObservableCollection<CarteActivite>();


        // PROPRIETES

        public ObservableCollection<CarteActivite> ActivitesAffichees
        {
            get
            {
                return activitesAffichees;
            }
        }


        // CONSTRUCTEUR

        public CataloguePage()
        {
            this.InitializeComponent();

            chargerActivites();

            afficherActivites("");
        }


        // CHARGEMENT DES ACTIVITES

        private void chargerActivites()
        {
            // Données fictives utilisées pour tester l'interface.
            // Elles seront remplacées par les données provenant de la BDD.

            activites.Add(new CarteActivite(
                1,
                "Escalade",
                "Escalade",
                75.00m,
                4.2,
                Symbol.Map
            ));

            activites.Add(new CarteActivite(
                2,
                "Raquette",
                "Raquette",
                45.00m,
                4.8,
                Symbol.MapPin
            ));

            activites.Add(new CarteActivite(
                3,
                "Tricot",
                "Tricot",
                30.00m,
                4.1,
                Symbol.Edit
            ));

            activites.Add(new CarteActivite(
                4,
                "Cirque",
                "Cirque",
                50.00m,
                4.4,
                Symbol.Favorite
            ));
        }


        // AFFICHAGE DES ACTIVITES

        private void afficherActivites(string recherche)
        {
            activitesAffichees.Clear();

            recherche = recherche.Trim().ToLower();

            // Recherche dans le nom et la catégorie de chaque activité.

            foreach (CarteActivite activite in activites)
            {
                if (activite.Nom.ToLower().Contains(recherche) ||
                    activite.NomCategorie.ToLower().Contains(recherche))
                {
                    activitesAffichees.Add(activite);
                }
            }


            // Affichage du message si aucun résultat n'est trouvé.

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
            object sender,
            TextChangedEventArgs e)
        {
            // Vérification de l'initialisation des contrôles.

            if (gvActivites == null || tbAucunResultat == null)
            {
                return;
            }

            afficherActivites(txtRecherche.Text);
        }


        // CHARGEMENT DU GRIDVIEW

        private void gvActivites_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            adapterLargeurCartes();
        }


        // REDIMENSIONNEMENT DU GRIDVIEW

        private void gvActivites_SizeChanged(
            object sender,
            SizeChangedEventArgs e)
        {
            adapterLargeurCartes();
        }


        // ADAPTATION DE LA LARGEUR DES CARTES PAR CHAT GPT

        private void adapterLargeurCartes()
        {
            // Récupération du panneau contenant les cartes du GridView.

            ItemsWrapGrid panneau =
                gvActivites.ItemsPanelRoot as ItemsWrapGrid;

            if (panneau == null)
            {
                return;
            }

            double largeurDisponible =
                gvActivites.ActualWidth - 16;

            if (largeurDisponible <= 0)
            {
                return;
            }

            int nombreColonnes;

            // Deux colonnes si la fenêtre est suffisamment large.
            // Sinon, les cartes sont affichées sur une seule colonne.

            if (largeurDisponible >= 520)
            {
                nombreColonnes = 2;
            }
            else
            {
                nombreColonnes = 1;
            }

            panneau.MaximumRowsOrColumns = nombreColonnes;

            panneau.ItemWidth =
                Math.Floor(largeurDisponible / nombreColonnes);
        }


        // AFFICHAGE DES SEANCES D'UNE ACTIVITE

        private async void btnVoirSeances_Click(
            object sender,
            RoutedEventArgs e)
        {
            Button bouton = sender as Button;

            if (bouton == null)
            {
                return;
            }

            // Récupération de l'activité associée au bouton.

            CarteActivite activite =
                bouton.Tag as CarteActivite;

            if (activite == null)
            {
                return;
            }


            // Dialogue temporaire.
            // Il sera remplacé par une navigation vers
            // la page de détails de l'activité.

            ContentDialog dialogue = new ContentDialog();

            dialogue.Title = activite.Nom;

            dialogue.Content =
                "Les séances de cette activité seront affichées ici.";

            dialogue.CloseButtonText = "Fermer";

            dialogue.XamlRoot = this.XamlRoot;

            await dialogue.ShowAsync();
        }
    }


    // CLASSE TEMPORAIRE POUR L'AFFICHAGE DU CATALOGUE
    // Elle sera adaptée lors de l'intégration de la base de données.

    public class CarteActivite
    {
        public int IdActivite { get; set; }
        public string Nom { get; set; }
        public string NomCategorie { get; set; }
        public decimal PrixVente { get; set; }
        public double MoyenneNotes { get; set; }
        public Symbol Icone { get; set; }

        public CarteActivite(int idActivite, string nom,
            string nomCategorie, decimal prixVente,
            double moyenneNotes, Symbol icone)
        {
            IdActivite = idActivite;
            Nom = nom;
            NomCategorie = nomCategorie;
            PrixVente = prixVente;
            MoyenneNotes = moyenneNotes;
            Icone = icone;
        }

        // Méthode générée par ChatGPT.
        // Formatage du prix en dollars canadiens.
        public string PrixAffiche
        {
            get
            {
                return PrixVente.ToString("C2",
                    CultureInfo.GetCultureInfo("fr-CA"));
            }
        }

        // Méthode générée par ChatGPT.
        // Formatage de la note sur 5.
        public string NoteAffichee
        {
            get
            {
                return MoyenneNotes.ToString("0.0",
                    CultureInfo.GetCultureInfo("fr-CA")) + "/5";
            }
        }
    }
}
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Projet_final.Models;
using Projet_final.Singletons;
using Projet_final.Pages.Public;
using Projet_final.Pages.Administration.Activites;
using System;
using System.Text.RegularExpressions;

namespace Projet_final.Pages.Administration.Seances
{
    public sealed partial class NouvelleSeancePage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        private Activite activite;

        private DateTime dateSeance;
        private TimeOnly heureDebut;
        private TimeOnly heureFin;
        private int placesMax;


        public NouvelleSeancePage()
        {
            this.InitializeComponent();
            dpDateSeance.MinYear = DateTime.Today;
        }


        // RECUPERATION DE L'ACTIVITE SELECTIONNEE

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            activite = e.Parameter as Activite;
        }


        // CHARGEMENT DE LA PAGE

        private void pageNouvelleSeance_Loaded(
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

            txtNomActivite.Text = activite.NomActivite;
        }


        // EFFACEMENT DES MESSAGES D'ERREUR

        private void viderErreurs()
        {
            tbErreurDateSeance.Text = "";
            tbErreurHeureDebut.Text = "";
            tbErreurHeureFin.Text = "";
            tbErreurPlacesMax.Text = "";
        }


        // VALIDATION DU FORMULAIRE

        private bool validerChamps()
        {
            viderErreurs();

            bool valide = true;

            // DATE
            if (dpDateSeance.Date == null)
            {
                tbErreurDateSeance.Text = "Veuillez entrer la date de la séance.";
                valide = false;
            }
            else if (dpDateSeance.SelectedDate.Value.Date < DateTime.Today)
            {
                tbErreurDateSeance.Text = "La date de la séance ne peut pas être dans le passé.";
                valide = false;
            }
            else
            {
                dateSeance = dpDateSeance.SelectedDate.Value.Date;
            }

            // HEURE DE DÉBUT
            if (tpHeureDebut.SelectedTime == null)
            {
                tbErreurHeureDebut.Text = "Veuillez entrer l'heure de début.";
                valide = false;
            }
            else
            {
                heureDebut = TimeOnly.FromTimeSpan(tpHeureDebut.SelectedTime.Value);
            }

            // HEURE DE FIN
            if (tpHeureFin.SelectedTime == null)
            {
                tbErreurHeureFin.Text = "Veuillez entrer l'heure de fin.";
                valide = false;
            }
            else
            {
                heureFin = TimeOnly.FromTimeSpan(tpHeureFin.SelectedTime.Value);
            }

            // COMPARAISON (seulement si les deux sont valides)
            if (tpHeureDebut.SelectedTime != null && tpHeureFin.SelectedTime != null)
            {
                if (heureFin <= heureDebut)
                {
                    tbErreurHeureFin.Text = "L'heure de fin doit être supérieure à l'heure de début.";
                    valide = false;
                }
            }

            // PLACES MAX
            if (txtPlacesMax.Text.Trim() == "")
            {
                tbErreurPlacesMax.Text = "Veuillez entrer le nombre maximal de places.";
                valide = false;
            }
            else if (!int.TryParse(txtPlacesMax.Text.Trim(), out placesMax))
            {
                tbErreurPlacesMax.Text = "Veuillez entrer un nombre entier.";
                valide = false;
            }
            else if (placesMax <= 0)
            {
                tbErreurPlacesMax.Text = "Le nombre de places doit être supérieur à zéro.";
                valide = false;
            }

            return valide;
        }


        // AJOUT DE LA SEANCE

        private async void btnAjouter_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur || activite == null)
            {
                return;
            }

            if (!validerChamps())
            {
                return;
            }

            Seance s = new Seance
            {
                DateSeance = dateSeance,
                HeureDebut = heureDebut,
                HeureFin = heureFin,
                PlacesMax = placesMax,
                PlacesOccupees = 0,
                IdActivite = activite.IdActivite
            };

            ContentDialog dialogue = new ContentDialog();

            dialogue.XamlRoot = this.XamlRoot;
            dialogue.CloseButtonText = "Fermer";

            try
            {
                gestionBD.ajouterSeance(s);
            }
            catch (Exception ex)
            {
                dialogue.Title = "Erreur d'ajout";
                dialogue.Content = ex.Message;

                await dialogue.ShowAsync();

                return;
            }

            dialogue.Title = "Ajout réussi";
            dialogue.Content =
                "La séance a été ajoutée avec succès.";

            await dialogue.ShowAsync();

            // Retour aux détails de l'activité avec
            // rechargement de la liste des séances.

            Frame.Navigate(typeof(Projet_final.Pages.Administration.Activites.DetailsActivitePage), activite);
        }


        // ANNULATION

        private void btnAnnuler_Click(
            object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(Projet_final.Pages.Administration.Activites.DetailsActivitePage), activite);
        }


        // RETOUR A L'ACTIVITE

        private void btnRetour_Click(
            object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(Projet_final.Pages.Administration.Activites.DetailsActivitePage), activite);
        }
    }
}
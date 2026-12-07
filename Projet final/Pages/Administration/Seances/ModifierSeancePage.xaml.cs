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
    public sealed partial class ModifierSeancePage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        private Seance seanceAModifier;

        private DateTime dateSeance;
        private TimeOnly heureDebut;
        private TimeOnly heureFin;
        private int placesMax;


        public ModifierSeancePage()
        {
            this.InitializeComponent();
        }


        // RECUPERATION DE LA SEANCE SELECTIONNEE

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            seanceAModifier = e.Parameter as Seance;
        }


        // CHARGEMENT DE LA PAGE

        private void pageModifierSeance_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                Frame.Navigate(typeof(CataloguePage));
                return;
            }

            if (seanceAModifier == null)
            {
                retournerAuxSeances();
                return;
            }

            remplirChamps();
        }


        // PRE-REMPLISSAGE DU FORMULAIRE

        private void remplirChamps()
        {
            txtIdSeance.Text =
                seanceAModifier.IdSeance.ToString();

            txtIdActivite.Text =
                seanceAModifier.IdActivite.ToString();

            txtDateSeance.Text =
                seanceAModifier.DateSeance.ToString("yyyy-MM-dd");

            txtHeureDebut.Text =
                seanceAModifier.HeureDebut.ToString("HH:mm");

            txtHeureFin.Text =
                seanceAModifier.HeureFin.ToString("HH:mm");

            txtPlacesMax.Text =
                seanceAModifier.PlacesMax.ToString();

            txtPlacesOccupees.Text =
                seanceAModifier.PlacesOccupees.ToString();

            afficherOccupation();
        }


        // AFFICHAGE DU NOMBRE DE PLACES

        private void afficherOccupation()
        {
            tbOccupation.Text =
                seanceAModifier.PlacesOccupees + " / " +
                seanceAModifier.PlacesMax;

            tbPlacesDisponibles.Text =
                (seanceAModifier.PlacesMax -
                seanceAModifier.PlacesOccupees) +
                " place(s) disponible(s)";

            if (seanceAModifier.PlacesMax > 0)
            {
                pbOccupation.Value =
                    (double)seanceAModifier.PlacesOccupees /
                    seanceAModifier.PlacesMax * 100;
            }
            else
            {
                pbOccupation.Value = 0;
            }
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


            // DATE DE LA SEANCE

            if (txtDateSeance.Text.Trim() == "")
            {
                tbErreurDateSeance.Text =
                    "Veuillez entrer la date de la séance.";

                valide = false;
            }
            else if (!Regex.IsMatch(txtDateSeance.Text.Trim(),
                @"^\d{4}-\d{2}-\d{2}$"))
            {
                tbErreurDateSeance.Text =
                    "Format obligatoire : AAAA-MM-JJ.";

                valide = false;
            }
            else if (!DateTime.TryParse(
                txtDateSeance.Text.Trim(), out dateSeance))
            {
                tbErreurDateSeance.Text =
                    "La date de la séance est invalide.";

                valide = false;
            }


            // HEURE DE DEBUT

            if (txtHeureDebut.Text.Trim() == "")
            {
                tbErreurHeureDebut.Text =
                    "Veuillez entrer l'heure de début.";

                valide = false;
            }
            else if (!Regex.IsMatch(txtHeureDebut.Text.Trim(),
                @"^([01]\d|2[0-3]):[0-5]\d$"))
            {
                tbErreurHeureDebut.Text =
                    "Format obligatoire : HH:mm.";

                valide = false;
            }
            else if (!TimeOnly.TryParse(
                txtHeureDebut.Text.Trim(), out heureDebut))
            {
                tbErreurHeureDebut.Text =
                    "L'heure de début est invalide.";

                valide = false;
            }


            // HEURE DE FIN

            if (txtHeureFin.Text.Trim() == "")
            {
                tbErreurHeureFin.Text =
                    "Veuillez entrer l'heure de fin.";

                valide = false;
            }
            else if (!Regex.IsMatch(txtHeureFin.Text.Trim(),
                @"^([01]\d|2[0-3]):[0-5]\d$"))
            {
                tbErreurHeureFin.Text =
                    "Format obligatoire : HH:mm.";

                valide = false;
            }
            else if (!TimeOnly.TryParse(
                txtHeureFin.Text.Trim(), out heureFin))
            {
                tbErreurHeureFin.Text =
                    "L'heure de fin est invalide.";

                valide = false;
            }


            // COMPARAISON DES HEURES

            if (tbErreurHeureDebut.Text == "" &&
                tbErreurHeureFin.Text == "")
            {
                if (heureFin <= heureDebut)
                {
                    tbErreurHeureFin.Text =
                        "L'heure de fin doit être supérieure " +
                        "à l'heure de début.";

                    valide = false;
                }
            }


            // NOMBRE MAXIMAL DE PLACES

            if (txtPlacesMax.Text.Trim() == "")
            {
                tbErreurPlacesMax.Text =
                    "Veuillez entrer le nombre maximal de places.";

                valide = false;
            }
            else if (!int.TryParse(
                txtPlacesMax.Text.Trim(), out placesMax))
            {
                tbErreurPlacesMax.Text =
                    "Veuillez entrer un nombre entier.";

                valide = false;
            }
            else if (placesMax <= 0)
            {
                tbErreurPlacesMax.Text =
                    "Le nombre de places doit être supérieur à zéro.";

                valide = false;
            }
            else if (placesMax < seanceAModifier.PlacesOccupees)
            {
                tbErreurPlacesMax.Text =
                    "La capacité ne peut pas être inférieure à " +
                    seanceAModifier.PlacesOccupees +
                    " place(s) déjà occupée(s).";

                valide = false;
            }

            return valide;
        }


        // MODIFICATION DE LA SEANCE

        private async void btnModifier_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur || seanceAModifier == null)
            {
                return;
            }

            if (!validerChamps())
            {
                return;
            }

            Seance s = new Seance
            {
                IdSeance = seanceAModifier.IdSeance,

                DateSeance = dateSeance,

                HeureDebut = heureDebut,

                HeureFin = heureFin,

                PlacesMax = placesMax,

                PlacesOccupees = seanceAModifier.PlacesOccupees,

                IdActivite = seanceAModifier.IdActivite
            };

            ContentDialog dialogue = new ContentDialog();

            dialogue.XamlRoot = this.XamlRoot;
            dialogue.CloseButtonText = "Fermer";

            try
            {
                gestionBD.modifierSeance(s);
            }
            catch (Exception ex)
            {
                dialogue.Title = "Erreur de modification";
                dialogue.Content = ex.Message;

                await dialogue.ShowAsync();

                return;
            }

            dialogue.Title = "Modification réussie";

            dialogue.Content =
                "La séance a été modifiée avec succès.";

            await dialogue.ShowAsync();

            retournerAuxSeances();
        }


        // RETOUR A LA PAGE PRECEDENTE POUR EVITER LE MEME PROBLEME QUE DETAIL ACTIVITE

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


        // ANNULATION

        private void btnAnnuler_Click(
            object sender, RoutedEventArgs e)
        {
            retournerAuxSeances();
        }


        // RETOUR AUX SEANCES

        private void btnRetour_Click(
            object sender, RoutedEventArgs e)
        {
            retournerAuxSeances();
        }
    }
}
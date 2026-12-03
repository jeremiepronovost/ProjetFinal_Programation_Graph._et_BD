using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Projet_final.Models;
using AdherentModele = Projet_final.Models.Adherent;

using Projet_final.Pages.Public;
using Projet_final.Singletons;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Projet_final.Pages.Administration.Adherents
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class DetailsAdherentPage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();

        private AdherentModele adherent;

        private ObservableCollection<DetailInscription> inscriptionsAffichees =
            new ObservableCollection<DetailInscription>();

        public ObservableCollection<DetailInscription> InscriptionsAffichees
            => inscriptionsAffichees;


        public DetailsAdherentPage()
        {
            this.InitializeComponent();
        }


        // RECUPERATION DE L'ADHERENT SELECTIONNE

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            adherent = e.Parameter as AdherentModele;
        }


        // CHARGEMENT DE LA PAGE

        private async void pageDetailsAdherent_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur)
            {
                Frame.Navigate(typeof(CataloguePage));
                return;
            }

            if (adherent == null)
            {
                Frame.Navigate(typeof(AdherentsPage));
                return;
            }

            afficherInformations();

            try
            {
                chargerInscriptions();
            }
            catch (Exception ex)
            {
                ContentDialog dialogue = new ContentDialog();

                dialogue.Title = "Erreur";
                dialogue.Content =
                    "Impossible de charger les inscriptions.\n" + ex.Message;

                dialogue.CloseButtonText = "Fermer";
                dialogue.XamlRoot = this.XamlRoot;

                await dialogue.ShowAsync();
            }
        }


        // AFFICHAGE DES INFORMATIONS PERSONNELLES

        private void afficherInformations()
        {
            tbNomComplet.Text = adherent.Prenom + " " + adherent.Nom;

            tbNumeroAdherent.Text = adherent.Numero_Adherent;

            tbNom.Text = adherent.Nom;

            tbPrenom.Text = adherent.Prenom;

            tbAdresse.Text = adherent.Adresse;

            tbDateNaissance.Text =
                adherent.Date_Naissance.ToString("yyyy-MM-dd");

            tbAge.Text = adherent.Age + " ans";
        }


        // CHARGEMENT DES INSCRIPTIONS

        private void chargerInscriptions()
        {
            inscriptionsAffichees.Clear();

            ObservableCollection<DetailInscription> inscriptions =
                gestionBD.rechercherInscriptionsAdherent(
                    adherent.Numero_Adherent);

            foreach (DetailInscription inscription in inscriptions)
            {
                inscriptionsAffichees.Add(inscription);
            }

            tbNombreInscriptions.Text =
                inscriptionsAffichees.Count + " inscription(s)";

            if (inscriptionsAffichees.Count == 0)
            {
                tbAucuneInscription.Visibility = Visibility.Visible;
            }
            else
            {
                tbAucuneInscription.Visibility = Visibility.Collapsed;
            }
        }


        // RETOUR A LA LISTE

        private void btnRetour_Click(
            object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AdherentsPage));
        }

        // SUPPRESSION DE L'ADHERENT
        private async void btnSupprimer_Click(
            object sender, RoutedEventArgs e)
        {
            if (!session.EstAdministrateur || adherent == null)
            {
                return;
            }

            ContentDialog confirmation = new ContentDialog();

            confirmation.Title = "Confirmation de suppression";

            confirmation.Content = "Voulez-vous vraiment supprimer " +
                adherent.Prenom + " " + adherent.Nom +
                " ?\n\nToutes ses inscriptions seront également supprimées.";

            confirmation.PrimaryButtonText = "Supprimer";
            confirmation.CloseButtonText = "Annuler";
            confirmation.DefaultButton = ContentDialogButton.Close;
            confirmation.XamlRoot = this.XamlRoot;

            ContentDialogResult resultat = await confirmation.ShowAsync();

            if (resultat != ContentDialogResult.Primary)
            {
                return;
            }

            ContentDialog dialogue = new ContentDialog();

            dialogue.XamlRoot = this.XamlRoot;
            dialogue.CloseButtonText = "Fermer";

            try
            {
                gestionBD.supprimerAdherent(adherent.Numero_Adherent);
            }
            catch (Exception ex)
            {
                dialogue.Title = "Erreur de suppression";
                dialogue.Content = ex.Message;

                await dialogue.ShowAsync();

                return;
            }

            dialogue.Title = "Suppression réussie";
            dialogue.Content = "L'adhérent a été supprimé avec succès.";

            await dialogue.ShowAsync();

            Frame.Navigate(typeof(AdherentsPage));
        }
    }
}

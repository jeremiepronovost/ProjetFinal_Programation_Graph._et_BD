using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Projet_final.Models;
using Projet_final.Pages.Public;
using Projet_final.Singletons;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Projet_final.Pages.Administration.Exportation;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class ExportationPage : Page
{
    private GestionBD gestionBD = GestionBD.GetInstance();
    private GestionSession session = GestionSession.getInstance();

    public ExportationPage()
    {
        this.InitializeComponent();
    }


    // CHARGEMENT DE LA PAGE

    private void pageExportation_Loaded(object sender, RoutedEventArgs e)
    {
        if (!session.EstAdministrateur)
        {
            Frame.Navigate(typeof(CataloguePage));
        }
    }


    // EXPORTATION DES ADHERENTS

    private async void btnExporterAdherents_Click(
        object sender, RoutedEventArgs e)
    {
        if (!session.EstAdministrateur)
            return;

        try
        {
            // Récupérer les adhérents depuis la base de données.

            gestionBD.chargerListeAdherents();


            // Préparer les lignes du fichier CSV.

            List<string> lignes = new List<string>();

            lignes.Add("Numéro adhérent;Nom;Prénom;Adresse;Date de naissance;Âge");

            foreach (Projet_final.Models.Adherent a in gestionBD.listeAdherents)
            {
                string ligne =
                    formaterChampCSV(a.Numero_Adherent) + ";" +
                    formaterChampCSV(a.Nom) + ";" +
                    formaterChampCSV(a.Prenom) + ";" +
                    formaterChampCSV(a.Adresse) + ";" +
                    a.Date_Naissance.ToString("yyyy-MM-dd") + ";" +
                    a.Age;

                lignes.Add(ligne);
            }


            // Sélectionner l'emplacement du fichier.

            var picker = new Windows.Storage.Pickers.FileSavePicker();

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(
                GestionSession.FenetrePrincipale);

            WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);

            picker.SuggestedFileName = "Liste_adherents";

            picker.FileTypeChoices.Add(
                "Fichier CSV", new List<string>() { ".csv" });


            // Créer le fichier.

            Windows.Storage.StorageFile monFichier =
                await picker.PickSaveFileAsync();


            // Écrire les lignes dans le fichier.

            if (monFichier != null)
            {
                await Windows.Storage.FileIO.WriteLinesAsync(
                    monFichier,
                    lignes,
                    Windows.Storage.Streams.UnicodeEncoding.Utf8);

                await afficherMessage(
                    "Exportation réussie",
                    "La liste des adhérents a été exportée avec succès.");
            }
        }
        catch (Exception ex)
        {
            await afficherMessage(
                "Erreur d'exportation",
                ex.Message);
        }
    }


    // EXPORTATION DES ACTIVITES

    private async void btnExporterActivites_Click(
        object sender, RoutedEventArgs e)
    {
        if (!session.EstAdministrateur)
            return;

        try
        {
            // Récupérer les activités depuis la base de données.

            gestionBD.chargerListeActivites();


            // Préparer les lignes du fichier CSV.

            List<string> lignes = new List<string>();

            lignes.Add("Identifiant;Nom activité;Coût organisation;" +
                       "Prix de vente;Identifiant catégorie;Catégorie;URL image");

            foreach (Activite a in gestionBD.listeActivites)
            {
                string ligne =
                    a.IdActivite + ";" +
                    formaterChampCSV(a.NomActivite) + ";" +
                    a.CoutOrganisation.ToString("0.00") + ";" +
                    a.PrixVente.ToString("0.00") + ";" +
                    a.IdCategorie + ";" +
                    formaterChampCSV(a.NomCategorie) + ";" +
                    formaterChampCSV(a.UrlImgActivite);

                lignes.Add(ligne);
            }


            // Sélectionner l'emplacement du fichier.

            var picker = new Windows.Storage.Pickers.FileSavePicker();

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(
                GestionSession.FenetrePrincipale);

            WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);

            picker.SuggestedFileName = "Liste_activites";

            picker.FileTypeChoices.Add(
                "Fichier CSV", new List<string>() { ".csv" });


            // Créer le fichier.

            Windows.Storage.StorageFile monFichier =
                await picker.PickSaveFileAsync();


            // Écrire les lignes dans le fichier.

            if (monFichier != null)
            {
                await Windows.Storage.FileIO.WriteLinesAsync(
                    monFichier,
                    lignes,
                    Windows.Storage.Streams.UnicodeEncoding.Utf8);

                await afficherMessage(
                    "Exportation réussie",
                    "La liste des activités a été exportée avec succès.");
            }
        }
        catch (Exception ex)
        {
            await afficherMessage(
                "Erreur d'exportation",
                ex.Message);
        }
    }


    // FORMATER LES CHAMPS DU FICHIER CSV

    private string formaterChampCSV(string valeur)
    {
        // Méthode ajoutée par ChatGPT pour protéger
        // les guillemets et les séparateurs dans le fichier CSV.

        if (valeur == null)
        {
            return "";
        }

        return "\"" + valeur.Replace("\"", "\"\"") + "\"";
    }


    // AFFICHAGE D'UN MESSAGE

    private async Task afficherMessage(string titre, string message)
    {
        ContentDialog dialogue = new ContentDialog();

        dialogue.Title = titre;
        dialogue.Content = message;
        dialogue.CloseButtonText = "Fermer";
        dialogue.XamlRoot = this.XamlRoot;

        await dialogue.ShowAsync();
    }
}

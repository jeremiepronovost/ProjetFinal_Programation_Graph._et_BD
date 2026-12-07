using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MySqlX.XDevAPI;
using Projet_final.Models;
using Projet_final.Singletons;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using AdherentModele = Projet_final.Models.Adherent;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Projet_final.Pages.Public
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    /// 
    internal class SeanceVue
    {
        public Seance Seance { get; set; }
        public bool EstInscrit { get; set; }
        public bool EstConnecte { get; set; }

        public bool EstComplet => Seance.PlacesDisponibles <= 0;

        public Visibility VisibleInscription =>
            EstConnecte && !EstInscrit && !EstComplet ? Visibility.Visible : Visibility.Collapsed;

        public Visibility VisibleDesinscription =>
            EstConnecte && EstInscrit ? Visibility.Visible : Visibility.Collapsed;

        public Visibility VisibleComplet =>
            EstConnecte && !EstInscrit && EstComplet ? Visibility.Visible : Visibility.Collapsed;

        public Visibility VisibleNonConnecte =>
            EstConnecte ? Visibility.Collapsed : Visibility.Visible;
    }



    public sealed partial class DetailsActivitePage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();
        public DetailsActivitePage()
        {
            InitializeComponent();
            chargerSeances();

        }

        private void chargerSeances()
        {
            AdherentModele adherent = session.AdherentConnecte;
            List<SeanceVue> liste = new List<SeanceVue>();

            foreach (Seance seance in gestionBD.listeSeances)
            {
                liste.Add(new SeanceVue
                {
                    Seance = seance,
                    EstConnecte = adherent != null,
                    EstInscrit = adherent != null &&
                        gestionBD.EstInscrit(adherent.Numero_Adherent, seance.IdSeance) 
                });
            }

            LvListeDeSeance.ItemsSource = liste;
        }



private void Button_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(CataloguePage));
        }


        private void btnInscription_Click(object sender, RoutedEventArgs e)
        {
            SeanceVue vue = (sender as FrameworkElement).DataContext as SeanceVue;
            AdherentModele adherent = session.AdherentConnecte;

            if (vue == null || adherent == null)
                return;

            if (vue.Seance.PlacesDisponibles <= 0)
                return;

            gestionBD.AjouterInscription(adherent, vue.Seance.IdSeance);

            gestionBD.chargerListeSeancesActivite(vue.Seance.IdActivite);
            chargerSeances();
        }

        private void btnDesinscription_Click(object sender, RoutedEventArgs e)
        {
            SeanceVue vue = (sender as FrameworkElement).DataContext as SeanceVue;
            AdherentModele adherent = session.AdherentConnecte;

            if (vue == null || adherent == null)
                return;

            gestionBD.SupprimerInscription(adherent, vue.Seance.IdSeance);

            gestionBD.chargerListeSeancesActivite(vue.Seance.IdActivite);
            chargerSeances();
        }
    }
}

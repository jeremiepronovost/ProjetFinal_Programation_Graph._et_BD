using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MySqlX.XDevAPI;
using Projet_final.Models;
using Projet_final.Pages.Public;
using Projet_final.Singletons;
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

namespace Projet_final.Pages.Adherent
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MesInscriptionsPage : Page
    {
        private GestionBD gestionBD = GestionBD.GetInstance();
        private GestionSession session = GestionSession.getInstance();
        public MesInscriptionsPage()
        {
            InitializeComponent();
            GestionBD.GetInstance().chargerListeInscriptionsAdherent(GestionSession.getInstance().AdherentConnecte.Numero_Adherent);
            LvListeDeSeance.ItemsSource = GestionBD.GetInstance().listeInscriptionsSeancesAdherent;
        }
        
        private void btnDesinscription_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;
            int idSeance = (int)bouton.Tag;
            AdherentModele adherentConnecte = GestionSession.getInstance().AdherentConnecte;
            gestionBD.SupprimerInscription(adherentConnecte, idSeance);
            GestionBD.GetInstance().chargerListeInscriptionsAdherent(GestionSession.getInstance().AdherentConnecte.Numero_Adherent);
            LvListeDeSeance.ItemsSource = GestionBD.GetInstance().listeInscriptionsSeancesAdherent;
        }

        private  void RatingSeance_ValueChanged(RatingControl sender, object args)
        {
            // Ignore l'événement déclenché au chargement de la liste
            if (sender.DataContext is not SeanceActivite seance) return;
            if (sender.Value == seance.NoteAppreciation) return;

            int idSeance = (int)sender.Tag;
            int note = (int)sender.Value;   // -1 si la note est effacée
            AdherentModele adherentConnecte = GestionSession.getInstance().AdherentConnecte;

            gestionBD.NouvelleNoteInscription(adherentConnecte, idSeance, note);

            seance.NoteAppreciation = sender.Value;
        }
    }
}

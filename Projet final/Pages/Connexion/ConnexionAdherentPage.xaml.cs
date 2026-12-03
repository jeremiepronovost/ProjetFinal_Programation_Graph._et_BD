using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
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

namespace Projet_final.Pages.Connexion
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    /// 
    
    public sealed partial class ConnexionAdherentPage : Page
    {
        private GestionSession session = GestionSession.getInstance();
        public ConnexionAdherentPage()
        {
            InitializeComponent();
        }

        private void btnConnexionAdherent_Click(object sender, RoutedEventArgs e)
        {
            try { 
            string numeroAdherent = txtNumeroAdherent.Text;

            if (session.connecterAdherent(numeroAdherent))
            {
                txbMessage.Text = "Connexion réussie ! Bienvenue " + session.AdherentConnecte.Prenom + " " + session.AdherentConnecte.Nom;
                txbMessage.Foreground = new SolidColorBrush(Colors.Green);
                    btnConnexionAdherent.Visibility = Visibility.Collapsed;
            }
            else
            {
                txbMessage.Text = "Numéro d'adhérent introuvable.";
                txbMessage.Foreground = new SolidColorBrush(Colors.Red);
                }
            }
            catch (Exception ex)
            {
                txbMessage.Text = "Erreur lors de la connexion : " + ex.Message;
                txbMessage.Foreground = new SolidColorBrush(Colors.Red);

            }

        }

        private void btnRetour_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(CataloguePage));

        }
    }
}

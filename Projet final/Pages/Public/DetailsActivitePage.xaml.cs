using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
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

namespace Projet_final.Pages.Public
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class DetailsActivitePage : Page
    {
        public DetailsActivitePage()
        {
            InitializeComponent();
            LvListeDeSeance.ItemsSource = GestionBD.GetInstance().listeSeances;

        }

        public bool EstConnecte => GestionSession.getInstance().AdherentConnecte != null;

        public Visibility VisibleSiConnecte => EstConnecte ? Visibility.Visible : Visibility.Collapsed;
        public Visibility VisibleSiNonConnecte => EstConnecte ? Visibility.Collapsed : Visibility.Visible;

        private void btnInscription_Click(object sender, RoutedEventArgs e)
        {

        }

        

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(CataloguePage));
        }

        private void btnDesinscription_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}

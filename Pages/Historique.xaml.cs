using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace STOCK_EO.Pages
{
    /// <summary>
    /// Interaction logic for Historique.xaml
    /// </summary>
    public partial class Historique : Page
    {
        private ObservableCollection<Article> Historique_entre = ProduitService.Historique_Entre;
        private ObservableCollection<Article> Historique_sortie = ProduitService.Historique_Sortie;

        public Historique()
        {
            InitializeComponent();
            Liste_Entre.ItemsSource = null;
            Liste_Entre.ItemsSource = Historique_entre;

            Liste_sortie.ItemsSource = null;
            Liste_sortie.ItemsSource = Historique_sortie;

            //HISTORIQUE ENTRE
            if (Historique_entre.Count == 0)
            {
                Liste_Entre.Visibility = Visibility.Collapsed;
                alerteVide1.Visibility = Visibility.Visible;
            }
            else
            {
                Liste_Entre.Visibility = Visibility.Visible;
            }

            //HISTORIQUE SORTIE
            if (Historique_sortie.Count==0)
            {
                Liste_sortie.Visibility = Visibility.Collapsed;
                alerteVide.Visibility = Visibility.Visible;
            }
            else
            {
                Liste_sortie.Visibility = Visibility.Visible;
            }
        }
    }
}

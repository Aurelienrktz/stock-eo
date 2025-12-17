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

namespace STOCK_EO.Pages.Formulaire
{
    /// <summary>
    /// Interaction logic for Entré.xaml
    /// </summary>
    public partial class Entré : Page
    {
        public Entré()
        {
            InitializeComponent();
            Form_Entre.Navigate(new STOCK_EO.Pages.Formulaire.Nouveau());

            btn_nv.Background = new SolidColorBrush(Color.FromRgb(90, 90, 213)); // bleu clair
                                                                                 // désactive
            btn_existant.Background = new SolidColorBrush(Color.FromRgb(58, 58, 90));
        }

        private void Click_nv(object sender, RoutedEventArgs e)
        {
            var pageEnfant = new Nouveau();
            Form_Entre.Navigate(pageEnfant);

            btn_nv.Background = new SolidColorBrush(Color.FromRgb(90, 90, 213)); // bleu clair
                                                                                 // désactive
            btn_existant.Background = new SolidColorBrush(Color.FromRgb(58, 58, 90));
        }

        private void Click_existant(object sender, RoutedEventArgs e)
        {
            Form_Entre.Navigate(new STOCK_EO.Pages.Formulaire.Existant());
            btn_existant.Background = new SolidColorBrush(Color.FromRgb(90, 90, 213));
            // désactive
            btn_nv.Background = new SolidColorBrush(Color.FromRgb(58, 58, 90));

        }
    }
}

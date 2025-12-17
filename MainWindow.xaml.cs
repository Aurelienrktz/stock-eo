using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace STOCK_EO
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new STOCK_EO.Pages.Dashboard());
        }
        private void Btn1_Click(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new STOCK_EO.Pages.Dashboard());
        }
        private void Btn2_Click(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new STOCK_EO.Pages.Produit());
        }
        private void Btn3_Click(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new STOCK_EO.Pages.Historique());
        }
        private void Btn4_Click(object sender, MouseButtonEventArgs e)
        {
            MainFrame.Navigate(new STOCK_EO.Pages.Alerte());
        }

        //ANIMATION CHANGEMENT DE COULEUR HOVER
        private void animHover(object sender, MouseEventArgs e)
        {
            Dashboardbtn.Foreground = new SolidColorBrush(Color.FromRgb(68, 170, 255));
        }

        private void animHoverOut(object sender, MouseEventArgs e)
        {
            Dashboardbtn.Foreground = new SolidColorBrush(Color.FromRgb(255, 255, 255));
        }
    }
}


using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace STOCK_EO.Pages
{
    /// <summary>
    /// Interaction logic for Alerte.xaml
    /// </summary>
    public partial class Alerte : Page
    {
        private ObservableCollection<Article> ListeProduit = ProduitService.Produits;
        private ObservableCollection<Article> ListeAlerte =new ObservableCollection<Article>();
        private ObservableCollection<Article> ListeFiltrer = new ObservableCollection<Article>();

        public Alerte()
        {
            int inf10 = 0;
            int inf5 = 0;
            int vide = 0;
            InitializeComponent();

            foreach(Article prod in ListeProduit)
            {
                if (prod.Nombre <= 10)
                {
                    ListeAlerte.Add(prod);
                }
            }

            foreach (Article prod2 in ListeAlerte)
            {
                if (prod2.Nombre == 0)
                {
                    vide++;
                }
                else if (prod2.Nombre <= 5)
                {
                    inf5++;
                    inf10++;
                }
                else
                {
                    inf10++;
                }
            }
            affichevide.Text = vide.ToString();
            afficheinf5.Text = inf5.ToString();
            afficheinf10.Text = inf10.ToString();


            Liste_Alerte.ItemsSource = null;
            Liste_Alerte.ItemsSource = ListeAlerte;
            NbrAlerte.Text = ListeAlerte.Count <= 1 ? " " + ListeAlerte.Count + " Produit" : " " + ListeAlerte.Count + " Produits";

            if (ListeAlerte.Count == 0)
            {
                alerteVide1.Visibility = Visibility.Visible;
                Liste_Alerte.Visibility = Visibility.Collapsed;
            }
            else
            {
                alerteVide1.Visibility = Visibility.Collapsed;
                Liste_Alerte.Visibility = Visibility.Visible;
            }
        }

        private void VoirVide(object sender, RoutedEventArgs e)
        {
            ListeFiltrer.Clear();
            foreach(Article prod in ListeAlerte)
            {
                bool existe = false;
                if (prod.Nombre == 0)
                {
                    if (ListeFiltrer == null)
                    {
                        ListeFiltrer.Add(prod);
                    }
                    else
                    {
                        foreach (Article prod2 in ListeFiltrer)
                        {
                            if (prod.Nom == prod2.Nom)
                            {
                                existe = true;
                            }
                        }
                        if (!existe)
                        {
                            ListeFiltrer.Add(prod);

                        }
                    }
                }
            }

            if (ListeFiltrer.Count == 0)
            {
                alerteVide1.Visibility = Visibility.Visible;
                Liste_Alerte.Visibility = Visibility.Collapsed;
            }
            else
            {
                alerteVide1.Visibility = Visibility.Collapsed;
                Liste_Alerte.Visibility = Visibility.Visible;
            }
            Liste_Alerte.ItemsSource = null;
            Liste_Alerte.ItemsSource = ListeFiltrer;
        }

        private void VoirInf5(object sender, RoutedEventArgs e)
        {
            ListeFiltrer.Clear();
            foreach (Article prod in ListeAlerte)
            {
                bool existe = false;
                if (prod.Nombre <=5)
                {
                    if (ListeFiltrer == null)
                    {
                        ListeFiltrer.Add(prod);
                    }
                    else
                    {
                        foreach (Article prod2 in ListeFiltrer)
                        {
                            if (prod.Nom == prod2.Nom)
                            {
                                existe = true;
                            }
                        }
                        if (!existe)
                        {
                            ListeFiltrer.Add(prod);

                        }
                    }
                }
            }
            Liste_Alerte.ItemsSource = null;
            Liste_Alerte.ItemsSource = ListeFiltrer;
            if (ListeFiltrer.Count == 0)
            {
                alerteVide1.Visibility = Visibility.Visible;
                Liste_Alerte.Visibility = Visibility.Collapsed;
            }
            else
            {
                alerteVide1.Visibility = Visibility.Collapsed;
                Liste_Alerte.Visibility = Visibility.Visible;
            }
        }

        private void VoirInf10(object sender, RoutedEventArgs e)
        {
            ListeFiltrer.Clear();
            Liste_Alerte.ItemsSource = null;
            Liste_Alerte.ItemsSource = ListeFiltrer;
            bool existe = false;
            foreach (Article prod in ListeAlerte)
            {
                if (prod.Nombre <=10)
                {
                    if (ListeFiltrer == null)
                    {
                        ListeFiltrer.Add(prod);
                    }
                    else
                    {
                        foreach(Article prod2 in ListeFiltrer)
                        {
                            if (prod.Nom == prod2.Nom)
                            {
                                existe = true;
                            }
                        }
                        if (!existe)
                        {
                            ListeFiltrer.Add(prod);

                        }
                    }
                }
            }
            if (ListeFiltrer.Count == 0)
            {
                alerteVide1.Visibility = Visibility.Visible;
                Liste_Alerte.Visibility = Visibility.Collapsed;
            }
            else
            {
                alerteVide1.Visibility = Visibility.Collapsed;
                Liste_Alerte.Visibility = Visibility.Visible;
            }
        }

        private void Actualiser(object sender, RoutedEventArgs e)
        {
            Liste_Alerte.ItemsSource = null;
            Liste_Alerte.ItemsSource = ListeAlerte;
            if (ListeAlerte.Count == 0)
            {
                alerteVide1.Visibility = Visibility.Visible;
                Liste_Alerte.Visibility = Visibility.Collapsed;
            }
            else
            {
                alerteVide1.Visibility = Visibility.Collapsed;
                Liste_Alerte.Visibility = Visibility.Visible;
            }
        }
    }
}

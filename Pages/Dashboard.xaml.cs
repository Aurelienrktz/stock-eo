using System;
using System.Windows;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Globalization;

using LiveCharts;
using LiveCharts.Wpf;

namespace STOCK_EO.Pages
{
    /// <summary>
    /// Interaction logic for Dashboard.xaml
    /// </summary>
    public partial class Dashboard : Page
    {

        //GRAPHE
        public ChartValues<int> Ventes { get; set; }
        //Liste des variables
        private ObservableCollection<Article> ListeProduit= ProduitService.Produits;
        private ObservableCollection<Article> ListeFiltrer = new ObservableCollection<Article>();
        
        public Dashboard()
        {
            InitializeComponent();
            //GRAPHE
            int x = 60;
            Ventes = new ChartValues<int> { 45, 60, 75, 30, 90, 55, x };

            DataContext = this;

            int prixTotale = 0;
            int nombreTotale = 0;
            int alerte = 0;

            foreach (Article prod in ListeProduit)
            {
                if (prod.Nombre <= 10)
                {
                    alerte++;
                }
                //calcule totale
                prixTotale += prod.Nombre * prod.Prix;
                nombreTotale += prod.Nombre;

            }
            string valeurTotaleString = prixTotale.ToString("N0", CultureInfo.GetCultureInfo("fr-FR")).Replace(" ", ".");

            Nombre_Produit_Alerte.Text = alerte.ToString();
            ValeurTotale.Text = valeurTotaleString;
            NombreProduit.Text = nombreTotale.ToString();
            Liste_Produit.ItemsSource = null;
            Liste_Produit.ItemsSource = ListeProduit;

            if (ListeProduit.Count == 0)
            {
                Liste_Produit.Visibility = Visibility.Collapsed;
                alerteVide1.Visibility = Visibility.Visible;
            }
            else
            {
                Liste_Produit.Visibility = Visibility.Visible;
            }

            //GRAPHE
        }
    

        private void Filter(object sender, RoutedEventArgs e)
        {
            if (Calendrier.SelectedDates.Count > 0)
            {
                DateTime debut = Calendrier.SelectedDates[0];
                DateTime fin = Calendrier.SelectedDates[Calendrier.SelectedDates.Count - 1];
                //MessageBox.Show("debut : " + debut.ToShortDateString() + "\n Fin : " + fin.ToShortDateString());
                foreach(Article prod in ListeProduit)
                {
                    bool existe = false;
                    if(prod.Date_Ajout.Date>=debut && prod.Date_Ajout.Date <= fin)
                    {
                        if (ListeFiltrer != null)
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
                        else
                        {
                            ListeFiltrer.Add(prod);
                        }
                    }
                }

                    Liste_Produit.ItemsSource = null;
                    Liste_Produit.ItemsSource = ListeFiltrer;

                if (ListeFiltrer.Count == 0)
                {
                    alerteVide1.Visibility = Visibility.Visible;
                    Liste_Produit.Visibility = Visibility.Collapsed;
                }
                
            }
            
        }

        private void Annuler(object sender, RoutedEventArgs e)
        {
            Calendrier.SelectedDates.Clear();
            ListeFiltrer.Clear();
            Liste_Produit.ItemsSource = null;
            Liste_Produit.ItemsSource = ListeProduit;
            Liste_Produit.Visibility = Visibility.Visible;
            alerteVide1.Visibility = Visibility.Collapsed;
        }
    }
}

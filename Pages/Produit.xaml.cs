
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;


namespace STOCK_EO.Pages
{
    /// <summary>
    /// Interaction logic for Produit.xaml
    /// </summary>
    public partial class Produit : Page
    {
        private ObservableCollection<Article> ListeProduit = ProduitService.Produits;
        private ObservableCollection<Article> HistoriqueEntre = ProduitService.Historique_Entre;
        private ObservableCollection<Article> HistoriqueSortie = ProduitService.Historique_Sortie;


        public Produit()
        {
            InitializeComponent();
            Formulaire.Navigate(new STOCK_EO.Pages.Formulaire.Entré());

            if (ListeProduit.Count == 0)
            {
                Liste_Produit2.Visibility = Visibility.Collapsed;
                alerteVide1.Visibility = Visibility.Visible;
            }
            else
            {
                Liste_Produit2.Visibility = Visibility.Visible;
            }
            Liste_Produit2.ItemsSource = null;
            Liste_Produit2.ItemsSource = ListeProduit;

            //RESUME de la semaine
            int valeurTotale = 0;
            int ajoutTotale = 0;
            int sortieTotale = 0;

            DateTime aujourdhui = DateTime.Now.Date;
            int jourSoustraire = (int)aujourdhui.DayOfWeek- (int)DayOfWeek.Monday;
            if (jourSoustraire < 0)
            {
                jourSoustraire += 7;
            }
            DateTime Lundi = aujourdhui.AddDays(-jourSoustraire);
            DateTime Dimanche = Lundi.AddDays(6);

            foreach(Article prod in HistoriqueEntre)
            {
                //DateTime date = DateTime.Parse(prod.Date_Ajout);
                DateTime date = prod.Date_Ajout;
                if (date>=Lundi && date <= Dimanche)
                {
                    valeurTotale += prod.Prix * prod.Nombre;
                    ajoutTotale += prod.Nombre;
                }
            }
            foreach (Article prod in HistoriqueSortie)
            {
                //DateTime date = DateTime.Parse(prod.Date_Ajout);
                DateTime date = prod.Date_Ajout;
                if (date >= Lundi && date <= Dimanche)
                {
                    valeurTotale -= prod.Prix * prod.Nombre;
                    sortieTotale += prod.Nombre;
                }
            }

            //Pour mettre des espaces dans la valeur affiché
            string valeurTotaleString = valeurTotale.ToString("N0", CultureInfo.GetCultureInfo("fr-FR"))
                .Replace(" ", ".");
                //.Replace("\u00A0",".")
                //.Replace("\u202F",".");
            val_totale.Text = valeurTotaleString + " ARIARY";
            ajout_totale.Text = ajoutTotale + " produits";
            sortie_totale.Text = sortieTotale + " produits";
        }

        private void Entrer_click(object sender, RoutedEventArgs e)
        {
            Formulaire.Navigate(new STOCK_EO.Pages.Formulaire.Entré());
        }

        private void Sortir_click(object sender, RoutedEventArgs e)
        {
            Formulaire.Navigate(new STOCK_EO.Pages.Formulaire.Sortir());
        }

        private void Recherche_click(object sender, RoutedEventArgs e)
        {

           string nom = recherche.Text.Trim();
            if (string.IsNullOrEmpty(nom))
            {
                Liste_Produit2.ItemsSource = null;
                Liste_Produit2.ItemsSource = ListeProduit;
            }

            bool Existe = false;
            List <Article> prod_Rechercher = new List<Article>();

            foreach(Article prod in ListeProduit)
            {
                if (nom.ToUpper().StartsWith(prod.Nom))
                {
                    prod_Rechercher.Add(prod);
                    Liste_Produit2.ItemsSource = null;
                    Liste_Produit2.ItemsSource = prod_Rechercher;
                    Existe = true;
                }
            }
            if (!Existe)
            {
                MessageBox.Show("Aucun élément trouvé!", "ERREUR");
            }
            recherche.Text = "";
        }
        /*public void Rechercher()
        {
            string nom = recherche.Text;
            if (nom.Length >= 3)
            {
                List<Article> prod_Rechercher = new List<Article>();
                foreach (Article prod in ListeProduit)
                {
                    if (nom.ToUpper() == prod.Nom.Substring(0, nom.Length))
                    {
                        prod_Rechercher.Add(prod);
                        Liste_Produit2.ItemsSource = null;
                        Liste_Produit2.ItemsSource = prod_Rechercher;
                    }
                }
            }
        }*/
    }
}

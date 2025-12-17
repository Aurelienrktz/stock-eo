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
    /// Interaction logic for Existant.xaml
    /// </summary>
    public partial class Existant : Page
    {
        private ObservableCollection<Article> ListeProduit = ProduitService.Produits;
        private ObservableCollection<Article> Historique_Entre = ProduitService.Historique_Entre;
        public Existant()
        {
            InitializeComponent();
        }


        private void Ajout_existant(object sender, RoutedEventArgs e)
        {
            bool Existe = false;
            bool IsCorrect = true;
            if (string.IsNullOrEmpty(Inp_Nom.Text))
            {
                MessageBoxResult resultat = MessageBox.Show("Veuillez remplir le champ NOM CORRECTEMENT : ", "ERREUR");
                IsCorrect = false;
                Inp_Nom.Text= "";
                return;
            }
            int nombre;
            if(!int.TryParse(Inp_Nombre.Text,out nombre) || int.Parse(Inp_Nombre.Text) < 0)
            {
                MessageBoxResult resultat = MessageBox.Show("Veuillez remplir le champ NOMBRE CORRECTEMENT (entier>0) : ", "ERREUR");
                IsCorrect = false;
                Inp_Nombre.Text = "";
                return;
            }
            if (IsCorrect)
            {
                foreach (Article prod in ListeProduit)
                {
                    if (Inp_Nom.Text.ToUpper().Trim().Equals(prod.Nom))
                    {
                        prod.Nombre += nombre;
                        Existe = true;
                        MessageBox.Show("Le nombre du produit " + prod.Nom + " a été augmeté de: " + nombre,"SUCCES");
                        
                        //HISTORIQUE ENTRE
                        Article prod2 = new Article(prod.Nom, nombre);
                        prod2.Totale += nombre * prod.Prix;
                        Historique_Entre.Add(prod2);
                    }

                }
            }

            if (!Existe)
            {
                MessageBoxResult resultat = MessageBox.Show("Le produit "+Inp_Nom.Text+" n'existe pas dans la liste, veuillez l'ajouter!", "ERREUR");
                if(resultat == MessageBoxResult.OK)
                {
                    this.NavigationService.Navigate(new STOCK_EO.Pages.Formulaire.Nouveau());
                    
                }
            }
            
        }
    }
}

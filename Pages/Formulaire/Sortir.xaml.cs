using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace STOCK_EO.Pages.Formulaire
{
    /// <summary>
    /// Interaction logic for Sortir.xaml
    /// </summary>
    public partial class Sortir : Page
    {
        private ObservableCollection<Article> ListeProduit = ProduitService.Produits;
        private ObservableCollection<Article> Historique_Sortie = ProduitService.Historique_Sortie;

        public Sortir()
        {
            InitializeComponent();
        }

        private void Sortir_produit(object sender, RoutedEventArgs e)
        {
            bool IsCorrect = true;
            bool Existe = false;
            if (string.IsNullOrEmpty(Inp_Nom.Text))
            {
                MessageBox.Show("Veuillez remplir le champ NOM CORRECTEMENT : ", "ERREUR");
                IsCorrect = false;
                Inp_Nom.Text = "";
                return;
            }

            int nombre;
            if(!int.TryParse(Inp_Nombre.Text, out nombre) || int.Parse(Inp_Nombre.Text)<0)
            {
                MessageBox.Show("Veuillez remplir le champ NOMBRE CORRECTEMENT (entier>0) : ", "ERREUR");
                IsCorrect = false;
                Inp_Nombre.Text = "";
                return;
            }
            if (IsCorrect)
            {
                string nom = Inp_Nom.Text.Trim();
                ObservableCollection<Article> prodSupp = new ObservableCollection<Article>();

                for(int i = 0; i < ListeProduit.Count; i++)
                {
                    if (ListeProduit[i].Nom.Equals(nom.ToUpper()))
                    {
                        if (ListeProduit[i].Nombre >= nombre)
                        {
                            ListeProduit[i].Nombre -= nombre;
                            MessageBox.Show("Opération effectuée! \n Vous avez sortis " +nombre + " " + ListeProduit[i].Nom, "SUCCES");

                            //HISTORIQUE SORTIE
                            Article prod2 = new Article(ListeProduit[i].Nom, nombre);
                            prod2.Prix = ListeProduit[i].Prix;
                            prod2.Totale += nombre * ListeProduit[i].Prix;
                            prod2.Date_Sortie = DateTime.Now.ToShortDateString()+" à "+ DateTime.Now.ToShortTimeString();
                            Historique_Sortie.Add(prod2);
                        }
                        else
                        {
                            MessageBox.Show("Il ne reste que " + ListeProduit[i].Nombre + " pièce pour le produit " + ListeProduit[i].Nom + " veuillez réessayer", "ERREUR");
                        }
                        if (ListeProduit[i].Nombre == 0)
                        {
                            ListeProduit.RemoveAt(i);
                        }
                        Existe = true;

                    }
                }
            }
            if (!Existe)
            {
                MessageBox.Show("Le produit " + Inp_Nom.Text + " n'existe pas dans la liste, veuillez l'ajouter!", "ERREUR");
            }
        }
    }
}

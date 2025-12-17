
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;


namespace STOCK_EO.Pages.Formulaire
{
    /// <summary>
    /// Interaction logic for Nouveau.xaml
    /// </summary>
    public partial class Nouveau : Page
    {
        private ObservableCollection<Article> ListeProduit = ProduitService.Produits;
        private ObservableCollection<Article> Historique_Entre = ProduitService.Historique_Entre;
        public Nouveau()
        {
            InitializeComponent();
        }

        private void Ajout_nouveau(object sender, RoutedEventArgs e)
        {
            bool IsCorrect = true;
            string nom;
            int prix;
            int nombre;
            
            if (string.IsNullOrEmpty(Inp_Nom.Text))
            {
                MessageBoxResult resultat= MessageBox.Show("Veuillez remplir le champ NOM CORRECTEMENT : ", "ERREUR");
                IsCorrect=false;
                if (resultat == MessageBoxResult.OK)
                {
                    IsCorrect = true;
                }
                Inp_Nom.Text = "";
                return;
            }
            else
            {
                nom = Inp_Nom.Text;
            }
            if (!int.TryParse(Inp_Nombre.Text, out nombre)|| int.Parse(Inp_Nombre.Text)<0)
            {
                MessageBoxResult resultat = MessageBox.Show("Veuillez remplir le champ NOMBRE CORRECTEMENT (entier>0) : ", "ERREUR");
                IsCorrect = false;
                if (resultat == MessageBoxResult.OK)
                {
                    IsCorrect = true;
                }
                Inp_Nombre.Text = "";
                return;
            }
            if (!int.TryParse(Inp_Prix.Text, out prix) || int.Parse(Inp_Prix.Text) < 0)
            {
                MessageBoxResult resultat = MessageBox.Show("Veuillez remplir le champ PRIX CORRECTEMENT (entier>0) : ", "ERREUR");
                IsCorrect = false;
                if (resultat == MessageBoxResult.OK)
                {
                    IsCorrect = true;
                }
                Inp_Prix.Text = "";
                return;
            }

            foreach (Article prod in ListeProduit)
            {
                if (prod.Nom == nom.ToUpper().Trim())
                {
                    MessageBox.Show("Le produit "+nom.ToUpper()+" est déjà dans la liste ! \n Veuillez juste augmenter le nombre dans la partie Existant", "INFORMATION");
                    IsCorrect = false;
                }
            }
            
            if (IsCorrect)
            {
                MessageBoxResult resultat = MessageBox.Show("Ajouter le produit: \n NOM: " + nom + "\n NOMBRE: " + nombre,"VALIDATION",MessageBoxButton.OKCancel);
                if (resultat == MessageBoxResult.OK)
                {
                    Article prod = new Article(nom.Trim(), nombre);
                    prod.Prix=prix;
                    ListeProduit.Add(prod);
                    //Historique Entre
                    prod.Totale += nombre * prix;
                    Historique_Entre.Add(prod);
                    Inp_Nom.Text = "";
                    Inp_Prix.Text = "";
                    Inp_Nombre.Text = "";
                    MessageBox.Show("Le produit " + nom.ToUpper() + " a été ajouté!", "SUCCES");
                }
            }
        }
    }
}

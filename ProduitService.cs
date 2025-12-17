using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STOCK_EO
{
    public static class ProduitService
    {
        public static ObservableCollection<Article> Produits { get; private set; } = new ObservableCollection<Article>();
        public static ObservableCollection<Article> Historique_Entre { get; private set; } = new ObservableCollection<Article>();
        public static ObservableCollection<Article> Historique_Sortie { get; private set; } = new ObservableCollection<Article>();

        static ProduitService()
        {
            Article a1 = new Article("Macaroni", 5);
            a1.Prix = 2500;
            a1.Totale += a1.Nombre * a1.Prix;
            a1.Date_Ajout = DateTime.Parse("12/02/2025");
            a1.Date_Ajout_String= a1.Date_Ajout.ToShortDateString() + " à " + DateTime.Now.ToShortTimeString();
            Article a2= new Article("Patapon", 25);
            a2.Prix = 1300;
            a2.Totale += a2.Nombre * a2.Prix;
            a2.Date_Ajout = DateTime.Parse("25/06/2025");
            a2.Date_Ajout_String = a2.Date_Ajout.ToShortDateString()+ " à " + DateTime.Now.ToShortTimeString();
            Article a3= new Article("Sambo", 10);
            a3.Prix = 3500;
            a3.Totale += a3.Nombre * a3.Prix;
            Article a4 = new Article("Eau vive",7);
            a4.Prix = 3500;
            a4.Totale += a4.Nombre * a4.Prix;
            Produits.Add(a1);
            Produits.Add(a2);
            Produits.Add(a3);
            Produits.Add(a4);

            Historique_Entre.Add(a1);
            Historique_Entre.Add(a2);
            Historique_Entre.Add(a3);
            Historique_Entre.Add(a4);
        }
    }

}

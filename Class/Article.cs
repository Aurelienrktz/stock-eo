using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STOCK_EO
{
    public class Article : INotifyPropertyChanged
    {
        private string nom;
        public string Nom
        {
            get
            {
                return nom;
            }
            set
            {
                if (value != "")
                {
                    nom = value.ToUpper();
                }
            }
        }
        protected int prix;
        public int Prix
        {
            get
            {
                return prix;
            }
            set
            {
                if (value > 0)
                {
                    prix = value;
                }
            }
        }
        protected int nombre;
        public int Nombre
        {
            get
            {
                return nombre;
            }
            set
            {
                if (value >= 0)
                {
                    nombre = value;
                    OnPropertyChanged(nameof(Nombre));
                }
            }
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected int totale;
        public int Totale { get; set; }

        protected DateTime date_Ajout;
        public DateTime Date_Ajout { get; set; }
        public string Date_Ajout_String { get; set; }

        protected string date_Sortie;
        public string Date_Sortie { get; set; }

        public static int nombreTotale = 0;

        //Constructeur
        public Article(string _nom,int _nombre)//,int _prix)
        {
            this.Nom = _nom;
            this.Nombre = _nombre;
            this.Date_Ajout = DateTime.Now;
            this.Date_Ajout_String= Date_Ajout.ToShortDateString()+" à "  + DateTime.Now.ToShortTimeString();
        }

        public event PropertyChangedEventHandler PropertyChanged;

    }
}

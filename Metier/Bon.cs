using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metier
{
    public class Bon
    {
        private String numero;
        private DateTime dateBon;
        private String type;
        private int quantite;
        private double prix;
        private Produit produit;


        public Bon(string numero, DateTime dateBon, string type, int quantite, double prix, Produit produit)
        {
            this.numero = numero;
            this.dateBon = dateBon;
            this.type = type;
            this.quantite = quantite;
            this.prix = prix;
            this.produit = produit;
        }

        public Bon()
        {
        }

        public string Numero { get => numero; set => numero = value; }
        public DateTime DateBon { get => dateBon; set => dateBon = value; }
        public string Type { get => type; set => type = value; }
        public int Quantite { get => quantite; set => quantite = value; }
        public double Prix { get => prix; set => prix = value; }
        public Produit Produit { get => produit; set => produit = value; }

        public override string ToString()
        {
            return $"{Numero} | {Type} | {Produit?.Reference} | Qté: {Quantite} | Prix: {Prix:F2}";
        }



        public override bool Equals(object obj)
        {
            return obj is Bon bon &&
                   numero == bon.numero;
        }
    }
}

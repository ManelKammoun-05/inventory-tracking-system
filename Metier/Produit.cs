using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metier
{
    public class Produit
    {
        private String reference;
        private String designation;
        private int quantite;
        private double prixAchat;

        public Produit(string reference, string designation, int quantite, double prixAchat)
        {
            this.reference = reference;
            this.designation = designation;
            this.quantite = quantite;
            this.prixAchat = prixAchat;
        }

        public string Reference { get => reference; set => reference = value; }
        public string Designation { get => designation; set => designation = value; }
        public int Quantite { get => quantite; set => quantite = value; }
        public double PrixAchat { get => prixAchat; set => prixAchat = value; }

        public override bool Equals(object obj)
        {
            return obj is Produit produit &&
                   reference == produit.reference;
        }

        public override string ToString()
        {
            return $"{Reference} - {Designation}"; 
        }
    }
}

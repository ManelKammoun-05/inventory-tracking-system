using Metier;
using System;
using System.Collections.Generic;
using DAO;
using System.Linq;

namespace Controller
{
    public class BonController
    {
        private static List<Bon> bons = new List<Bon>();
        private static readonly object _numeroLock = new object();

        public static string GenererNumero(string type)
        {
            string prefix = type == "Sortie" ? "BS" : "BE";
            string mois = DateTime.Now.Month.ToString("D2");
            string annee = DateTime.Now.Year.ToString().Substring(2, 2);

            try
            {
                // lire directement la plus grande séquence existante en base pour ce préfixe/mois/année
                BonDAO bonDao = new BonDAO();
                int maxSeq = bonDao.GetMaxSequenceForPrefixMonthYear(prefix, mois, annee);
                int nextSeq = maxSeq + 1;
                return $"{prefix}-{mois}-{annee}-{nextSeq.ToString("D3")}";
            }
            catch
            {
                // fallback sûr si DB unreachable
                lock (_numeroLock)
                {
                    int nextSeq = (bons?.Count ?? 0) + 1;
                    return $"{prefix}-{mois}-{annee}-{nextSeq.ToString("D3")}";
                }
            }
        }

        // ... reste de la classe inchangé ...
        private double CalculerNouveauPrixAchat(Produit p, double nouveauPrix, int nouvelleQuantite)
        {
            double ancienPrix = p.PrixAchat;
            int ancienneQte = p.Quantite;

            double prixPondere = ((ancienPrix * ancienneQte) + (nouveauPrix * nouvelleQuantite))
                                / (ancienneQte + nouvelleQuantite);

            return Math.Round(prixPondere, 3);
        }

        public static List<Bon> FindAll()
        {
            BonDAO bonDAO = new BonDAO();
            bons = bonDAO.FindAll();
            return bons;
        }

        public static bool AddBon(Bon bon)
        {
            Produit p = bon.Produit;
            BonDAO bonDAO = new BonDAO();
            ProduitDAO produitDAO = new ProduitDAO();
            if (bons.Count == 0)
            {
                bons = bonDAO.FindAll();
            }
            if (bons.Contains(bon))
            {
                return false;
            }
            if (bon.Type == "Entree")
            {
                var nouveauPrixAchat = new BonController().CalculerNouveauPrixAchat(p, bon.Prix, bon.Quantite);
                p.PrixAchat = nouveauPrixAchat;
                p.Quantite += bon.Quantite;
            }
            else
            {
                if (p.Quantite < bon.Quantite)
                {
                    return false;
                }
                p.Quantite -= bon.Quantite;
            }

            produitDAO.UpdateProduit(p);
            bonDAO.AddBon(bon);
            return true;
        }

        public static bool UpdateBon(Bon bon)
        {
            BonDAO bonDAO = new BonDAO();
            if (bons.Count == 0)
            {
                bons = bonDAO.FindAll();
            }

            if (!bons.Contains(bon))
            {
                return false;
            }
            return bonDAO.UpdateBon(bon);
        }

        public static bool DeleteBon(Bon bon)
        {
            BonDAO bonDAO = new BonDAO();
            if (bons.Count == 0)
            {
                bons = bonDAO.FindAll();
            }
            if (!bons.Contains(bon))
            {
                return false;
            }
            return bonDAO.DeleteBon(bon);
        }
    }
}
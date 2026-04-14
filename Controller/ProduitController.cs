using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAO;
using Metier;

namespace Controller
{
    public class ProduitController
    {
        private static List<Produit> produits = new List<Produit>();

        public static List<Produit> FindAll()
        {
            ProduitDAO produitDAO = new ProduitDAO();
            produits = produitDAO.FindAll();
            return produits;
        }

        public static bool AddProduit(Produit produit)
        {
            ProduitDAO produitDAO = new ProduitDAO();
            if (produits.Count == 0)
            {
                produits = produitDAO.FindAll();
            }
            foreach (Produit p in produits)
            {
                if (p.Reference.Equals(produit.Reference))
                {
                    return false;
                }
            }
            return produitDAO.AddProduit(produit);
        }

        public static bool RemoveProduit(Produit po)
        {
            ProduitDAO produitDAO = new ProduitDAO();
            if (produits.Count == 0)
            {
                produits = produitDAO.FindAll();
            }

            if (!produits.Contains(po))
            {
                return false;
            }
            return produitDAO.DeleteProduit(po.Reference);
        }

        public static bool UpdateProduit(Produit po)
        {
            ProduitDAO produitDAO = new ProduitDAO();
            if (produits.Count == 0)
            {
                produits = produitDAO.FindAll();
            }
            if (!produits.Contains(po))
            {
                return false;
            }
            return produitDAO.UpdateProduit(po);
            
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Metier;

namespace DAO
{
    public class ProduitDAO
    {
        //i just add the messagebox in the catch block to show the error message,you can remove it if you want
        //-----------------!!!!!----------------------

        SqlConnection cnx;

        /// /////////////////////////////////////////////////////////////////////////////////////////////////////////
        public List<Produit> FindAll()
        {
            List<Produit> produits = new List<Produit>();
            try
            {
                cnx = ConnexionDB.GetInstance();
                SqlCommand cmd = new SqlCommand("SELECT * FROM TProduit", cnx);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Produit p = new Produit(dr.GetString(0), dr.GetString(1), dr.GetInt32(2), dr.GetDouble(3));
                    produits.Add(p);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur DAO: erreur!" + ex.Message);
            }
            finally
            {
                cnx.Close();
            }
            return produits;
        }
        /// /////////////////////////////////////////////////////////////////////////////////////////////////////////
        public bool AddProduit(Produit produit)
        {
            int n = 0;

            try
            {
                cnx = ConnexionDB.GetInstance();
                SqlCommand sqlCommand = new SqlCommand("INSERT INTO TProduit VALUES (@ref, @des, @qte, @prix)", cnx);
                sqlCommand.Parameters.AddWithValue("@ref", produit.Reference);
                sqlCommand.Parameters.AddWithValue("@des", produit.Designation);
                sqlCommand.Parameters.AddWithValue("@qte", produit.Quantite);
                sqlCommand.Parameters.AddWithValue("@prix", produit.PrixAchat);
                n = sqlCommand.ExecuteNonQuery();
            }
            catch
            {
                MessageBox.Show("Erreur DAO: Produit existe déjà ou données invalides.");
            }
            finally
            {
                cnx.Close();
            }
            if (n == 0)
                return false;
            return true;
        }
        /// /////////////////////////////////////////////////////////////////////////////////////////////////////////
        public bool DeleteProduit(string reference)
        {
            int n = 0;
            try
            {
                cnx = ConnexionDB.GetInstance();
                SqlCommand sqlCommand = new SqlCommand("DELETE FROM TProduit WHERE reference = @ref", cnx);
                sqlCommand.Parameters.AddWithValue("@ref", reference);
                n = sqlCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur DAO: reference invalide!!" + ex.Message);
            }
            finally
            {
                cnx.Close();
            }
            if (n == 0)
                return false;
            return true;
        }
        /// /////////////////////////////////////////////////////////////////////////////////////////////////////////
        public bool UpdateProduit(Produit produit)
        {
            int n = 0;
            try
            {
                cnx = ConnexionDB.GetInstance();
                SqlCommand sqlCommand = new SqlCommand("UPDATE TProduit SET designation = @des, quantite = @qte, prixAchat = @prix WHERE reference = @ref", cnx);
                sqlCommand.Parameters.AddWithValue("@ref", produit.Reference);
                sqlCommand.Parameters.AddWithValue("@des", produit.Designation);
                sqlCommand.Parameters.AddWithValue("@qte", produit.Quantite);
                sqlCommand.Parameters.AddWithValue("@prix", produit.PrixAchat);
                n = sqlCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur DAO: reference invalide!!" + ex.Message);
            }
            finally
            {
                cnx.Close();
            }
            if (n == 0)
                return false;
            return true;
        }
        /// /////////////////////////////////////////////////////////////////////////////////////////////////////////
    }
}

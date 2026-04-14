using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Metier;

namespace DAO
{
    public class BonDAO
    {

        SqlConnection cnx;
        public List<Bon> FindAll()
        {
            List<Bon> bons = new List<Bon>();
            try
            {
                ProduitDAO produitDAO = new ProduitDAO();
                List<Produit> produits = produitDAO.FindAll();

                cnx = ConnexionDB.GetInstance();
                using (SqlCommand cmd = new SqlCommand("select * from TBon", cnx))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    // récupérer les ordinals de colonnes par nom pour être robuste aux changements d'ordre
                    int idxNumero = -1, idxDateBon = -1, idxType = -1, idxQuantite = -1, idxPrix = -1, idxRef = -1;
                    try
                    {
                        idxNumero = dr.GetOrdinal("numero");
                        idxDateBon = dr.GetOrdinal("dateBon");
                        idxType = dr.GetOrdinal("type");
                        idxQuantite = dr.GetOrdinal("quantite");
                        idxPrix = dr.GetOrdinal("prix");
                        idxRef = dr.GetOrdinal("ref");
                    }
                    catch (IndexOutOfRangeException)
                    {
                    }

                    while (dr.Read())
                    {
                        string numero = idxNumero >= 0 && !dr.IsDBNull(idxNumero) ? dr.GetString(idxNumero) : (dr.FieldCount > 0 && !dr.IsDBNull(0) ? dr.GetValue(0).ToString() : string.Empty);
                        DateTime dateBon = idxDateBon >= 0 && !dr.IsDBNull(idxDateBon) ? dr.GetDateTime(idxDateBon) : (dr.FieldCount > 1 && !dr.IsDBNull(1) ? Convert.ToDateTime(dr.GetValue(1)) : DateTime.MinValue);
                        string type = idxType >= 0 && !dr.IsDBNull(idxType) ? dr.GetString(idxType) : (dr.FieldCount > 2 && !dr.IsDBNull(2) ? dr.GetValue(2).ToString() : string.Empty);

                        int quantite = 0;
                        if (idxQuantite >= 0)
                        {
                            if (!dr.IsDBNull(idxQuantite))
                                quantite = Convert.ToInt32(dr.GetValue(idxQuantite));
                        }
                        else if (dr.FieldCount > 3 && !dr.IsDBNull(3))
                        {
                            quantite = Convert.ToInt32(dr.GetValue(3));
                        }

                        float prix = 0f;
                        if (idxPrix >= 0)
                        {
                            if (!dr.IsDBNull(idxPrix))
                                prix = Convert.ToSingle(dr.GetValue(idxPrix));
                        }
                        else if (dr.FieldCount > 4 && !dr.IsDBNull(4))
                        {
                            prix = Convert.ToSingle(dr.GetValue(4));
                        }

                        string prodRef = string.Empty;
                        if (idxRef >= 0)
                        {
                            if (!dr.IsDBNull(idxRef))
                                prodRef = dr.GetValue(idxRef).ToString();
                        }
                        else if (dr.FieldCount > 5 && !dr.IsDBNull(5))
                        {
                            prodRef = dr.GetValue(5).ToString();
                        }

                        Produit p = null;
                        if (!string.IsNullOrEmpty(prodRef))
                        {
                            foreach (Produit produit in produits)
                            {
                                if (produit != null && produit.Reference != null && produit.Reference.Equals(prodRef))
                                {
                                    p = produit;
                                    break;
                                }
                            }
                        }

                        Bon bon = new Bon(numero, dateBon, type, quantite, prix, p);
                        bons.Add(bon);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                if (cnx != null)
                {
                    try { cnx.Close(); } catch { }
                }
            }

            return bons;
        }

        /// <summary>
        /// Retourne la plus grande séquence (la partie numérique finale) pour les numeros existants
        /// correspondant au préfixe + mois + année, ou 0 si aucun.
        /// </summary>
        public int GetMaxSequenceForPrefixMonthYear(string prefix, string mois, string annee)
        {
            int maxSeq = 0;
            try
            {
                cnx = ConnexionDB.GetInstance();
                using (SqlCommand cmd = new SqlCommand("SELECT MAX(numero) FROM TBon WHERE numero LIKE @pattern", cnx))
                {
                    string pattern = prefix + "-" + mois + "-" + annee + "-%";
                    cmd.Parameters.AddWithValue("@pattern", pattern);
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        string maxNumero = result.ToString();
                        int lastDash = maxNumero.LastIndexOf('-');
                        if (lastDash >= 0 && lastDash < maxNumero.Length - 1)
                        {
                            string tail = maxNumero.Substring(lastDash + 1);
                            if (int.TryParse(tail, out int val))
                                maxSeq = val;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Ne pas faire planter ; renvoyer 0 si problème de lecture
                MessageBox.Show("Erreur GetMaxSequenceForPrefixMonthYear : " + ex.Message);
            }
            finally
            {
                if (cnx != null)
                {
                    try { cnx.Close(); } catch { }
                }
            }
            return maxSeq;
        }

        public bool DeleteBon(Bon bon)
        {
            int n = 0;
            try
            {
                cnx = ConnexionDB.GetInstance();
                SqlCommand cmd = new SqlCommand("delete from TBon where numero=@n", cnx);
                cmd.Parameters.AddWithValue("@n", bon.Numero);
                n = cmd.ExecuteNonQuery();
                if (n > 0) return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { cnx.Close(); }
            return false;
        }

        public bool UpdateBon(Bon bon)
        {
            int n = 0;
            try
            {
                cnx = ConnexionDB.GetInstance();
                SqlCommand cmd = new SqlCommand("update TBon set dateBon=@dtb , type=@type, quantite=@qt, prix=@prix, ref=@ref where numero=@n", cnx);
                cmd.Parameters.AddWithValue("@n", bon.Numero);
                cmd.Parameters.AddWithValue("@dtb", bon.DateBon);
                cmd.Parameters.AddWithValue("@type", bon.Type);
                cmd.Parameters.AddWithValue("@qt", bon.Quantite);
                cmd.Parameters.AddWithValue("@prix", bon.Prix);
                cmd.Parameters.AddWithValue("@ref", bon.Produit?.Reference ?? (object)DBNull.Value);
                n = cmd.ExecuteNonQuery();
                if (n > 0) return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { cnx.Close(); }
            return false;
        }

        public bool AddBon(Bon bon)
        {
            int n = 0;
            try
            {
                cnx = ConnexionDB.GetInstance();
                SqlCommand cmd = new SqlCommand("insert into TBon Values(@n,@dtb,@type,@qt,@prix,@ref)", cnx);
                cmd.Parameters.AddWithValue("@n", bon.Numero);
                cmd.Parameters.AddWithValue("@dtb", bon.DateBon);
                cmd.Parameters.AddWithValue("@type", bon.Type);
                cmd.Parameters.AddWithValue("@qt", bon.Quantite);
                cmd.Parameters.AddWithValue("@prix", bon.Prix);
                cmd.Parameters.AddWithValue("@ref", bon.Produit?.Reference ?? (object)DBNull.Value);
                n = cmd.ExecuteNonQuery();
                if (n > 0) return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { cnx.Close(); }
            return false;
        }

    }
}
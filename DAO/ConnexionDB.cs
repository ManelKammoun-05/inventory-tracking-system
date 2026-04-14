using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DAO
{
    public class ConnexionDB
    {
        static String chaineCnx = "Server=localhost\\SQLEXPRESS;Database=BDProdBon;Trusted_Connection=True;";
        static SqlConnection cnx = new SqlConnection(chaineCnx);
        public static SqlConnection GetInstance()
        {
            try
            {
                if (cnx.State != System.Data.ConnectionState.Open)
                    cnx.Open();
                /*Just for testing ->
                MessageBox.Show("Vente: Connexion réussie"); */
            }
            catch (SqlException ex) // Sql Exception is more specific than Exception, it will catch only SQL related exceptions
            {
                MessageBox.Show("Vente: Pb de connexion\n " + ex.Message);
            }

            return cnx;
        }
    }
}

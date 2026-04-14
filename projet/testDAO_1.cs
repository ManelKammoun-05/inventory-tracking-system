using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAO;
using Metier;

namespace projet
{
    public partial class testDAO : Form
    {
        public testDAO()
        {
            InitializeComponent();
        }
        public void clear()
        {
            txtRef1.Text = "";
            txtDes1.Text = "";
            txtQuaP1.Text = "";
            txtPrixA1.Text = "";
        }

        private void btnAjouter1_Click(object sender, EventArgs e)
        {
            ProduitDAO produitDAO = new ProduitDAO();
            Produit p = new Produit(txtRef1.Text,txtDes1.Text, int.Parse(txtQuaP1.Text), float.Parse(txtPrixA1.Text));
            if (produitDAO.AddProduit(p))
            {
                MessageBox.Show("Produit ajouté avec succès!");
                testDAO_Load(sender, e); // Refresh the DataGridView to show the new product

            }
            else
            {
                MessageBox.Show("Erreur lors de l'ajout du produit.");
            }
        }

        private void testDAO_Load(object sender, EventArgs e)
        {
            ProduitDAO produitDAO = new ProduitDAO();
            List<Produit> produits = produitDAO.FindAll();
            //MessageBox.Show(produits.Count.ToString());

            dgvProduit1.DataSource = produits.ToArray();
        }

        private void btnSupp1_Click(object sender, EventArgs e)
        {
            ProduitDAO produitDAO = new ProduitDAO();
            produitDAO.DeleteProduit(txtRef1.Text);
            testDAO_Load(sender, e); // Refresh the DataGridView to show the updated product list
        }

        private void btnClear1_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void btnModifier1_Click(object sender, EventArgs e)
        {
            ProduitDAO produitDAO = new ProduitDAO();
            Produit p = new Produit(txtRef1.Text, txtDes1.Text, int.Parse(txtQuaP1.Text), float.Parse(txtPrixA1.Text));
            if (produitDAO.UpdateProduit(p))
            {
                MessageBox.Show("Produit modifié avec succès!");
                testDAO_Load(sender, e); // Refresh the DataGridView to show the updated product
            }
            else
            {
                MessageBox.Show("Erreur lors de la modification du produit.");
            }
        }
    }
}

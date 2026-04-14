using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAO;
using Metier;
using Controller;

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
            Produit p = new Produit(txtRef1.Text,txtDes1.Text, int.Parse(txtQuaP1.Text), float.Parse(txtPrixA1.Text));
            if(p == null)
            {
                MessageBox.Show("Veuillez remplir tous les champs !");
                return;
            }
            if (ProduitController.AddProduit(p))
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
            List<Produit> produits = ProduitController.FindAll();
            Task.Run(()=>ConnexionDB.GetInstance());
            //MessageBox.Show(produits.Count.ToString());

            dgvProduit1.DataSource = produits.ToArray();
        }

        private void btnSupp1_Click(object sender, EventArgs e)
        {
            if (dgvProduit1.SelectedRows.Count > 0)
            {
                // Suppression de tous les produits sélectionnés
                foreach (DataGridViewRow row in dgvProduit1.SelectedRows)
                {
                    Produit produit = (Produit) row.DataBoundItem;
                    if (produit != null)
                    {
                        ProduitController.RemoveProduit(produit);
                    }
                }
                testDAO_Load(sender, e); // Rafraîchir la DataGridView
            }
        }

        private void btnClear1_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void btnModifier1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtRef1.Text))
                {
                    MessageBox.Show("Veuillez entrer une référence !");
                    return;
                }

                Produit p = new Produit(txtRef1.Text, txtDes1.Text, int.Parse(txtQuaP1.Text), float.Parse(txtPrixA1.Text));
                if (ProduitController.UpdateProduit(p))
                {
                    MessageBox.Show("Produit modifié avec succès!");
                    testDAO_Load(sender, e);
                    clear();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la modification du produit.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Format invalide ! Vérifiez la quantité et le prix.");
            }
        }
    }
}

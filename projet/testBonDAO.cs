using DAO;
using Metier;
using Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projet
{
    public partial class testBonDAO : Form
    {
        public testBonDAO()
        {
            InitializeComponent();
            txtNum.Enabled = false; // Masquer le champ du numéro, il sera généré automatiquement
        }

        private void btnAjouter1_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (dtpDateBon.Value > DateTime.Now)
                {
                    MessageBox.Show("Date invalide !");
                    return;
                }

                if (cbProduit.SelectedIndex == -1)
                {
                    MessageBox.Show("Veuillez sélectionner un produit !");
                    return;
                }

                if (!rbEnt.Checked && !rbSor.Checked)
                {
                    MessageBox.Show("Veuillez choisir un type !");
                    return;
                }

                if (!int.TryParse(txtQuantite.Text, out int quantite) || quantite <= 0)
                {
                    MessageBox.Show("Quantité invalide !");
                    return;
                }

                if (!double.TryParse(txtPrix.Text, out double prix) || prix <= 0)
                {
                    MessageBox.Show("Prix invalide !");
                    return;
                }

                // Création du bon
                string type = rbEnt.Checked ? "Entree" : "Sortie";
                string numero = BonController.GenererNumero(type);
                txtNum.Text = numero; // Afficher le numéro généré
                Produit produit = (Produit)cbProduit.SelectedItem;

                Bon bon = new Bon(numero, dtpDateBon.Value, type, quantite, prix, produit);

                // Ajout via le controller
                if (BonController.AddBon(bon))
                {
                    MessageBox.Show("Bon ajouté avec succès!");
                    viderChamps();
                    testBonDAO_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'ajout du bon.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void testBonDAO_Load(object sender, EventArgs e)
        {
            Task.Run(() =>ConnexionDB.GetInstance()); // Assurer la connexion à la base de données avant de charger les données
            try
            {
                // Charger les bons via le controller
                List<Bon> bons = BonController.FindAll();
                dgvProduit1.DataSource = bons.ToArray();

                List<Produit> produits = ProduitController.FindAll();
                cbProduit.DataSource = produits;
                cbProduit.DisplayMember = "Designation";
                cbProduit.ValueMember = "Reference";
                cbProduit.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message);
            }
        }

        private void viderChamps()
        {
            txtNum.Text = "";
            cbProduit.SelectedIndex = -1;
            rbEnt.Checked = false;
            rbSor.Checked = false;
            txtQuantite.Text = "";
            txtPrix.Text = "";
            dtpDateBon.Value = DateTime.Now;
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProduit1.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dgvProduit1.SelectedRows[0];
                    Bon bon = (Bon)row.DataBoundItem;

                    if (bon != null && BonController.DeleteBon(bon))
                    {
                        MessageBox.Show("Bon supprimé avec succès!");
                        testBonDAO_Load(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Erreur lors de la suppression du bon.");
                    }
                }
                else
                {
                    MessageBox.Show("Veuillez sélectionner un bon à supprimer.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProduit1.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dgvProduit1.SelectedRows[0];
                    Bon bon = (Bon)row.DataBoundItem;

                    if (bon != null && BonController.UpdateBon(bon))
                    {
                        MessageBox.Show("Bon modifié avec succès!");
                        testBonDAO_Load(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Erreur lors de la modification du bon.");
                    }
                }
                else
                {
                    MessageBox.Show("Veuillez sélectionner un bon à modifier.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            viderChamps();
        }
    }
}
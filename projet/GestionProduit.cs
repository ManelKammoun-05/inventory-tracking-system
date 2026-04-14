using Controller;
using DAO;
using Metier;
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
    public partial class GestionProduit : Form
    {
        public GestionProduit()
        {
            InitializeComponent();
        }

        private void GestionProduit_Load(object sender, EventArgs e)
        {
            List<Produit> produits = ProduitController.FindAll();
            Task.Run(() => ConnexionDB.GetInstance());
            //MessageBox.Show(produits.Count.ToString());

            dgvProduit.DataSource = produits.ToArray();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (txtRef.Text == "")
                MessageBox.Show("La référence est obligatoire !");
            else
            {
                if (txtDes.Text == "")
                    MessageBox.Show("La Designation est obligatoire !");
                else
                {
                    if (!int.TryParse(txtQuaP.Text, out int q) || q <= 0)
                        MessageBox.Show("Quantite invalide!");
                    else
                    {
                        if (!double.TryParse(txtPrixA.Text, out double p) || p <= 0)
                            MessageBox.Show("Prix invalide!");
                        else
                        {
                            Produit p1 = new Produit(txtRef.Text, txtDes.Text, q, p);
                            ProduitController.AddProduit(p1);

                            MessageBox.Show("Les données sont valides !");
                            GestionProduit_Load(sender, e);
                            viderChamps();

                        }

                    }

                }

            }



        }

        private void viderChamps()
        {
            txtRef.Text = txtDes.Text = txtQuaP.Text = txtPrixA.Text = "";
            btnAjouter.Enabled = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            viderChamps();
        }

        private void btnSupp_Click(object sender, EventArgs e)
        {

            if (dgvProduit.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvProduit.SelectedRows)
                {
                    Produit produit = row.DataBoundItem as Produit;
                    if (produit != null)
                    {
                        ProduitController.RemoveProduit(produit);
                    }
                }
                GestionProduit_Load(sender, e);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProduit.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Veuillez sélectionner un produit à modifier.");
                    return;
                }

                DataGridViewRow row = dgvProduit.SelectedRows[0];
                Produit produit = row.DataBoundItem as Produit;

                if (produit == null)
                {
                    MessageBox.Show("Erreur : produit non trouvé.");
                    return;
                }

                int quantite;
                double prix;

                if (!int.TryParse(txtQuaP.Text, out quantite))
                {
                    MessageBox.Show("Quantité invalide !");
                    return;
                }

                if (!double.TryParse(txtPrixA.Text, out prix))
                {
                    MessageBox.Show("Prix invalide !");
                    return;
                }

                produit.Reference = txtRef.Text;
                produit.Designation = txtDes.Text;
                produit.Quantite = quantite;
                produit.PrixAchat = prix;

                if (ProduitController.UpdateProduit(produit))
                {
                    
                    MessageBox.Show("Produit modifié avec succès !");
                    viderChamps();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la modification.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        

        private void dgvProduit_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Si clique hors d'une ligne
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgvProduit.Rows[e.RowIndex];

                // Priorité : utiliser l'objet lié si présent
                if (row.DataBoundItem is Produit produit)
                {
                    txtRef.Text = produit.Reference ?? string.Empty;
                    txtDes.Text = produit.Designation ?? string.Empty;
                    txtQuaP.Text = produit.Quantite.ToString();
                    txtPrixA.Text = produit.PrixAchat.ToString();
                }
                else
                {
                    // Fallback : lire les cellules par nom ou position (robuste)
                    string refVal = row.Cells["Reference"]?.Value?.ToString()
                                    ?? row.Cells[0]?.Value?.ToString() ?? string.Empty;
                    string desVal = row.Cells["Designation"]?.Value?.ToString()
                                    ?? (row.Cells.Count > 1 ? row.Cells[1]?.Value?.ToString() : string.Empty) ?? string.Empty;
                    string qVal = row.Cells["Quantite"]?.Value?.ToString()
                                  ?? (row.Cells.Count > 2 ? row.Cells[2]?.Value?.ToString() : string.Empty) ?? "0";
                    string pVal = row.Cells["PrixAchat"]?.Value?.ToString()
                                  ?? (row.Cells.Count > 3 ? row.Cells[3]?.Value?.ToString() : string.Empty) ?? "0";

                    txtRef.Text = refVal;
                    txtDes.Text = desVal;
                    txtQuaP.Text = qVal;
                    txtPrixA.Text = pVal;
                }

                // Désactiver l'ajout et activer les actions de modification/suppression
                btnAjouter.Enabled = false;
                btnModifier.Enabled = true;
                btnSupp.Enabled = true;
                btnClear.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la sélection du produit : " + ex.Message);
            }
        }
    }
}
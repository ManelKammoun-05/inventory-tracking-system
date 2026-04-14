using Controller;
using Metier;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace projet
{
    public partial class AjouterBon : Form
    {
        public AjouterBon()
        {
            InitializeComponent();
            txtNum.Enabled = false;

            // Wire events pour mettre à jour le numéro quand l'utilisateur choisit un type
            rbEnt.CheckedChanged += TypeRadio_CheckedChanged;
            rbSor.CheckedChanged += TypeRadio_CheckedChanged;
        }

        private void TypeRadio_CheckedChanged(object sender, EventArgs e)
        {
            UpdateNumeroSelonType();
        }

        private void UpdateNumeroSelonType()
        {
            try
            {
                if (rbEnt.Checked)
                {
                    // Format d'aperçu : BE-MM-YY-...
                    txtNum.Text = $"BE-{DateTime.Now:MM}-{DateTime.Now:yy}-...";
                }
                else if (rbSor.Checked)
                {
                    // Format d'aperçu : BS-MM-YY-...
                    txtNum.Text = $"BS-{DateTime.Now:MM}-{DateTime.Now:yy}-...";
                }
                else
                {
                    txtNum.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur génération aperçu numéro : " + ex.Message);
                txtNum.Text = string.Empty;
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            try
            {
                var q = Convert.ToInt32(txtQuantite.Text);
                var p = Convert.ToDouble(txtPrix.Text);
                if (dtpDateBon.Value > DateTime.Now)
                {
                    MessageBox.Show("Date Invalide !");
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

                if (q <= 0)
                {
                    MessageBox.Show("Quantité invalide !");
                    return;
                }

                if (p <= 0)
                {
                    MessageBox.Show("Prix invalide !");
                    return;
                }

                string type = rbEnt.Checked ? "Entree" : "Sortie";
                Produit produit = cbProduit.SelectedItem as Produit;

                if (produit == null)
                {
                    MessageBox.Show("Erreur : Produit invalide !");
                    return;
                }

                string numero = BonController.GenererNumero(type);
                Bon bon = new Bon(numero, dtpDateBon.Value, type, q, p, produit);

                if (BonController.AddBon(bon))
                {
                    MessageBox.Show("Bon ajouté avec succès !");
                    viderChamps();
                    ListeBon listeBon = new ListeBon();
                    listeBon.Show();
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'ajout du bon (quantité insuffisante ?)");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Veuillez entrer des valeurs numériques valides pour la quantité et le prix !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur est survenue : " + ex.Message);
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

        private void AjouterBon_Load(object sender, EventArgs e)
        {
            List<Produit> produits = ProduitController.FindAll();
            cbProduit.DataSource = produits;
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNum_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
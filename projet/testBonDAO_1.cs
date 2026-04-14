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
using DAO;

namespace projet
{
    public partial class testBonDAO : Form
    {
        public testBonDAO()
        {
            InitializeComponent();
        }

        private void btnAjouter1_Click(object sender, EventArgs e)
        {
            String type = "entree";
            BonDAO bonDAO = new BonDAO();
            if (rbEnt.Checked)
            {
                Bon b = new Bon(txtNum.Text, dtpDateBon.Value, type, int.Parse(txtQuantite.Text), float.Parse(txtPrix.Text), (Produit)cbProduit.SelectedItem);
                if (bonDAO.AddBon(b))
                {
                    MessageBox.Show("Produit ajouté avec succès!");
                    testBonDAO_Load(sender, e); 

                }
                else
                {
                    MessageBox.Show("Erreur lors de l'ajout du produit.");
                }

            }
            else
            {
                type = "sortie";
                Bon b = new Bon(txtNum.Text, dtpDateBon.Value, type, int.Parse(txtQuantite.Text), float.Parse(txtPrix.Text), (Produit)cbProduit.SelectedItem);
                if (bonDAO.AddBon(b))
                {
                    MessageBox.Show("Produit ajouté avec succès!");
                    testBonDAO_Load(sender, e); 

                }
                else
                {
                    MessageBox.Show("Erreur lors de l'ajout du produit.");
                }


            }

        }



        private void testBonDAO_Load(object sender, EventArgs e)
        {
            BonDAO bonDAO = new BonDAO();
            List<Bon> bons= bonDAO.FindAll();
            //MessageBox.Show(produits.Count.ToString());
            dgvProduit1.DataSource =bons.ToArray();


        }
    }
}

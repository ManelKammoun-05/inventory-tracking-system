using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projet
{
    public partial class AjouterBon : Form
    {
        public AjouterBon()
        {
            InitializeComponent();
        }

        /*private void label1_Click(object sender, EventArgs e)
        {

        }*/

        private void btnValider_Click(object sender, EventArgs e)
        {
            if (txtNum.Text == "")
                MessageBox.Show("Le numéro du bon est obligatoire !");
            else
            {
                if (dtpDateBon.Value > DateTime.Now)
                    MessageBox.Show("Date Invalide !");
                else
                {
                    if (cbProduit.SelectedIndex == -1)
                        MessageBox.Show("Veuillez sélectionner un produit !");
                    else
                    {
                        if (!rbEnt.Checked && !rbSor.Checked)
                            MessageBox.Show("Veuillez choisir un type !");
                        else
                        {
                            if (!int.TryParse(txtQuantite.Text, out int q) || q <= 0)
                                MessageBox.Show("Quantité invalide !");
                            else
                            {
                                if (!double.TryParse(txtPrix.Text, out double p) || p <= 0)
                                    MessageBox.Show("Prix invalide !");
                                else
                                {
                                    MessageBox.Show("Bon ajouté avec succès !");
                                    viderChamps();

                                }

                            }



                        }

                    }

                }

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
            

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

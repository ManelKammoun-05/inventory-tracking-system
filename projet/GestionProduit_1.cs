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
                            MessageBox.Show("Les données sont valides !");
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
            btnModifier.Enabled = false;
            btnSupp.Enabled = false;
            btnClear.Enabled = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            viderChamps();
        }
    }
}

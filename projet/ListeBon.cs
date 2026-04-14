using Metier;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Controller;
using System.Windows.Forms;

namespace projet
{
    public partial class ListeBon : Form
    {
        public ListeBon()
        {
            InitializeComponent();
        }

        private void btnEntrer_Click(object sender, EventArgs e)
        {
            try
            {
               if (cbTypeBon.SelectedIndex == -1)
                {
                    MessageBox.Show("Sélectionnez un type");
                    return;
                }
               
                string typeSelected = cbTypeBon.SelectedItem.ToString();
               List<Bon> bons = BonController.FindAll();

                var bonsFiltres = bons.Where(b => b.Type == typeSelected).ToList();

                dgvBon.DataSource = bonsFiltres;

                txtTotBon.Text = bonsFiltres.Count.ToString(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }

        }

        private void ListeBon_Load(object sender, EventArgs e)
        {
            try
            { 

                var bons = BonController.FindAll();
                dgvBon.DataSource = bons;
               
                // afficher nombre total de bons
                txtTotBon.Text = bons.Count.ToString();
                // Remplir la ComboBox avec les types de bon
                cbTypeBon.Items.Clear();
                cbTypeBon.Items.Add("Entree");
                cbTypeBon.Items.Add("Sortie");
                cbTypeBon.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des bons : " + ex.Message);
            }
        }

        private void dgvBon_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void dgvBon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cbTypeBon_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtTotBon_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

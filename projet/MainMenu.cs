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
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }
        private void FermerTout()
        {
            foreach (Form f in this.MdiChildren)
                f.Close();
        }

        private void gérerProduitsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FermerTout();
            GestionProduit f1 = new GestionProduit();
            f1.MdiParent = this;
            f1.Show();
        }

        private void ajouterBonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FermerTout();
            AjouterBon f2 = new AjouterBon();
            f2.MdiParent = this;
            f2.Show();
        }

        private void listeDesBonsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FermerTout();
            ListeBon f3 = new ListeBon();
            f3.MdiParent = this;
            f3.Show();
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            Task.Run(() => ConnexionDB.GetInstance());
        }
    }
}

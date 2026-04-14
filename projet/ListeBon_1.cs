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
    public partial class ListeBon : Form
    {
        public ListeBon()
        {
            InitializeComponent();
        }

        private void btnEntrer_Click(object sender, EventArgs e)
        {
            if (cbTypeBon.SelectedIndex == -1)
            {
                MessageBox.Show("Selectionnez un type");

            }

        }
    }
}

namespace projet
{
    partial class MainMenu
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.gérerProduitsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ajouterBonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listeDesBonsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gérerProduitsToolStripMenuItem,
            this.ajouterBonToolStripMenuItem,
            this.listeDesBonsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(772, 29);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // gérerProduitsToolStripMenuItem
            // 
            this.gérerProduitsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gérerProduitsToolStripMenuItem.ForeColor = System.Drawing.Color.SteelBlue;
            this.gérerProduitsToolStripMenuItem.Name = "gérerProduitsToolStripMenuItem";
            this.gérerProduitsToolStripMenuItem.Size = new System.Drawing.Size(131, 25);
            this.gérerProduitsToolStripMenuItem.Text = "Gérer Produits";
            this.gérerProduitsToolStripMenuItem.Click += new System.EventHandler(this.gérerProduitsToolStripMenuItem_Click);
            // 
            // ajouterBonToolStripMenuItem
            // 
            this.ajouterBonToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ajouterBonToolStripMenuItem.ForeColor = System.Drawing.Color.SteelBlue;
            this.ajouterBonToolStripMenuItem.Name = "ajouterBonToolStripMenuItem";
            this.ajouterBonToolStripMenuItem.Size = new System.Drawing.Size(113, 25);
            this.ajouterBonToolStripMenuItem.Text = "Ajouter Bon";
            this.ajouterBonToolStripMenuItem.Click += new System.EventHandler(this.ajouterBonToolStripMenuItem_Click);
            // 
            // listeDesBonsToolStripMenuItem
            // 
            this.listeDesBonsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listeDesBonsToolStripMenuItem.ForeColor = System.Drawing.Color.SteelBlue;
            this.listeDesBonsToolStripMenuItem.Name = "listeDesBonsToolStripMenuItem";
            this.listeDesBonsToolStripMenuItem.Size = new System.Drawing.Size(128, 25);
            this.listeDesBonsToolStripMenuItem.Text = "Liste des bons";
            this.listeDesBonsToolStripMenuItem.Click += new System.EventHandler(this.listeDesBonsToolStripMenuItem_Click);
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(772, 588);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "MainMenu";
            this.Text = "Gestion Stock";
            this.Load += new System.EventHandler(this.MainMenu_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem gérerProduitsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ajouterBonToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listeDesBonsToolStripMenuItem;
    }
}


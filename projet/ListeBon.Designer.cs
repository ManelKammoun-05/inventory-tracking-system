namespace projet
{
    partial class ListeBon
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTotBon = new System.Windows.Forms.TextBox();
            this.dgvBon = new System.Windows.Forms.DataGridView();
            this.btnEntrer = new System.Windows.Forms.Button();
            this.cbTypeBon = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBon)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label1.Location = new System.Drawing.Point(252, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(289, 72);
            this.label1.TabIndex = 1;
            this.label1.Text = "Liste Des Bons";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Yi Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(57, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(187, 30);
            this.label2.TabIndex = 2;
            this.label2.Text = "Filtrer par type :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Yi Baiti", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(99, 364);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(145, 30);
            this.label3.TabIndex = 13;
            this.label3.Text = "Total Bons :";
            // 
            // txtTotBon
            // 
            this.txtTotBon.BackColor = System.Drawing.Color.SeaShell;
            this.txtTotBon.Location = new System.Drawing.Point(303, 372);
            this.txtTotBon.Name = "txtTotBon";
            this.txtTotBon.Size = new System.Drawing.Size(183, 22);
            this.txtTotBon.TabIndex = 14;
            this.txtTotBon.TextChanged += new System.EventHandler(this.txtTotBon_TextChanged);
            // 
            // dgvBon
            // 
            this.dgvBon.BackgroundColor = System.Drawing.Color.SeaShell;
            this.dgvBon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBon.GridColor = System.Drawing.Color.SeaShell;
            this.dgvBon.Location = new System.Drawing.Point(62, 159);
            this.dgvBon.Name = "dgvBon";
            this.dgvBon.RowHeadersWidth = 51;
            this.dgvBon.RowTemplate.Height = 24;
            this.dgvBon.Size = new System.Drawing.Size(671, 179);
            this.dgvBon.TabIndex = 15;
            this.dgvBon.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBon_CellContentClick);
            this.dgvBon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvBon_KeyDown);
            // 
            // btnEntrer
            // 
            this.btnEntrer.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnEntrer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrer.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnEntrer.Location = new System.Drawing.Point(316, 427);
            this.btnEntrer.Name = "btnEntrer";
            this.btnEntrer.Size = new System.Drawing.Size(160, 56);
            this.btnEntrer.TabIndex = 16;
            this.btnEntrer.Text = "Entrer";
            this.btnEntrer.UseVisualStyleBackColor = false;
            this.btnEntrer.Click += new System.EventHandler(this.btnEntrer_Click);
            // 
            // cbTypeBon
            // 
            this.cbTypeBon.BackColor = System.Drawing.Color.SeaShell;
            this.cbTypeBon.FormattingEnabled = true;
            this.cbTypeBon.Location = new System.Drawing.Point(286, 109);
            this.cbTypeBon.Name = "cbTypeBon";
            this.cbTypeBon.Size = new System.Drawing.Size(166, 24);
            this.cbTypeBon.TabIndex = 17;
            this.cbTypeBon.SelectedIndexChanged += new System.EventHandler(this.cbTypeBon_SelectedIndexChanged);
            // 
            // ListeBon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 517);
            this.Controls.Add(this.cbTypeBon);
            this.Controls.Add(this.btnEntrer);
            this.Controls.Add(this.dgvBon);
            this.Controls.Add(this.txtTotBon);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ListeBon";
            this.Text = "ListeBon";
            this.Load += new System.EventHandler(this.ListeBon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTotBon;
        private System.Windows.Forms.DataGridView dgvBon;
        private System.Windows.Forms.Button btnEntrer;
        private System.Windows.Forms.ComboBox cbTypeBon;
    }
}
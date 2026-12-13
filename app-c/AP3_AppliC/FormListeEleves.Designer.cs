namespace AP3_AppliC
{
    partial class FormListeEleves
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            dgvEleves = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            voirSesForfaitsToolStripMenuItem = new ToolStripMenuItem();
            attribuerUnForfaitToolStripMenuItem = new ToolStripMenuItem();
            archiverLélèveToolStripMenuItem = new ToolStripMenuItem();
            désarchiverLélèveToolStripMenuItem = new ToolStripMenuItem();
            modifierLélèveToolStripMenuItem = new ToolStripMenuItem();
            voirSesLeçonsÀVenirToolStripMenuItem = new ToolStripMenuItem();
            voirBilanFinancierToolStripMenuItem = new ToolStripMenuItem();
            bsEleves = new BindingSource(components);
            dgvForfaits = new DataGridView();
            bsForfaitsparEleve = new BindingSource(components);
            label2 = new Label();
            btnFermer = new Button();
            dgvLecons = new DataGridView();
            bsLeconsParEleve = new BindingSource(components);
            button1 = new Button();
            txtRecherche = new TextBox();
            lblRecherche = new Label();
            btnReinitialiserFiltres = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEleves).BeginInit();
            contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bsEleves).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvForfaits).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bsForfaitsparEleve).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLecons).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bsLeconsParEleve).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(70, 37);
            label1.Name = "label1";
            label1.Size = new Size(177, 31);
            label1.TabIndex = 0;
            label1.Text = "Liste des Elèves";
            // 
            // dgvEleves
            // 
            dgvEleves.AllowUserToAddRows = false;
            dgvEleves.AllowUserToDeleteRows = false;
            dgvEleves.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvEleves.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEleves.ContextMenuStrip = contextMenuStrip1;
            dgvEleves.Location = new Point(70, 130);
            dgvEleves.MultiSelect = false;
            dgvEleves.Name = "dgvEleves";
            dgvEleves.ReadOnly = true;
            dgvEleves.RowHeadersWidth = 51;
            dgvEleves.Size = new Size(1099, 373);
            dgvEleves.TabIndex = 1;
            dgvEleves.CellContentClick += dgvEleves_CellContentClick;
            dgvEleves.CellMouseClick += dgvEleves_CellMouseClick;
            dgvEleves.Click += dgvEleves_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { voirSesForfaitsToolStripMenuItem, attribuerUnForfaitToolStripMenuItem, archiverLélèveToolStripMenuItem, désarchiverLélèveToolStripMenuItem, modifierLélèveToolStripMenuItem, voirSesLeçonsÀVenirToolStripMenuItem, voirBilanFinancierToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(305, 172);
            // 
            // voirSesForfaitsToolStripMenuItem
            // 
            voirSesForfaitsToolStripMenuItem.Name = "voirSesForfaitsToolStripMenuItem";
            voirSesForfaitsToolStripMenuItem.Size = new Size(304, 24);
            voirSesForfaitsToolStripMenuItem.Text = "Voir ses forfaits";
            voirSesForfaitsToolStripMenuItem.Click += voirSesForfaitsToolStripMenuItem_Click;
            // 
            // attribuerUnForfaitToolStripMenuItem
            // 
            attribuerUnForfaitToolStripMenuItem.Name = "attribuerUnForfaitToolStripMenuItem";
            attribuerUnForfaitToolStripMenuItem.Size = new Size(304, 24);
            attribuerUnForfaitToolStripMenuItem.Text = "Attribuer un forfait";
            attribuerUnForfaitToolStripMenuItem.Click += attribuerUnForfaitToolStripMenuItem_Click;
            // 
            // archiverLélèveToolStripMenuItem
            //
            archiverLélèveToolStripMenuItem.Name = "archiverLélèveToolStripMenuItem";
            archiverLélèveToolStripMenuItem.Size = new Size(304, 24);
            archiverLélèveToolStripMenuItem.Text = "Archiver l'élève";
            archiverLélèveToolStripMenuItem.Click += archiverLélèveToolStripMenuItem_Click;
            //
            // désarchiverLélèveToolStripMenuItem
            //
            désarchiverLélèveToolStripMenuItem.Name = "désarchiverLélèveToolStripMenuItem";
            désarchiverLélèveToolStripMenuItem.Size = new Size(304, 24);
            désarchiverLélèveToolStripMenuItem.Text = "Désarchiver l'élève";
            désarchiverLélèveToolStripMenuItem.Click += désarchiverLélèveToolStripMenuItem_Click;
            //
            // modifierLélèveToolStripMenuItem
            // 
            modifierLélèveToolStripMenuItem.Name = "modifierLélèveToolStripMenuItem";
            modifierLélèveToolStripMenuItem.Size = new Size(304, 24);
            modifierLélèveToolStripMenuItem.Text = "Modifier l'élève";
            modifierLélèveToolStripMenuItem.Click += modifierLélèveToolStripMenuItem_Click;
            // 
            // voirSesLeçonsÀVenirToolStripMenuItem
            // 
            voirSesLeçonsÀVenirToolStripMenuItem.Name = "voirSesLeçonsÀVenirToolStripMenuItem";
            voirSesLeçonsÀVenirToolStripMenuItem.Size = new Size(304, 24);
            voirSesLeçonsÀVenirToolStripMenuItem.Text = "voir ses leçons à venir";
            voirSesLeçonsÀVenirToolStripMenuItem.Click += voirSesLeçonsÀVenirToolStripMenuItem_Click;
            // 
            // voirBilanFinancierToolStripMenuItem
            // 
            voirBilanFinancierToolStripMenuItem.Name = "voirBilanFinancierToolStripMenuItem";
            voirBilanFinancierToolStripMenuItem.Size = new Size(304, 24);
            voirBilanFinancierToolStripMenuItem.Text = "📊 Voir le bilan financier / Facture";
            voirBilanFinancierToolStripMenuItem.Click += VoirBilanFinancierToolStripMenuItem_Click;
            // 
            // dgvForfaits
            // 
            dgvForfaits.AllowUserToAddRows = false;
            dgvForfaits.AllowUserToDeleteRows = false;
            dgvForfaits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvForfaits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvForfaits.Location = new Point(669, 182);
            dgvForfaits.Name = "dgvForfaits";
            dgvForfaits.ReadOnly = true;
            dgvForfaits.RowHeadersWidth = 51;
            dgvForfaits.Size = new Size(541, 188);
            dgvForfaits.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(70, 540);
            label2.Name = "label2";
            label2.Size = new Size(680, 28);
            label2.TabIndex = 3;
            label2.Text = "click droit sur l'élève sélectionné pour voir ses forfaits ou en attribuer un.";
            // 
            // btnFermer
            // 
            btnFermer.BackColor = Color.FromArgb(214, 40, 40);
            btnFermer.FlatStyle = FlatStyle.Popup;
            btnFermer.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFermer.ForeColor = Color.White;
            btnFermer.Location = new Point(1034, 526);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(135, 57);
            btnFermer.TabIndex = 4;
            btnFermer.Text = "FERMER";
            btnFermer.UseVisualStyleBackColor = false;
            btnFermer.Click += btnFermer_Click;
            // 
            // dgvLecons
            // 
            dgvLecons.AllowUserToAddRows = false;
            dgvLecons.AllowUserToDeleteRows = false;
            dgvLecons.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvLecons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLecons.Location = new Point(669, 182);
            dgvLecons.Name = "dgvLecons";
            dgvLecons.ReadOnly = true;
            dgvLecons.RowHeadersWidth = 51;
            dgvLecons.Size = new Size(541, 188);
            dgvLecons.TabIndex = 5;
            dgvLecons.Visible = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(214, 40, 40);
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(791, 526);
            button1.Name = "button1";
            button1.Size = new Size(198, 57);
            button1.TabIndex = 6;
            button1.Text = "Voir les demandes";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtRecherche
            // 
            txtRecherche.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRecherche.Location = new Point(170, 82);
            txtRecherche.Name = "txtRecherche";
            txtRecherche.PlaceholderText = "Nom, prénom ou email...";
            txtRecherche.Size = new Size(300, 30);
            txtRecherche.TabIndex = 8;
            txtRecherche.TextChanged += TxtRecherche_TextChanged;
            // 
            // lblRecherche
            // 
            lblRecherche.AutoSize = true;
            lblRecherche.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRecherche.ForeColor = Color.White;
            lblRecherche.Location = new Point(70, 85);
            lblRecherche.Name = "lblRecherche";
            lblRecherche.Size = new Size(98, 23);
            lblRecherche.TabIndex = 7;
            lblRecherche.Text = "Recherche :";
            // 
            // btnReinitialiserFiltres
            // 
            btnReinitialiserFiltres.BackColor = Color.FromArgb(108, 117, 125);
            btnReinitialiserFiltres.FlatStyle = FlatStyle.Flat;
            btnReinitialiserFiltres.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReinitialiserFiltres.ForeColor = Color.White;
            btnReinitialiserFiltres.Location = new Point(490, 80);
            btnReinitialiserFiltres.Name = "btnReinitialiserFiltres";
            btnReinitialiserFiltres.Size = new Size(150, 35);
            btnReinitialiserFiltres.TabIndex = 10;
            btnReinitialiserFiltres.Text = "Réinitialiser";
            btnReinitialiserFiltres.UseVisualStyleBackColor = false;
            btnReinitialiserFiltres.Click += BtnReinitialiserFiltres_Click;
            // 
            // FormListeEleves
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(1254, 715);
            Controls.Add(btnReinitialiserFiltres);
            Controls.Add(txtRecherche);
            Controls.Add(lblRecherche);
            Controls.Add(button1);
            Controls.Add(dgvLecons);
            Controls.Add(btnFermer);
            Controls.Add(label2);
            Controls.Add(dgvForfaits);
            Controls.Add(dgvEleves);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormListeEleves";
            Text = "Liste des Elèves";
            Load += FormListeEleves_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEleves).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)bsEleves).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvForfaits).EndInit();
            ((System.ComponentModel.ISupportInitialize)bsForfaitsparEleve).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLecons).EndInit();
            ((System.ComponentModel.ISupportInitialize)bsLeconsParEleve).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvEleves;
        private BindingSource bsEleves;
        private DataGridView dgvForfaits;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem voirSesForfaitsToolStripMenuItem;
        private BindingSource bsForfaitsparEleve;
        private Label label2;
        private Button btnFermer;
        private ToolStripMenuItem attribuerUnForfaitToolStripMenuItem;
        private ToolStripMenuItem archiverLélèveToolStripMenuItem;
        private ToolStripMenuItem désarchiverLélèveToolStripMenuItem;
        private ToolStripMenuItem modifierLélèveToolStripMenuItem;
        private ToolStripMenuItem voirBilanFinancierToolStripMenuItem;
        private ToolStripMenuItem voirSesLeçonsÀVenirToolStripMenuItem;
        private DataGridView dgvLecons;
        private BindingSource bsLeconsParEleve;
        private Button button1;
        private TextBox txtRecherche;
        private Label lblRecherche;
        private Button btnReinitialiserFiltres;
    }
}
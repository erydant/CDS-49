namespace AP3_AppliC
{
    partial class FormInscriptionEleve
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
            btnFermer = new Button();
            labelTitre = new Label();
            btnAjouter = new Button();
            gbInfos = new GroupBox();
            label2 = new Label();
            cblForfaits = new CheckedListBox();
            dtpNaissance = new DateTimePicker();
            tbTel = new TextBox();
            labelPrixHoraire = new Label();
            labelNbHeure = new Label();
            tbEmail = new TextBox();
            tbPrenom = new TextBox();
            tbNom = new TextBox();
            lblEmail = new Label();
            lblPrenom = new Label();
            lblNom = new Label();
            bsForfaits = new BindingSource(components);
            gbInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bsForfaits).BeginInit();
            SuspendLayout();
            // 
            // btnFermer
            // 
            btnFermer.BackColor = Color.FromArgb(214, 40, 40);
            btnFermer.FlatStyle = FlatStyle.Popup;
            btnFermer.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFermer.ForeColor = Color.White;
            btnFermer.Location = new Point(915, 572);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(135, 57);
            btnFermer.TabIndex = 13;
            btnFermer.Text = "FERMER";
            btnFermer.UseVisualStyleBackColor = false;
            btnFermer.Click += btnFermer_Click;
            // 
            // labelTitre
            // 
            labelTitre.AutoSize = true;
            labelTitre.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitre.ForeColor = Color.White;
            labelTitre.Location = new Point(555, 81);
            labelTitre.Name = "labelTitre";
            labelTitre.Size = new Size(246, 31);
            labelTitre.TabIndex = 12;
            labelTitre.Text = "Inscription d'un élève";
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.FromArgb(214, 40, 40);
            btnAjouter.FlatStyle = FlatStyle.Popup;
            btnAjouter.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAjouter.ForeColor = SystemColors.ControlLightLight;
            btnAjouter.Location = new Point(267, 572);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(140, 57);
            btnAjouter.TabIndex = 11;
            btnAjouter.Text = "AJOUTER";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // gbInfos
            // 
            gbInfos.Controls.Add(label2);
            gbInfos.Controls.Add(cblForfaits);
            gbInfos.Controls.Add(dtpNaissance);
            gbInfos.Controls.Add(tbTel);
            gbInfos.Controls.Add(labelPrixHoraire);
            gbInfos.Controls.Add(labelNbHeure);
            gbInfos.Controls.Add(tbEmail);
            gbInfos.Controls.Add(tbPrenom);
            gbInfos.Controls.Add(tbNom);
            gbInfos.Controls.Add(lblEmail);
            gbInfos.Controls.Add(lblPrenom);
            gbInfos.Controls.Add(lblNom);
            gbInfos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbInfos.ForeColor = Color.White;
            gbInfos.Location = new Point(267, 138);
            gbInfos.Name = "gbInfos";
            gbInfos.Size = new Size(783, 410);
            gbInfos.TabIndex = 10;
            gbInfos.TabStop = false;
            gbInfos.Text = "Informations sur un élève";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(29, 306);
            label2.Name = "label2";
            label2.Size = new Size(139, 23);
            label2.TabIndex = 15;
            label2.Text = "Listes des forfaits";
            // 
            // cblForfaits
            // 
            cblForfaits.FormattingEnabled = true;
            cblForfaits.Location = new Point(214, 306);
            cblForfaits.Name = "cblForfaits";
            cblForfaits.Size = new Size(354, 79);
            cblForfaits.TabIndex = 13;
            // 
            // dtpNaissance
            // 
            dtpNaissance.Location = new Point(214, 191);
            dtpNaissance.Name = "dtpNaissance";
            dtpNaissance.Size = new Size(354, 30);
            dtpNaissance.TabIndex = 12;
            // 
            // tbTel
            // 
            tbTel.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbTel.Location = new Point(214, 249);
            tbTel.Name = "tbTel";
            tbTel.Size = new Size(354, 30);
            tbTel.TabIndex = 11;
            // 
            // labelPrixHoraire
            // 
            labelPrixHoraire.AutoSize = true;
            labelPrixHoraire.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPrixHoraire.Location = new Point(29, 249);
            labelPrixHoraire.Name = "labelPrixHoraire";
            labelPrixHoraire.Size = new Size(179, 23);
            labelPrixHoraire.TabIndex = 10;
            labelPrixHoraire.Text = "Numéro de téléphone";
            // 
            // labelNbHeure
            // 
            labelNbHeure.AutoSize = true;
            labelNbHeure.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNbHeure.Location = new Point(29, 191);
            labelNbHeure.Name = "labelNbHeure";
            labelNbHeure.Size = new Size(148, 23);
            labelNbHeure.TabIndex = 8;
            labelNbHeure.Text = "Date de naissance";
            // 
            // tbEmail
            // 
            tbEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbEmail.Location = new Point(214, 132);
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(354, 30);
            tbEmail.TabIndex = 5;
            // 
            // tbPrenom
            // 
            tbPrenom.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbPrenom.Location = new Point(214, 81);
            tbPrenom.Name = "tbPrenom";
            tbPrenom.Size = new Size(354, 30);
            tbPrenom.TabIndex = 4;
            // 
            // tbNom
            // 
            tbNom.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbNom.Location = new Point(214, 31);
            tbNom.Name = "tbNom";
            tbNom.Size = new Size(354, 30);
            tbNom.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(29, 132);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(51, 23);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email";
            // 
            // lblPrenom
            // 
            lblPrenom.AutoSize = true;
            lblPrenom.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrenom.Location = new Point(29, 81);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(70, 23);
            lblPrenom.TabIndex = 1;
            lblPrenom.Text = "Prénom";
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNom.Location = new Point(29, 34);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(48, 23);
            lblNom.TabIndex = 0;
            lblNom.Text = "Nom";
            // 
            // FormInscriptionEleve
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(1193, 668);
            Controls.Add(btnFermer);
            Controls.Add(labelTitre);
            Controls.Add(btnAjouter);
            Controls.Add(gbInfos);
            Name = "FormInscriptionEleve";
            Text = "FormInscriptionEleve";
            Load += FormInscriptionEleve_Load;
            gbInfos.ResumeLayout(false);
            gbInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bsForfaits).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnFermer;
        private Label labelTitre;
        private Button btnAjouter;
        private GroupBox gbInfos;
        private TextBox tbTel;
        private Label labelPrixHoraire;
        private Label labelNbHeure;
        private TextBox tbEmail;
        private TextBox tbPrenom;
        private TextBox tbNom;
        private Label lblEmail;
        private Label lblPrenom;
        private Label lblNom;
        private DateTimePicker dtpNaissance;
        private CheckedListBox cblForfaits;
        private Label label2;
        private BindingSource bsForfaits;
    }
}
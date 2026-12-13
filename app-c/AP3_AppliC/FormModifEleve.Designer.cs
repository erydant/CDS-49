namespace AP3_AppliC
{
    partial class FormModifEleve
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
            labelTitre = new Label();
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
            btnModifier = new Button();
            btnAnnuler = new Button();
            gbInfos.SuspendLayout();
            SuspendLayout();
            // 
            // labelTitre
            // 
            labelTitre.AutoSize = true;
            labelTitre.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitre.ForeColor = Color.White;
            labelTitre.Location = new Point(459, 37);
            labelTitre.Name = "labelTitre";
            labelTitre.Size = new Size(270, 31);
            labelTitre.TabIndex = 14;
            labelTitre.Text = "Modification d'un élève";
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
            gbInfos.Location = new Point(203, 93);
            gbInfos.Name = "gbInfos";
            gbInfos.Size = new Size(783, 410);
            gbInfos.TabIndex = 13;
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
            // btnModifier
            // 
            btnModifier.BackColor = Color.FromArgb(214, 40, 40);
            btnModifier.FlatStyle = FlatStyle.Popup;
            btnModifier.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModifier.ForeColor = SystemColors.ControlLightLight;
            btnModifier.Location = new Point(203, 542);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(140, 57);
            btnModifier.TabIndex = 15;
            btnModifier.Text = "MODIFIER";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.BackColor = Color.FromArgb(214, 40, 40);
            btnAnnuler.FlatStyle = FlatStyle.Popup;
            btnAnnuler.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnnuler.ForeColor = SystemColors.ControlLightLight;
            btnAnnuler.Location = new Point(846, 542);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(140, 57);
            btnAnnuler.TabIndex = 16;
            btnAnnuler.Text = "ANNULER";
            btnAnnuler.UseVisualStyleBackColor = false;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // FormModifEleve
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(1193, 668);
            Controls.Add(btnAnnuler);
            Controls.Add(btnModifier);
            Controls.Add(labelTitre);
            Controls.Add(gbInfos);
            Name = "FormModifEleve";
            Text = "Modification d'un élève";
            Load += FormModifEleve_Load;
            gbInfos.ResumeLayout(false);
            gbInfos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitre;
        private GroupBox gbInfos;
        private Label label2;
        private CheckedListBox cblForfaits;
        private DateTimePicker dtpNaissance;
        private TextBox tbTel;
        private Label labelPrixHoraire;
        private Label labelNbHeure;
        private TextBox tbEmail;
        private TextBox tbPrenom;
        private TextBox tbNom;
        private Label lblEmail;
        private Label lblPrenom;
        private Label lblNom;
        private Button btnModifier;
        private Button btnAnnuler;
    }
}
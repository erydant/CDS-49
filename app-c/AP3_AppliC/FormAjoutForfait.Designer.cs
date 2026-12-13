namespace AP3_AppliC
{
    partial class FormAjoutForfait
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
            gbInfos = new GroupBox();
            tbPrixHoraire = new TextBox();
            labelPrixHoraire = new Label();
            tbNbHeure = new TextBox();
            labelNbHeure = new Label();
            tbPrixForfait = new TextBox();
            labelPrixForfait = new Label();
            tbContenue = new TextBox();
            tbDescription = new TextBox();
            tbLibelle = new TextBox();
            labelContenue = new Label();
            labelDesc = new Label();
            labelLibelle = new Label();
            btnAjouter = new Button();
            labelTitre = new Label();
            btnFermer = new Button();
            gbInfos.SuspendLayout();
            SuspendLayout();
            // 
            // gbInfos
            // 
            gbInfos.Controls.Add(tbPrixHoraire);
            gbInfos.Controls.Add(labelPrixHoraire);
            gbInfos.Controls.Add(tbNbHeure);
            gbInfos.Controls.Add(labelNbHeure);
            gbInfos.Controls.Add(tbPrixForfait);
            gbInfos.Controls.Add(labelPrixForfait);
            gbInfos.Controls.Add(tbContenue);
            gbInfos.Controls.Add(tbDescription);
            gbInfos.Controls.Add(tbLibelle);
            gbInfos.Controls.Add(labelContenue);
            gbInfos.Controls.Add(labelDesc);
            gbInfos.Controls.Add(labelLibelle);
            gbInfos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbInfos.ForeColor = Color.White;
            gbInfos.Location = new Point(213, 119);
            gbInfos.Name = "gbInfos";
            gbInfos.Size = new Size(783, 353);
            gbInfos.TabIndex = 5;
            gbInfos.TabStop = false;
            gbInfos.Text = "Informations sur un forfait";
            // 
            // tbPrixHoraire
            // 
            tbPrixHoraire.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbPrixHoraire.Location = new Point(214, 297);
            tbPrixHoraire.Name = "tbPrixHoraire";
            tbPrixHoraire.Size = new Size(354, 30);
            tbPrixHoraire.TabIndex = 11;
            // 
            // labelPrixHoraire
            // 
            labelPrixHoraire.AutoSize = true;
            labelPrixHoraire.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPrixHoraire.Location = new Point(68, 297);
            labelPrixHoraire.Name = "labelPrixHoraire";
            labelPrixHoraire.Size = new Size(97, 23);
            labelPrixHoraire.TabIndex = 10;
            labelPrixHoraire.Text = "prix horaire";
            // 
            // tbNbHeure
            // 
            tbNbHeure.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbNbHeure.Location = new Point(214, 239);
            tbNbHeure.Name = "tbNbHeure";
            tbNbHeure.Size = new Size(354, 30);
            tbNbHeure.TabIndex = 9;
            // 
            // labelNbHeure
            // 
            labelNbHeure.AutoSize = true;
            labelNbHeure.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNbHeure.Location = new Point(68, 239);
            labelNbHeure.Name = "labelNbHeure";
            labelNbHeure.Size = new Size(140, 23);
            labelNbHeure.TabIndex = 8;
            labelNbHeure.Text = "nombre d'heures";
            // 
            // tbPrixForfait
            // 
            tbPrixForfait.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbPrixForfait.Location = new Point(214, 184);
            tbPrixForfait.Name = "tbPrixForfait";
            tbPrixForfait.Size = new Size(354, 30);
            tbPrixForfait.TabIndex = 7;
            // 
            // labelPrixForfait
            // 
            labelPrixForfait.AutoSize = true;
            labelPrixForfait.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPrixForfait.Location = new Point(74, 184);
            labelPrixForfait.Name = "labelPrixForfait";
            labelPrixForfait.Size = new Size(88, 23);
            labelPrixForfait.TabIndex = 6;
            labelPrixForfait.Text = "prix forfait";
            // 
            // tbContenue
            // 
            tbContenue.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbContenue.Location = new Point(214, 132);
            tbContenue.Name = "tbContenue";
            tbContenue.Size = new Size(354, 30);
            tbContenue.TabIndex = 5;
            // 
            // tbDescription
            // 
            tbDescription.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbDescription.Location = new Point(214, 81);
            tbDescription.Name = "tbDescription";
            tbDescription.Size = new Size(354, 30);
            tbDescription.TabIndex = 4;
            // 
            // tbLibelle
            // 
            tbLibelle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbLibelle.Location = new Point(214, 31);
            tbLibelle.Name = "tbLibelle";
            tbLibelle.Size = new Size(354, 30);
            tbLibelle.TabIndex = 3;
            tbLibelle.TextChanged += tbLibelle_TextChanged;
            // 
            // labelContenue
            // 
            labelContenue.AutoSize = true;
            labelContenue.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelContenue.Location = new Point(68, 132);
            labelContenue.Name = "labelContenue";
            labelContenue.Size = new Size(73, 23);
            labelContenue.TabIndex = 2;
            labelContenue.Text = "contenu";
            // 
            // labelDesc
            // 
            labelDesc.AutoSize = true;
            labelDesc.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDesc.Location = new Point(68, 81);
            labelDesc.Name = "labelDesc";
            labelDesc.Size = new Size(94, 23);
            labelDesc.TabIndex = 1;
            labelDesc.Text = "description";
            // 
            // labelLibelle
            // 
            labelLibelle.AutoSize = true;
            labelLibelle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLibelle.Location = new Point(68, 31);
            labelLibelle.Name = "labelLibelle";
            labelLibelle.Size = new Size(54, 23);
            labelLibelle.TabIndex = 0;
            labelLibelle.Text = "libelle";
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.FromArgb(214, 40, 40);
            btnAjouter.FlatStyle = FlatStyle.Popup;
            btnAjouter.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAjouter.ForeColor = SystemColors.ControlLightLight;
            btnAjouter.Location = new Point(213, 494);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(140, 57);
            btnAjouter.TabIndex = 7;
            btnAjouter.Text = "AJOUTER";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // labelTitre
            // 
            labelTitre.AutoSize = true;
            labelTitre.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitre.ForeColor = Color.White;
            labelTitre.Location = new Point(505, 45);
            labelTitre.Name = "labelTitre";
            labelTitre.Size = new Size(205, 31);
            labelTitre.TabIndex = 8;
            labelTitre.Text = "Ajout d'un forfait";
            // 
            // btnFermer
            // 
            btnFermer.BackColor = Color.FromArgb(214, 40, 40);
            btnFermer.FlatStyle = FlatStyle.Popup;
            btnFermer.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFermer.ForeColor = Color.White;
            btnFermer.Location = new Point(861, 494);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(135, 57);
            btnFermer.TabIndex = 9;
            btnFermer.Text = "FERMER";
            btnFermer.UseVisualStyleBackColor = false;
            btnFermer.Click += btnFermer_Click;
            // 
            // FormAjoutForfait
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(1193, 668);
            Controls.Add(btnFermer);
            Controls.Add(labelTitre);
            Controls.Add(btnAjouter);
            Controls.Add(gbInfos);
            ForeColor = Color.Black;
            Name = "FormAjoutForfait";
            Text = "FormAjoutForfait";
            Load += FormAjoutForfait_Load;
            gbInfos.ResumeLayout(false);
            gbInfos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbInfos;
        private TextBox tbContenue;
        private TextBox tbDescription;
        private TextBox tbLibelle;
        private Label labelContenue;
        private Label labelDesc;
        private Label labelLibelle;
        private Button btnAjouter;
        private TextBox tbPrixHoraire;
        private Label labelPrixHoraire;
        private TextBox tbNbHeure;
        private Label labelNbHeure;
        private TextBox tbPrixForfait;
        private Label labelPrixForfait;
        private Label labelTitre;
        private Button btnFermer;
    }
}
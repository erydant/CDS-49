namespace AP3_AppliC
{
    partial class GestionVehicules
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
            btnAction = new Button();
            btnFermer = new Button();
            gbInfos = new GroupBox();
            tbPhotoUrl = new TextBox();
            cbManuel = new ComboBox();
            btnChoisirPhoto = new Button();
            lblManuel = new Label();
            tbMarque = new TextBox();
            tbImmat = new TextBox();
            tbNbPassager = new TextBox();
            lblMarque = new Label();
            lblImmat = new Label();
            lblNbPassager = new Label();
            cbListeVehicules = new ComboBox();
            lblVehicule = new Label();
            bsVehicule = new BindingSource(components);
            cbVarchiver = new ComboBox();
            lblV = new Label();
            lblVarchiver = new Label();
            pbPhotoVehicule = new PictureBox();
            gbInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bsVehicule).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPhotoVehicule).BeginInit();
            SuspendLayout();
            // 
            // btnAction
            // 
            btnAction.BackColor = Color.FromArgb(214, 40, 40);
            btnAction.FlatStyle = FlatStyle.Popup;
            btnAction.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAction.ForeColor = Color.White;
            btnAction.Location = new Point(122, 550);
            btnAction.Name = "btnAction";
            btnAction.Size = new Size(140, 57);
            btnAction.TabIndex = 11;
            btnAction.Text = "AJOUTER";
            btnAction.UseVisualStyleBackColor = false;
            btnAction.Click += btnAction_Click;
            // 
            // btnFermer
            // 
            btnFermer.BackColor = Color.FromArgb(214, 40, 40);
            btnFermer.FlatStyle = FlatStyle.Popup;
            btnFermer.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFermer.ForeColor = Color.White;
            btnFermer.Location = new Point(772, 550);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(135, 57);
            btnFermer.TabIndex = 10;
            btnFermer.Text = "FERMER";
            btnFermer.UseVisualStyleBackColor = false;
            btnFermer.Click += btnFermer_Click;
            // 
            // gbInfos
            // 
            gbInfos.BackColor = Color.FromArgb(43, 43, 45);
            gbInfos.Controls.Add(tbPhotoUrl);
            gbInfos.Controls.Add(cbManuel);
            gbInfos.Controls.Add(btnChoisirPhoto);
            gbInfos.Controls.Add(lblManuel);
            gbInfos.Controls.Add(tbMarque);
            gbInfos.Controls.Add(tbImmat);
            gbInfos.Controls.Add(tbNbPassager);
            gbInfos.Controls.Add(lblMarque);
            gbInfos.Controls.Add(lblImmat);
            gbInfos.Controls.Add(lblNbPassager);
            gbInfos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbInfos.ForeColor = Color.White;
            gbInfos.Location = new Point(122, 215);
            gbInfos.Name = "gbInfos";
            gbInfos.Size = new Size(785, 314);
            gbInfos.TabIndex = 9;
            gbInfos.TabStop = false;
            gbInfos.Text = "Informations sur un véhicule";
            gbInfos.Visible = false;
            // 
            // tbPhotoUrl
            // 
            tbPhotoUrl.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbPhotoUrl.Location = new Point(268, 258);
            tbPhotoUrl.Name = "tbPhotoUrl";
            tbPhotoUrl.Size = new Size(449, 30);
            tbPhotoUrl.TabIndex = 15;
            // 
            // cbManuel
            // 
            cbManuel.DropDownStyle = ComboBoxStyle.DropDownList;
            cbManuel.FormattingEnabled = true;
            cbManuel.Location = new Point(267, 209);
            cbManuel.Name = "cbManuel";
            cbManuel.Size = new Size(450, 31);
            cbManuel.TabIndex = 7;
            // 
            // btnChoisirPhoto
            // 
            btnChoisirPhoto.BackColor = Color.FromArgb(214, 40, 40);
            btnChoisirPhoto.ForeColor = Color.White;
            btnChoisirPhoto.Location = new Point(68, 255);
            btnChoisirPhoto.Name = "btnChoisirPhoto";
            btnChoisirPhoto.Size = new Size(157, 35);
            btnChoisirPhoto.TabIndex = 14;
            btnChoisirPhoto.Text = "choisir une photo";
            btnChoisirPhoto.UseVisualStyleBackColor = false;
            btnChoisirPhoto.Click += btnChoisirPhoto_Click_1;
            // 
            // lblManuel
            // 
            lblManuel.AutoSize = true;
            lblManuel.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblManuel.Location = new Point(68, 212);
            lblManuel.Name = "lblManuel";
            lblManuel.Size = new Size(72, 23);
            lblManuel.TabIndex = 6;
            lblManuel.Text = "manuel ";
            // 
            // tbMarque
            // 
            tbMarque.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbMarque.Location = new Point(267, 155);
            tbMarque.Name = "tbMarque";
            tbMarque.Size = new Size(450, 30);
            tbMarque.TabIndex = 5;
            // 
            // tbImmat
            // 
            tbImmat.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbImmat.Location = new Point(267, 94);
            tbImmat.Name = "tbImmat";
            tbImmat.Size = new Size(450, 30);
            tbImmat.TabIndex = 4;
            // 
            // tbNbPassager
            // 
            tbNbPassager.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbNbPassager.Location = new Point(267, 38);
            tbNbPassager.Name = "tbNbPassager";
            tbNbPassager.Size = new Size(450, 30);
            tbNbPassager.TabIndex = 3;
            // 
            // lblMarque
            // 
            lblMarque.AutoSize = true;
            lblMarque.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMarque.Location = new Point(68, 158);
            lblMarque.Name = "lblMarque";
            lblMarque.Size = new Size(69, 23);
            lblMarque.TabIndex = 2;
            lblMarque.Text = "Marque";
            // 
            // lblImmat
            // 
            lblImmat.AutoSize = true;
            lblImmat.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblImmat.Location = new Point(68, 101);
            lblImmat.Name = "lblImmat";
            lblImmat.Size = new Size(130, 23);
            lblImmat.TabIndex = 1;
            lblImmat.Text = "immatriculation";
            // 
            // lblNbPassager
            // 
            lblNbPassager.AutoSize = true;
            lblNbPassager.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNbPassager.Location = new Point(68, 38);
            lblNbPassager.Name = "lblNbPassager";
            lblNbPassager.Size = new Size(176, 23);
            lblNbPassager.TabIndex = 0;
            lblNbPassager.Text = "Nombre de passagers";
            // 
            // cbListeVehicules
            // 
            cbListeVehicules.BackColor = Color.White;
            cbListeVehicules.DropDownStyle = ComboBoxStyle.DropDownList;
            cbListeVehicules.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbListeVehicules.FormattingEnabled = true;
            cbListeVehicules.Location = new Point(122, 155);
            cbListeVehicules.Name = "cbListeVehicules";
            cbListeVehicules.Size = new Size(376, 36);
            cbListeVehicules.TabIndex = 8;
            cbListeVehicules.SelectedIndexChanged += cbListeVehicules_SelectedIndexChanged;
            // 
            // lblVehicule
            // 
            lblVehicule.AutoSize = true;
            lblVehicule.BackColor = Color.FromArgb(43, 43, 45);
            lblVehicule.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVehicule.ForeColor = Color.White;
            lblVehicule.Location = new Point(121, 63);
            lblVehicule.Name = "lblVehicule";
            lblVehicule.Size = new Size(245, 31);
            lblVehicule.TabIndex = 7;
            lblVehicule.Text = "Gestion des Véhicules";
            // 
            // cbVarchiver
            // 
            cbVarchiver.BackColor = Color.White;
            cbVarchiver.DropDownStyle = ComboBoxStyle.DropDownList;
            cbVarchiver.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbVarchiver.FormattingEnabled = true;
            cbVarchiver.Location = new Point(560, 155);
            cbVarchiver.Name = "cbVarchiver";
            cbVarchiver.Size = new Size(347, 36);
            cbVarchiver.TabIndex = 12;
            // 
            // lblV
            // 
            lblV.AutoSize = true;
            lblV.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblV.ForeColor = Color.White;
            lblV.Location = new Point(122, 119);
            lblV.Name = "lblV";
            lblV.Size = new Size(182, 23);
            lblV.TabIndex = 8;
            lblV.Text = "Véhicules non archivés";
            // 
            // lblVarchiver
            // 
            lblVarchiver.AutoSize = true;
            lblVarchiver.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVarchiver.ForeColor = Color.White;
            lblVarchiver.Location = new Point(560, 119);
            lblVarchiver.Name = "lblVarchiver";
            lblVarchiver.Size = new Size(147, 23);
            lblVarchiver.TabIndex = 13;
            lblVarchiver.Text = "Véhicules archivés";
            // 
            // pbPhotoVehicule
            // 
            pbPhotoVehicule.Location = new Point(950, 224);
            pbPhotoVehicule.Name = "pbPhotoVehicule";
            pbPhotoVehicule.Size = new Size(277, 305);
            pbPhotoVehicule.SizeMode = PictureBoxSizeMode.Zoom;
            pbPhotoVehicule.TabIndex = 8;
            pbPhotoVehicule.TabStop = false;
            pbPhotoVehicule.Visible = false;
            // 
            // GestionVehicules
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(1274, 669);
            Controls.Add(pbPhotoVehicule);
            Controls.Add(lblVarchiver);
            Controls.Add(lblV);
            Controls.Add(cbVarchiver);
            Controls.Add(btnAction);
            Controls.Add(btnFermer);
            Controls.Add(gbInfos);
            Controls.Add(cbListeVehicules);
            Controls.Add(lblVehicule);
            Name = "GestionVehicules";
            Text = "GestionVehicules";
            Load += GestionVehicules_Load;
            gbInfos.ResumeLayout(false);
            gbInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bsVehicule).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPhotoVehicule).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAction;
        private Button btnFermer;
        private GroupBox gbInfos;
        private TextBox tbMarque;
        private TextBox tbImmat;
        private TextBox tbNbPassager;
        private Label lblMarque;
        private Label lblImmat;
        private Label lblNbPassager;
        private ComboBox cbListeVehicules;
        private Label lblVehicule;
        private Label lblManuel;
        private BindingSource bsVehicule;
        private ComboBox cbManuel;
        private ComboBox cbVarchiver;
        private Label lblV;
        private Label lblVarchiver;
        private PictureBox pbPhotoVehicule;
        private TextBox tbPhotoUrl;
        private Button btnChoisirPhoto;
    }
}
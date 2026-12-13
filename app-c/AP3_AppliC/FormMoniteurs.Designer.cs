namespace AP3_AppliC
{
    partial class FormMoniteurs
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
            cbListeMoniteurs = new ComboBox();
            bsMoniteurs = new BindingSource(components);
            gbInfos = new GroupBox();
            tbPhotoUrl = new TextBox();
            btnChoisirPhoto = new Button();
            tbEmail = new TextBox();
            tbPrenom = new TextBox();
            tbNom = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            pbPhotoProfil = new PictureBox();
            btnFermer = new Button();
            btnAction = new Button();
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)bsMoniteurs).BeginInit();
            gbInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbPhotoProfil).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(189, 34);
            label1.Name = "label1";
            label1.Size = new Size(255, 31);
            label1.TabIndex = 2;
            label1.Text = "Gestion des Moniteurs";
            // 
            // cbListeMoniteurs
            // 
            cbListeMoniteurs.DropDownStyle = ComboBoxStyle.DropDownList;
            cbListeMoniteurs.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbListeMoniteurs.FormattingEnabled = true;
            cbListeMoniteurs.Location = new Point(189, 95);
            cbListeMoniteurs.Name = "cbListeMoniteurs";
            cbListeMoniteurs.Size = new Size(580, 36);
            cbListeMoniteurs.TabIndex = 3;
            cbListeMoniteurs.SelectedIndexChanged += cbListeMoniteurs_SelectedIndexChanged;
            // 
            // bsMoniteurs
            // 
            bsMoniteurs.CurrentChanged += bsMoniteurs_CurrentChanged;
            // 
            // gbInfos
            // 
            gbInfos.Controls.Add(tbPhotoUrl);
            gbInfos.Controls.Add(btnChoisirPhoto);
            gbInfos.Controls.Add(tbEmail);
            gbInfos.Controls.Add(tbPrenom);
            gbInfos.Controls.Add(tbNom);
            gbInfos.Controls.Add(label4);
            gbInfos.Controls.Add(label3);
            gbInfos.Controls.Add(label2);
            gbInfos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbInfos.ForeColor = Color.White;
            gbInfos.Location = new Point(189, 181);
            gbInfos.Name = "gbInfos";
            gbInfos.Size = new Size(580, 288);
            gbInfos.TabIndex = 4;
            gbInfos.TabStop = false;
            gbInfos.Text = "Informations sur un moniteur";
            gbInfos.Visible = false;
            // 
            // tbPhotoUrl
            // 
            tbPhotoUrl.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbPhotoUrl.Location = new Point(197, 218);
            tbPhotoUrl.Name = "tbPhotoUrl";
            tbPhotoUrl.Size = new Size(354, 30);
            tbPhotoUrl.TabIndex = 8;
            // 
            // btnChoisirPhoto
            // 
            btnChoisirPhoto.BackColor = Color.FromArgb(214, 40, 40);
            btnChoisirPhoto.ForeColor = Color.White;
            btnChoisirPhoto.Location = new Point(16, 215);
            btnChoisirPhoto.Name = "btnChoisirPhoto";
            btnChoisirPhoto.Size = new Size(157, 35);
            btnChoisirPhoto.TabIndex = 6;
            btnChoisirPhoto.Text = "choisir une photo";
            btnChoisirPhoto.UseVisualStyleBackColor = false;
            btnChoisirPhoto.Click += btnChoisirPhoto_Click_1;
            // 
            // tbEmail
            // 
            tbEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbEmail.Location = new Point(197, 158);
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(354, 30);
            tbEmail.TabIndex = 5;
            // 
            // tbPrenom
            // 
            tbPrenom.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbPrenom.Location = new Point(197, 101);
            tbPrenom.Name = "tbPrenom";
            tbPrenom.Size = new Size(354, 30);
            tbPrenom.TabIndex = 4;
            // 
            // tbNom
            // 
            tbNom.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbNom.Location = new Point(197, 38);
            tbNom.Name = "tbNom";
            tbNom.Size = new Size(354, 30);
            tbNom.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(68, 158);
            label4.Name = "label4";
            label4.Size = new Size(51, 23);
            label4.TabIndex = 2;
            label4.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(68, 101);
            label3.Name = "label3";
            label3.Size = new Size(70, 23);
            label3.TabIndex = 1;
            label3.Text = "Prénom";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(68, 38);
            label2.Name = "label2";
            label2.Size = new Size(48, 23);
            label2.TabIndex = 0;
            label2.Text = "Nom";
            // 
            // pbPhotoProfil
            // 
            pbPhotoProfil.Location = new Point(801, 190);
            pbPhotoProfil.Name = "pbPhotoProfil";
            pbPhotoProfil.Size = new Size(277, 279);
            pbPhotoProfil.TabIndex = 7;
            pbPhotoProfil.TabStop = false;
            // 
            // btnFermer
            // 
            btnFermer.BackColor = Color.FromArgb(214, 40, 40);
            btnFermer.FlatStyle = FlatStyle.Popup;
            btnFermer.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFermer.ForeColor = Color.White;
            btnFermer.Location = new Point(634, 491);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(135, 57);
            btnFermer.TabIndex = 5;
            btnFermer.Text = "FERMER";
            btnFermer.UseVisualStyleBackColor = false;
            btnFermer.Click += btnFermer_Click;
            // 
            // btnAction
            // 
            btnAction.BackColor = Color.FromArgb(214, 40, 40);
            btnAction.FlatStyle = FlatStyle.Popup;
            btnAction.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAction.ForeColor = Color.White;
            btnAction.Location = new Point(189, 491);
            btnAction.Name = "btnAction";
            btnAction.Size = new Size(140, 57);
            btnAction.TabIndex = 6;
            btnAction.Text = "AJOUTER";
            btnAction.UseVisualStyleBackColor = false;
            btnAction.Click += btnAction_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // FormMoniteurs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(1211, 715);
            Controls.Add(btnAction);
            Controls.Add(pbPhotoProfil);
            Controls.Add(btnFermer);
            Controls.Add(gbInfos);
            Controls.Add(cbListeMoniteurs);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormMoniteurs";
            Text = "FormMoniteurs";
            Load += FormMoniteurs_Load;
            ((System.ComponentModel.ISupportInitialize)bsMoniteurs).EndInit();
            gbInfos.ResumeLayout(false);
            gbInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbPhotoProfil).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cbListeMoniteurs;
        private BindingSource bsMoniteurs;
        private GroupBox gbInfos;
        private Button btnFermer;
        private TextBox tbEmail;
        private TextBox tbPrenom;
        private TextBox tbNom;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnAction;
        private OpenFileDialog openFileDialog1;
        private Button btnChoisirPhoto;
        private PictureBox pbPhotoProfil;
        private TextBox tbPhotoUrl;
    }
}
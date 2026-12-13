namespace AP3_AppliC
{
    partial class FormConnexion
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
            btnTogglePassword = new Button();
            tbMdp = new TextBox();
            tbLogin = new TextBox();
            labelDesc = new Label();
            labelLibelle = new Label();
            btnConnexion = new Button();
            btnInscription = new Button();
            gbInfos.SuspendLayout();
            SuspendLayout();
            // 
            // labelTitre
            // 
            labelTitre.AutoSize = true;
            labelTitre.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitre.ForeColor = Color.White;
            labelTitre.Location = new Point(403, 47);
            labelTitre.Name = "labelTitre";
            labelTitre.Size = new Size(282, 31);
            labelTitre.TabIndex = 9;
            labelTitre.Text = "Formulaire de connexion";
            // 
            // gbInfos
            // 
            gbInfos.Controls.Add(btnTogglePassword);
            gbInfos.Controls.Add(tbMdp);
            gbInfos.Controls.Add(tbLogin);
            gbInfos.Controls.Add(labelDesc);
            gbInfos.Controls.Add(labelLibelle);
            gbInfos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbInfos.ForeColor = Color.White;
            gbInfos.Location = new Point(152, 137);
            gbInfos.Name = "gbInfos";
            gbInfos.Size = new Size(783, 164);
            gbInfos.TabIndex = 10;
            gbInfos.TabStop = false;
            gbInfos.Text = "Informations de connexion";
            // 
            // btnTogglePassword
            // 
            btnTogglePassword.ForeColor = Color.Black;
            btnTogglePassword.Location = new Point(616, 87);
            btnTogglePassword.Name = "btnTogglePassword";
            btnTogglePassword.Size = new Size(93, 30);
            btnTogglePassword.TabIndex = 12;
            btnTogglePassword.Text = "Afficher";
            btnTogglePassword.UseVisualStyleBackColor = true;
            btnTogglePassword.Click += btnTogglePassword_Click;
            // 
            // tbMdp
            // 
            tbMdp.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbMdp.Location = new Point(214, 87);
            tbMdp.Name = "tbMdp";
            tbMdp.Size = new Size(354, 30);
            tbMdp.TabIndex = 4;
            // 
            // tbLogin
            // 
            tbLogin.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbLogin.Location = new Point(214, 38);
            tbLogin.Name = "tbLogin";
            tbLogin.Size = new Size(354, 30);
            tbLogin.TabIndex = 3;
            // 
            // labelDesc
            // 
            labelDesc.AutoSize = true;
            labelDesc.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDesc.Location = new Point(68, 88);
            labelDesc.Name = "labelDesc";
            labelDesc.Size = new Size(112, 23);
            labelDesc.TabIndex = 1;
            labelDesc.Text = "mot de passe";
            // 
            // labelLibelle
            // 
            labelLibelle.AutoSize = true;
            labelLibelle.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelLibelle.Location = new Point(68, 38);
            labelLibelle.Name = "labelLibelle";
            labelLibelle.Size = new Size(48, 23);
            labelLibelle.TabIndex = 0;
            labelLibelle.Text = "login";
            // 
            // btnConnexion
            // 
            btnConnexion.BackColor = Color.FromArgb(214, 40, 40);
            btnConnexion.FlatStyle = FlatStyle.Popup;
            btnConnexion.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConnexion.ForeColor = SystemColors.ControlLightLight;
            btnConnexion.Location = new Point(366, 330);
            btnConnexion.Name = "btnConnexion";
            btnConnexion.Size = new Size(140, 57);
            btnConnexion.TabIndex = 8;
            btnConnexion.Text = "CONNEXION";
            btnConnexion.UseVisualStyleBackColor = false;
            btnConnexion.Click += btnConnexion_Click;
            // 
            // btnInscription
            // 
            btnInscription.BackColor = Color.FromArgb(214, 40, 40);
            btnInscription.FlatStyle = FlatStyle.Popup;
            btnInscription.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInscription.ForeColor = SystemColors.ControlLightLight;
            btnInscription.Location = new Point(562, 330);
            btnInscription.Name = "btnInscription";
            btnInscription.Size = new Size(158, 57);
            btnInscription.TabIndex = 11;
            btnInscription.Text = "INSCRIPTION";
            btnInscription.UseVisualStyleBackColor = false;
            btnInscription.Click += btnInscription_Click;
            // 
            // FormConnexion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(1067, 455);
            Controls.Add(btnInscription);
            Controls.Add(btnConnexion);
            Controls.Add(gbInfos);
            Controls.Add(labelTitre);
            Name = "FormConnexion";
            Text = "Formulaire de connexion";
            Load += FormConnexion_Load;
            gbInfos.ResumeLayout(false);
            gbInfos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitre;
        private GroupBox gbInfos;
        private TextBox tbMdp;
        private TextBox tbLogin;
        private Label labelDesc;
        private Label labelLibelle;
        private Button btnConnexion;
        private Button btnInscription;
        private Button btnTogglePassword;
    }
}
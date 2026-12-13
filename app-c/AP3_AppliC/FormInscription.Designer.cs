namespace AP3_AppliC
{
    partial class FormInscription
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
            btnInscription = new Button();
            gbInfos = new GroupBox();
            btnTogglePassword = new Button();
            tbMail = new TextBox();
            lblMail = new Label();
            tbMdp = new TextBox();
            tbLogin = new TextBox();
            labelDesc = new Label();
            labelLibelle = new Label();
            labelTitre = new Label();
            gbInfos.SuspendLayout();
            SuspendLayout();
            // 
            // btnInscription
            // 
            btnInscription.BackColor = Color.FromArgb(214, 40, 40);
            btnInscription.FlatStyle = FlatStyle.Popup;
            btnInscription.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInscription.ForeColor = SystemColors.ControlLightLight;
            btnInscription.Location = new Point(475, 409);
            btnInscription.Name = "btnInscription";
            btnInscription.Size = new Size(158, 57);
            btnInscription.TabIndex = 15;
            btnInscription.Text = "S'inscrire";
            btnInscription.UseVisualStyleBackColor = false;
            btnInscription.Click += btnInscription_Click;
            // 
            // gbInfos
            // 
            gbInfos.Controls.Add(btnTogglePassword);
            gbInfos.Controls.Add(tbMail);
            gbInfos.Controls.Add(lblMail);
            gbInfos.Controls.Add(tbMdp);
            gbInfos.Controls.Add(tbLogin);
            gbInfos.Controls.Add(labelDesc);
            gbInfos.Controls.Add(labelLibelle);
            gbInfos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbInfos.ForeColor = Color.White;
            gbInfos.Location = new Point(158, 188);
            gbInfos.Name = "gbInfos";
            gbInfos.Size = new Size(783, 203);
            gbInfos.TabIndex = 14;
            gbInfos.TabStop = false;
            gbInfos.Text = "Informations d'inscription";
            // 
            // btnTogglePassword
            // 
            btnTogglePassword.ForeColor = Color.Black;
            btnTogglePassword.Location = new Point(619, 88);
            btnTogglePassword.Name = "btnTogglePassword";
            btnTogglePassword.Size = new Size(93, 29);
            btnTogglePassword.TabIndex = 7;
            btnTogglePassword.Text = "Afficher";
            btnTogglePassword.UseVisualStyleBackColor = true;
            btnTogglePassword.Click += btnTogglePassword_Click;
            // 
            // tbMail
            // 
            tbMail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbMail.Location = new Point(214, 134);
            tbMail.Name = "tbMail";
            tbMail.Size = new Size(354, 30);
            tbMail.TabIndex = 6;
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMail.Location = new Point(68, 134);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(51, 23);
            lblMail.TabIndex = 5;
            lblMail.Text = "email";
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
            // labelTitre
            // 
            labelTitre.AutoSize = true;
            labelTitre.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitre.ForeColor = Color.White;
            labelTitre.Location = new Point(412, 77);
            labelTitre.Name = "labelTitre";
            labelTitre.Size = new Size(274, 31);
            labelTitre.TabIndex = 13;
            labelTitre.Text = "Formulaire d'inscription";
            // 
            // FormInscription
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(1067, 549);
            Controls.Add(btnInscription);
            Controls.Add(gbInfos);
            Controls.Add(labelTitre);
            Name = "FormInscription";
            Text = "Formulaire d'inscription";
            Load += FormInscription_Load;
            gbInfos.ResumeLayout(false);
            gbInfos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnInscription;
        private GroupBox gbInfos;
        private TextBox tbMdp;
        private TextBox tbLogin;
        private Label labelDesc;
        private Label labelLibelle;
        private Label labelTitre;
        private TextBox tbMail;
        private Label lblMail;
        private Button btnTogglePassword;
    }
}
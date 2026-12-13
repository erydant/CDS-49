namespace AP3_AppliC
{
    partial class FormGestionThemes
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
            btnAction = new Button();
            btnFermer = new Button();
            gbInfos = new GroupBox();
            tbImageUrl = new TextBox();
            tbLibelle = new TextBox();
            label2 = new Label();
            cbListeThemes = new ComboBox();
            label1 = new Label();
            pbImage = new PictureBox();
            lblNbQuestions = new Label();
            btnChoisirPhoto = new Button();
            gbInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbImage).BeginInit();
            SuspendLayout();
            // 
            // btnAction
            // 
            btnAction.BackColor = Color.FromArgb(214, 40, 40);
            btnAction.FlatStyle = FlatStyle.Popup;
            btnAction.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAction.ForeColor = Color.White;
            btnAction.Location = new Point(215, 483);
            btnAction.Name = "btnAction";
            btnAction.Size = new Size(140, 50);
            btnAction.TabIndex = 0;
            btnAction.Text = "ACTION";
            btnAction.UseVisualStyleBackColor = false;
            // 
            // btnFermer
            // 
            btnFermer.BackColor = Color.FromArgb(214, 40, 40);
            btnFermer.FlatStyle = FlatStyle.Popup;
            btnFermer.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFermer.ForeColor = Color.White;
            btnFermer.Location = new Point(713, 483);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(140, 50);
            btnFermer.TabIndex = 1;
            btnFermer.Text = "FERMER";
            btnFermer.UseVisualStyleBackColor = false;
            // 
            // gbInfos
            // 
            gbInfos.Controls.Add(btnChoisirPhoto);
            gbInfos.Controls.Add(tbImageUrl);
            gbInfos.Controls.Add(tbLibelle);
            gbInfos.Controls.Add(label2);
            gbInfos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbInfos.ForeColor = Color.White;
            gbInfos.Location = new Point(215, 210);
            gbInfos.Name = "gbInfos";
            gbInfos.Size = new Size(638, 236);
            gbInfos.TabIndex = 2;
            gbInfos.TabStop = false;
            gbInfos.Text = "Informations sur le thème";
            gbInfos.Visible = false;
            // 
            // tbImageUrl
            // 
            tbImageUrl.Location = new Point(180, 146);
            tbImageUrl.Name = "tbImageUrl";
            tbImageUrl.ReadOnly = true;
            tbImageUrl.Size = new Size(390, 30);
            tbImageUrl.TabIndex = 3;
            // 
            // tbLibelle
            // 
            tbLibelle.Location = new Point(180, 54);
            tbLibelle.Name = "tbLibelle";
            tbLibelle.Size = new Size(390, 30);
            tbLibelle.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(10, 57);
            label2.Name = "label2";
            label2.Size = new Size(146, 23);
            label2.TabIndex = 0;
            label2.Text = "Libellé du thème :";
            // 
            // cbListeThemes
            // 
            cbListeThemes.DropDownStyle = ComboBoxStyle.DropDownList;
            cbListeThemes.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbListeThemes.FormattingEnabled = true;
            cbListeThemes.Location = new Point(215, 124);
            cbListeThemes.Name = "cbListeThemes";
            cbListeThemes.Size = new Size(638, 31);
            cbListeThemes.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(215, 64);
            label1.Name = "label1";
            label1.Size = new Size(272, 32);
            label1.TabIndex = 4;
            label1.Text = "Gestion des thèmes";
            // 
            // pbImage
            // 
            pbImage.BorderStyle = BorderStyle.FixedSingle;
            pbImage.Location = new Point(887, 260);
            pbImage.Name = "pbImage";
            pbImage.Size = new Size(212, 170);
            pbImage.SizeMode = PictureBoxSizeMode.Zoom;
            pbImage.TabIndex = 5;
            pbImage.TabStop = false;
            pbImage.Visible = false;
            // 
            // lblNbQuestions
            //
            lblNbQuestions.AutoSize = true;
            lblNbQuestions.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNbQuestions.ForeColor = Color.White;
            lblNbQuestions.Location = new Point(215, 170);
            lblNbQuestions.Name = "lblNbQuestions";
            lblNbQuestions.Size = new Size(0, 23);
            lblNbQuestions.TabIndex = 6;
            lblNbQuestions.Visible = false;
            // 
            // btnChoisirPhoto
            // 
            btnChoisirPhoto.BackColor = Color.FromArgb(214, 40, 40);
            btnChoisirPhoto.ForeColor = Color.White;
            btnChoisirPhoto.Location = new Point(10, 143);
            btnChoisirPhoto.Name = "btnChoisirPhoto";
            btnChoisirPhoto.Size = new Size(157, 35);
            btnChoisirPhoto.TabIndex = 7;
            btnChoisirPhoto.Text = "choisir une photo";
            btnChoisirPhoto.UseVisualStyleBackColor = false;
            btnChoisirPhoto.Click += btnChoisirPhoto_Click;
            // 
            // FormGestionThemes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(1269, 695);
            Controls.Add(lblNbQuestions);
            Controls.Add(pbImage);
            Controls.Add(label1);
            Controls.Add(cbListeThemes);
            Controls.Add(gbInfos);
            Controls.Add(btnFermer);
            Controls.Add(btnAction);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormGestionThemes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des Thèmes";
            Load += FormGestionThemes_Load;
            gbInfos.ResumeLayout(false);
            gbInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAction;
        private Button btnFermer;
        private GroupBox gbInfos;
        private TextBox tbImageUrl;
        private TextBox tbLibelle;
        private Label label2;
        private ComboBox cbListeThemes;
        private Label label1;
        private PictureBox pbImage;
        private Label lblNbQuestions;
        private Button btnChoisirPhoto;
    }
}

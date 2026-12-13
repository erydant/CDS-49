namespace AP3_AppliC
{
    partial class FormQuestion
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
            label3 = new Label();
            comboBox1 = new ComboBox();
            tbPhotoUrl = new TextBox();
            tbNom = new TextBox();
            lbl_theme = new Label();
            label2 = new Label();
            cbListeQuestion = new ComboBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            chbR2 = new CheckBox();
            chbR3 = new CheckBox();
            chbR1 = new CheckBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            pbPhotoProfil = new PictureBox();
            gbInfos.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbPhotoProfil).BeginInit();
            SuspendLayout();
            // 
            // btnAction
            // 
            btnAction.BackColor = Color.FromArgb(214, 40, 40);
            btnAction.FlatStyle = FlatStyle.Popup;
            btnAction.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAction.ForeColor = Color.White;
            btnAction.Location = new Point(302, 506);
            btnAction.Name = "btnAction";
            btnAction.Size = new Size(140, 57);
            btnAction.TabIndex = 11;
            btnAction.Text = "AJOUTER";
            btnAction.UseVisualStyleBackColor = false;
            // 
            // btnFermer
            // 
            btnFermer.BackColor = Color.FromArgb(214, 40, 40);
            btnFermer.FlatStyle = FlatStyle.Popup;
            btnFermer.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFermer.ForeColor = Color.White;
            btnFermer.Location = new Point(838, 506);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(135, 57);
            btnFermer.TabIndex = 10;
            btnFermer.Text = "FERMER";
            btnFermer.UseVisualStyleBackColor = false;
            // 
            // gbInfos
            // 
            gbInfos.Controls.Add(label3);
            gbInfos.Controls.Add(comboBox1);
            gbInfos.Controls.Add(tbPhotoUrl);
            gbInfos.Controls.Add(tbNom);
            gbInfos.Controls.Add(lbl_theme);
            gbInfos.Controls.Add(label2);
            gbInfos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbInfos.ForeColor = Color.White;
            gbInfos.Location = new Point(44, 201);
            gbInfos.Name = "gbInfos";
            gbInfos.Size = new Size(580, 223);
            gbInfos.TabIndex = 9;
            gbInfos.TabStop = false;
            gbInfos.Text = "Informations sur une question";
            gbInfos.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(44, 170);
            label3.Name = "label3";
            label3.Size = new Size(89, 23);
            label3.TabIndex = 13;
            label3.Text = "lien image";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(197, 96);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(354, 36);
            comboBox1.TabIndex = 12;
            // 
            // tbPhotoUrl
            // 
            tbPhotoUrl.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbPhotoUrl.Location = new Point(197, 163);
            tbPhotoUrl.Name = "tbPhotoUrl";
            tbPhotoUrl.Size = new Size(354, 30);
            tbPhotoUrl.TabIndex = 8;
            // 
            // tbNom
            // 
            tbNom.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbNom.Location = new Point(197, 38);
            tbNom.Name = "tbNom";
            tbNom.Size = new Size(354, 30);
            tbNom.TabIndex = 3;
            // 
            // lbl_theme
            // 
            lbl_theme.AutoSize = true;
            lbl_theme.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_theme.Location = new Point(44, 104);
            lbl_theme.Name = "lbl_theme";
            lbl_theme.Size = new Size(62, 23);
            lbl_theme.TabIndex = 1;
            lbl_theme.Text = "Thème";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(44, 41);
            label2.Name = "label2";
            label2.Size = new Size(125, 23);
            label2.TabIndex = 0;
            label2.Text = "libelle question";
            // 
            // cbListeQuestion
            // 
            cbListeQuestion.DropDownStyle = ComboBoxStyle.DropDownList;
            cbListeQuestion.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbListeQuestion.FormattingEnabled = true;
            cbListeQuestion.Location = new Point(272, 108);
            cbListeQuestion.Name = "cbListeQuestion";
            cbListeQuestion.Size = new Size(764, 36);
            cbListeQuestion.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(400, 46);
            label1.Name = "label1";
            label1.Size = new Size(251, 31);
            label1.TabIndex = 7;
            label1.Text = "Gestion des Questions";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chbR2);
            groupBox1.Controls.Add(chbR3);
            groupBox1.Controls.Add(chbR1);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label7);
            groupBox1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(659, 201);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(587, 223);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Informations sur une réponse";
            groupBox1.Visible = false;
            // 
            // chbR2
            // 
            chbR2.AutoSize = true;
            chbR2.Location = new Point(543, 108);
            chbR2.Name = "chbR2";
            chbR2.Size = new Size(18, 17);
            chbR2.TabIndex = 8;
            chbR2.UseVisualStyleBackColor = true;
            // 
            // chbR3
            // 
            chbR3.AutoSize = true;
            chbR3.Location = new Point(543, 170);
            chbR3.Name = "chbR3";
            chbR3.Size = new Size(18, 17);
            chbR3.TabIndex = 7;
            chbR3.UseVisualStyleBackColor = true;
            // 
            // chbR1
            // 
            chbR1.AutoSize = true;
            chbR1.Location = new Point(543, 45);
            chbR1.Name = "chbR1";
            chbR1.Size = new Size(18, 17);
            chbR1.TabIndex = 6;
            chbR1.UseVisualStyleBackColor = true;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(165, 163);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(354, 30);
            textBox2.TabIndex = 5;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(165, 101);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(354, 30);
            textBox3.TabIndex = 4;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox4.Location = new Point(165, 38);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(354, 30);
            textBox4.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(46, 166);
            label5.Name = "label5";
            label5.Size = new Size(85, 23);
            label5.TabIndex = 2;
            label5.Text = "réponse 3";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(46, 104);
            label6.Name = "label6";
            label6.Size = new Size(85, 23);
            label6.TabIndex = 1;
            label6.Text = "réponse 2";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(46, 38);
            label7.Name = "label7";
            label7.Size = new Size(85, 23);
            label7.TabIndex = 0;
            label7.Text = "réponse 1";
            // 
            // pbPhotoProfil
            // 
            pbPhotoProfil.Location = new Point(546, 448);
            pbPhotoProfil.Name = "pbPhotoProfil";
            pbPhotoProfil.Size = new Size(194, 167);
            pbPhotoProfil.TabIndex = 12;
            pbPhotoProfil.TabStop = false;
            // 
            // FormQuestion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(1274, 669);
            Controls.Add(pbPhotoProfil);
            Controls.Add(groupBox1);
            Controls.Add(btnAction);
            Controls.Add(btnFermer);
            Controls.Add(gbInfos);
            Controls.Add(cbListeQuestion);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormQuestion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormQuestion";
            Load += FormQuestion_Load;
            gbInfos.ResumeLayout(false);
            gbInfos.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbPhotoProfil).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAction;
        private Button btnFermer;
        private GroupBox gbInfos;
        private TextBox tbPhotoUrl;
        private TextBox tbNom;
        private Label lbl_theme;
        private Label label2;
        private ComboBox cbListeQuestion;
        private Label label1;
        private GroupBox groupBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label label5;
        private Label label6;
        private Label label7;
        private CheckBox chbR2;
        private CheckBox chbR3;
        private CheckBox chbR1;
        private ComboBox comboBox1;
        private PictureBox pbPhotoProfil;
        private Label label3;
    }
}
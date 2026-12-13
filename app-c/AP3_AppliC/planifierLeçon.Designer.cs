namespace AP3_AppliC
{
    partial class planifierLeçon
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
            lblVehicule = new Label();
            gbInfos = new GroupBox();
            nudMinutes = new NumericUpDown();
            nudHeure = new NumericUpDown();
            label2 = new Label();
            dtpDateHeure = new DateTimePicker();
            cbLieu = new ComboBox();
            cbMoniteur = new ComboBox();
            cbEleve = new ComboBox();
            label1 = new Label();
            cbVehicule = new ComboBox();
            lblManuel = new Label();
            lblMarque = new Label();
            lblImmat = new Label();
            lblNbPassager = new Label();
            btnAction = new Button();
            btnFermer = new Button();
            gbInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinutes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHeure).BeginInit();
            SuspendLayout();
            // 
            // lblVehicule
            // 
            lblVehicule.AutoSize = true;
            lblVehicule.BackColor = Color.FromArgb(43, 43, 45);
            lblVehicule.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVehicule.ForeColor = Color.White;
            lblVehicule.Location = new Point(472, 54);
            lblVehicule.Name = "lblVehicule";
            lblVehicule.Size = new Size(287, 31);
            lblVehicule.TabIndex = 8;
            lblVehicule.Text = "Planification d'une Leçon";
            // 
            // gbInfos
            // 
            gbInfos.BackColor = Color.FromArgb(43, 43, 45);
            gbInfos.Controls.Add(nudMinutes);
            gbInfos.Controls.Add(nudHeure);
            gbInfos.Controls.Add(label2);
            gbInfos.Controls.Add(dtpDateHeure);
            gbInfos.Controls.Add(cbLieu);
            gbInfos.Controls.Add(cbMoniteur);
            gbInfos.Controls.Add(cbEleve);
            gbInfos.Controls.Add(label1);
            gbInfos.Controls.Add(cbVehicule);
            gbInfos.Controls.Add(lblManuel);
            gbInfos.Controls.Add(lblMarque);
            gbInfos.Controls.Add(lblImmat);
            gbInfos.Controls.Add(lblNbPassager);
            gbInfos.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbInfos.ForeColor = Color.White;
            gbInfos.Location = new Point(244, 129);
            gbInfos.Name = "gbInfos";
            gbInfos.Size = new Size(756, 390);
            gbInfos.TabIndex = 10;
            gbInfos.TabStop = false;
            gbInfos.Text = "Informations sur une leçon";
            // 
            // nudMinutes
            // 
            nudMinutes.Location = new Point(422, 268);
            nudMinutes.Name = "nudMinutes";
            nudMinutes.Size = new Size(99, 30);
            nudMinutes.TabIndex = 25;
            // 
            // nudHeure
            // 
            nudHeure.Location = new Point(269, 268);
            nudHeure.Name = "nudHeure";
            nudHeure.Size = new Size(114, 30);
            nudHeure.TabIndex = 24;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(69, 268);
            label2.Name = "label2";
            label2.Size = new Size(54, 23);
            label2.TabIndex = 23;
            label2.Text = "heure";
            // 
            // dtpDateHeure
            // 
            dtpDateHeure.Location = new Point(269, 209);
            dtpDateHeure.Name = "dtpDateHeure";
            dtpDateHeure.Size = new Size(463, 30);
            dtpDateHeure.TabIndex = 22;
            dtpDateHeure.UseWaitCursor = true;
            // 
            // cbLieu
            // 
            cbLieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLieu.FormattingEnabled = true;
            cbLieu.Location = new Point(269, 321);
            cbLieu.Name = "cbLieu";
            cbLieu.Size = new Size(464, 31);
            cbLieu.TabIndex = 21;
            cbLieu.SelectedIndexChanged += cbLieu_SelectedIndexChanged;
            // 
            // cbMoniteur
            // 
            cbMoniteur.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMoniteur.FormattingEnabled = true;
            cbMoniteur.Location = new Point(268, 93);
            cbMoniteur.Name = "cbMoniteur";
            cbMoniteur.Size = new Size(463, 31);
            cbMoniteur.TabIndex = 20;
            // 
            // cbEleve
            // 
            cbEleve.DropDownStyle = ComboBoxStyle.DropDownList;
            cbEleve.FormattingEnabled = true;
            cbEleve.Location = new Point(268, 37);
            cbEleve.Name = "cbEleve";
            cbEleve.Size = new Size(463, 31);
            cbEleve.TabIndex = 19;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(69, 321);
            label1.Name = "label1";
            label1.Size = new Size(37, 23);
            label1.TabIndex = 16;
            label1.Text = "lieu";
            // 
            // cbVehicule
            // 
            cbVehicule.DropDownStyle = ComboBoxStyle.DropDownList;
            cbVehicule.FormattingEnabled = true;
            cbVehicule.Location = new Point(268, 158);
            cbVehicule.Name = "cbVehicule";
            cbVehicule.Size = new Size(464, 31);
            cbVehicule.TabIndex = 7;
            // 
            // lblManuel
            // 
            lblManuel.AutoSize = true;
            lblManuel.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblManuel.Location = new Point(68, 209);
            lblManuel.Name = "lblManuel";
            lblManuel.Size = new Size(44, 23);
            lblManuel.TabIndex = 6;
            lblManuel.Text = "date";
            // 
            // lblMarque
            // 
            lblMarque.AutoSize = true;
            lblMarque.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMarque.Location = new Point(68, 158);
            lblMarque.Name = "lblMarque";
            lblMarque.Size = new Size(72, 23);
            lblMarque.TabIndex = 2;
            lblMarque.Text = "véhicule";
            // 
            // lblImmat
            // 
            lblImmat.AutoSize = true;
            lblImmat.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblImmat.Location = new Point(68, 101);
            lblImmat.Name = "lblImmat";
            lblImmat.Size = new Size(80, 23);
            lblImmat.TabIndex = 1;
            lblImmat.Text = "moniteur";
            // 
            // lblNbPassager
            // 
            lblNbPassager.AutoSize = true;
            lblNbPassager.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNbPassager.Location = new Point(68, 38);
            lblNbPassager.Name = "lblNbPassager";
            lblNbPassager.Size = new Size(49, 23);
            lblNbPassager.TabIndex = 0;
            lblNbPassager.Text = "élève";
            // 
            // btnAction
            // 
            btnAction.BackColor = Color.FromArgb(214, 40, 40);
            btnAction.FlatStyle = FlatStyle.Popup;
            btnAction.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAction.ForeColor = Color.White;
            btnAction.Location = new Point(244, 545);
            btnAction.Name = "btnAction";
            btnAction.Size = new Size(140, 57);
            btnAction.TabIndex = 17;
            btnAction.Text = "AJOUTER";
            btnAction.UseVisualStyleBackColor = false;
            btnAction.Click += btnAJOUTER_Click;
            // 
            // btnFermer
            // 
            btnFermer.BackColor = Color.FromArgb(214, 40, 40);
            btnFermer.FlatStyle = FlatStyle.Popup;
            btnFermer.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFermer.ForeColor = Color.White;
            btnFermer.Location = new Point(865, 545);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(135, 57);
            btnFermer.TabIndex = 18;
            btnFermer.Text = "FERMER";
            btnFermer.UseVisualStyleBackColor = false;
            btnFermer.Click += btnFERMER_Click;
            // 
            // planifierLeçon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(1193, 668);
            Controls.Add(btnFermer);
            Controls.Add(btnAction);
            Controls.Add(gbInfos);
            Controls.Add(lblVehicule);
            Name = "planifierLeçon";
            Text = "planifierLeçon";
            Load += planifierLeçon_Load;
            gbInfos.ResumeLayout(false);
            gbInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinutes).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHeure).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVehicule;
        private GroupBox gbInfos;
        private Label label1;
        private ComboBox cbVehicule;
        private Label lblManuel;
        private Label lblMarque;
        private Label lblImmat;
        private Label lblNbPassager;
        private Button btnAction;
        private DateTimePicker dtpDateHeure;
        private ComboBox cbLieu;
        private ComboBox cbMoniteur;
        private ComboBox cbEleve;
        private Button btnFermer;
        private Label label2;
        private NumericUpDown nudMinutes;
        private NumericUpDown nudHeure;
    }
}
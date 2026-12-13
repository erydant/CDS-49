namespace AP3_AppliC
{
    partial class FormBilanFinancier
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
            lblTitre = new Label();
            groupBoxInfosEleve = new GroupBox();
            lblDateNaissanceEleve = new Label();
            lblTelEleve = new Label();
            lblEmailEleve = new Label();
            lblNomEleve = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBoxStats = new GroupBox();
            lblHeuresSupplementaires = new Label();
            label8 = new Label();
            lblHeuresIncluses = new Label();
            label7 = new Label();
            lblHeuresRealisees = new Label();
            label5 = new Label();
            groupBoxForfaits = new GroupBox();
            lblTotalForfaits = new Label();
            label6 = new Label();
            dgvForfaits = new DataGridView();
            groupBoxHeuresSupp = new GroupBox();
            lblTotalHeuresSupp = new Label();
            label9 = new Label();
            dgvHeuresSupp = new DataGridView();
            groupBoxAutresFrais = new GroupBox();
            lblTotalAutresFrais = new Label();
            label11 = new Label();
            dgvAutresFrais = new DataGridView();
            panelTotal = new Panel();
            lblMontantTotal = new Label();
            label10 = new Label();
            panelBoutons = new Panel();
            btnFermer = new Button();
            btnEnvoyerEmail = new Button();
            btnGenererPDF = new Button();
            groupBoxInfosEleve.SuspendLayout();
            groupBoxStats.SuspendLayout();
            groupBoxForfaits.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvForfaits).BeginInit();
            groupBoxHeuresSupp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHeuresSupp).BeginInit();
            groupBoxAutresFrais.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAutresFrais).BeginInit();
            panelTotal.SuspendLayout();
            panelBoutons.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.BackColor = Color.FromArgb(214, 40, 40);
            lblTitre.Dock = DockStyle.Top;
            lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitre.ForeColor = Color.White;
            lblTitre.Location = new Point(0, 0);
            lblTitre.Margin = new Padding(4, 0, 4, 0);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(1574, 77);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "BILAN FINANCIER - CHEVROLLIER DRIVING SCHOOL 49";
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBoxInfosEleve
            // 
            groupBoxInfosEleve.Controls.Add(lblDateNaissanceEleve);
            groupBoxInfosEleve.Controls.Add(lblTelEleve);
            groupBoxInfosEleve.Controls.Add(lblEmailEleve);
            groupBoxInfosEleve.Controls.Add(lblNomEleve);
            groupBoxInfosEleve.Controls.Add(label4);
            groupBoxInfosEleve.Controls.Add(label3);
            groupBoxInfosEleve.Controls.Add(label2);
            groupBoxInfosEleve.Controls.Add(label1);
            groupBoxInfosEleve.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBoxInfosEleve.ForeColor = Color.White;
            groupBoxInfosEleve.Location = new Point(20, 92);
            groupBoxInfosEleve.Margin = new Padding(4, 5, 4, 5);
            groupBoxInfosEleve.Name = "groupBoxInfosEleve";
            groupBoxInfosEleve.Padding = new Padding(4, 5, 4, 5);
            groupBoxInfosEleve.Size = new Size(640, 200);
            groupBoxInfosEleve.TabIndex = 1;
            groupBoxInfosEleve.TabStop = false;
            groupBoxInfosEleve.Text = "Informations de l'élève";
            // 
            // lblDateNaissanceEleve
            // 
            lblDateNaissanceEleve.AutoSize = true;
            lblDateNaissanceEleve.Font = new Font("Segoe UI", 9F);
            lblDateNaissanceEleve.ForeColor = Color.White;
            lblDateNaissanceEleve.Location = new Point(267, 156);
            lblDateNaissanceEleve.Margin = new Padding(4, 0, 4, 0);
            lblDateNaissanceEleve.Name = "lblDateNaissanceEleve";
            lblDateNaissanceEleve.Size = new Size(15, 20);
            lblDateNaissanceEleve.TabIndex = 7;
            lblDateNaissanceEleve.Text = "-";
            // 
            // lblTelEleve
            // 
            lblTelEleve.AutoSize = true;
            lblTelEleve.Font = new Font("Segoe UI", 9F);
            lblTelEleve.ForeColor = Color.White;
            lblTelEleve.Location = new Point(267, 118);
            lblTelEleve.Margin = new Padding(4, 0, 4, 0);
            lblTelEleve.Name = "lblTelEleve";
            lblTelEleve.Size = new Size(15, 20);
            lblTelEleve.TabIndex = 6;
            lblTelEleve.Text = "-";
            // 
            // lblEmailEleve
            // 
            lblEmailEleve.AutoSize = true;
            lblEmailEleve.Font = new Font("Segoe UI", 9F);
            lblEmailEleve.ForeColor = Color.White;
            lblEmailEleve.Location = new Point(267, 79);
            lblEmailEleve.Margin = new Padding(4, 0, 4, 0);
            lblEmailEleve.Name = "lblEmailEleve";
            lblEmailEleve.Size = new Size(15, 20);
            lblEmailEleve.TabIndex = 5;
            lblEmailEleve.Text = "-";
            // 
            // lblNomEleve
            // 
            lblNomEleve.AutoSize = true;
            lblNomEleve.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNomEleve.ForeColor = Color.White;
            lblNomEleve.Location = new Point(267, 41);
            lblNomEleve.Margin = new Padding(4, 0, 4, 0);
            lblNomEleve.Name = "lblNomEleve";
            lblNomEleve.Size = new Size(15, 20);
            lblNomEleve.TabIndex = 4;
            lblNomEleve.Text = "-";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(27, 156);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(136, 20);
            label4.TabIndex = 3;
            label4.Text = "Date de naissance :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(27, 118);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(85, 20);
            label3.TabIndex = 2;
            label3.Text = "Téléphone :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(27, 79);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 1;
            label2.Text = "Email :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(27, 41);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(108, 20);
            label1.TabIndex = 0;
            label1.Text = "Nom complet :";
            // 
            // groupBoxStats
            // 
            groupBoxStats.Controls.Add(lblHeuresSupplementaires);
            groupBoxStats.Controls.Add(label8);
            groupBoxStats.Controls.Add(lblHeuresIncluses);
            groupBoxStats.Controls.Add(label7);
            groupBoxStats.Controls.Add(lblHeuresRealisees);
            groupBoxStats.Controls.Add(label5);
            groupBoxStats.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBoxStats.ForeColor = Color.White;
            groupBoxStats.Location = new Point(673, 92);
            groupBoxStats.Margin = new Padding(4, 5, 4, 5);
            groupBoxStats.Name = "groupBoxStats";
            groupBoxStats.Padding = new Padding(4, 5, 4, 5);
            groupBoxStats.Size = new Size(640, 200);
            groupBoxStats.TabIndex = 2;
            groupBoxStats.TabStop = false;
            groupBoxStats.Text = "Statistiques";
            // 
            // lblHeuresSupplementaires
            // 
            lblHeuresSupplementaires.AutoSize = true;
            lblHeuresSupplementaires.Font = new Font("Segoe UI", 9F);
            lblHeuresSupplementaires.ForeColor = Color.FromArgb(214, 40, 40);
            lblHeuresSupplementaires.Location = new Point(373, 131);
            lblHeuresSupplementaires.Margin = new Padding(4, 0, 4, 0);
            lblHeuresSupplementaires.Name = "lblHeuresSupplementaires";
            lblHeuresSupplementaires.Size = new Size(25, 20);
            lblHeuresSupplementaires.TabIndex = 5;
            lblHeuresSupplementaires.Text = "0h";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F);
            label8.ForeColor = Color.White;
            label8.Location = new Point(27, 131);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(175, 20);
            label8.TabIndex = 4;
            label8.Text = "Heures supplémentaires :";
            // 
            // lblHeuresIncluses
            // 
            lblHeuresIncluses.AutoSize = true;
            lblHeuresIncluses.Font = new Font("Segoe UI", 9F);
            lblHeuresIncluses.ForeColor = Color.White;
            lblHeuresIncluses.Location = new Point(373, 92);
            lblHeuresIncluses.Margin = new Padding(4, 0, 4, 0);
            lblHeuresIncluses.Name = "lblHeuresIncluses";
            lblHeuresIncluses.Size = new Size(25, 20);
            lblHeuresIncluses.TabIndex = 3;
            lblHeuresIncluses.Text = "0h";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F);
            label7.ForeColor = Color.White;
            label7.Location = new Point(27, 92);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(225, 20);
            label7.TabIndex = 2;
            label7.Text = "Heures incluses dans les forfaits :";
            // 
            // lblHeuresRealisees
            // 
            lblHeuresRealisees.AutoSize = true;
            lblHeuresRealisees.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHeuresRealisees.ForeColor = Color.White;
            lblHeuresRealisees.Location = new Point(373, 54);
            lblHeuresRealisees.Margin = new Padding(4, 0, 4, 0);
            lblHeuresRealisees.Name = "lblHeuresRealisees";
            lblHeuresRealisees.Size = new Size(27, 20);
            lblHeuresRealisees.TabIndex = 1;
            lblHeuresRealisees.Text = "0h";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F);
            label5.ForeColor = Color.White;
            label5.Location = new Point(27, 54);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(179, 20);
            label5.TabIndex = 0;
            label5.Text = "Total heures de conduite :";
            // 
            // groupBoxForfaits
            // 
            groupBoxForfaits.Controls.Add(lblTotalForfaits);
            groupBoxForfaits.Controls.Add(label6);
            groupBoxForfaits.Controls.Add(dgvForfaits);
            groupBoxForfaits.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBoxForfaits.ForeColor = Color.White;
            groupBoxForfaits.Location = new Point(20, 308);
            groupBoxForfaits.Margin = new Padding(4, 5, 4, 5);
            groupBoxForfaits.Name = "groupBoxForfaits";
            groupBoxForfaits.Padding = new Padding(4, 5, 4, 5);
            groupBoxForfaits.Size = new Size(1293, 277);
            groupBoxForfaits.TabIndex = 3;
            groupBoxForfaits.TabStop = false;
            groupBoxForfaits.Text = "Forfaits souscrits";
            // 
            // lblTotalForfaits
            // 
            lblTotalForfaits.AutoSize = true;
            lblTotalForfaits.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalForfaits.ForeColor = Color.White;
            lblTotalForfaits.Location = new Point(1173, 223);
            lblTotalForfaits.Margin = new Padding(4, 0, 4, 0);
            lblTotalForfaits.Name = "lblTotalForfaits";
            lblTotalForfaits.Size = new Size(60, 23);
            lblTotalForfaits.TabIndex = 2;
            lblTotalForfaits.Text = "0.00 €";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.White;
            label6.Location = new Point(1067, 223);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(55, 23);
            label6.TabIndex = 1;
            label6.Text = "Total :";
            // 
            // dgvForfaits
            // 
            dgvForfaits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvForfaits.Location = new Point(20, 46);
            dgvForfaits.Margin = new Padding(4, 5, 4, 5);
            dgvForfaits.Name = "dgvForfaits";
            dgvForfaits.RowHeadersWidth = 51;
            dgvForfaits.Size = new Size(1253, 154);
            dgvForfaits.TabIndex = 0;
            // 
            // groupBoxHeuresSupp
            // 
            groupBoxHeuresSupp.Controls.Add(lblTotalHeuresSupp);
            groupBoxHeuresSupp.Controls.Add(label9);
            groupBoxHeuresSupp.Controls.Add(dgvHeuresSupp);
            groupBoxHeuresSupp.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBoxHeuresSupp.ForeColor = Color.White;
            groupBoxHeuresSupp.Location = new Point(20, 600);
            groupBoxHeuresSupp.Margin = new Padding(4, 5, 4, 5);
            groupBoxHeuresSupp.Name = "groupBoxHeuresSupp";
            groupBoxHeuresSupp.Padding = new Padding(4, 5, 4, 5);
            groupBoxHeuresSupp.Size = new Size(1293, 150);
            groupBoxHeuresSupp.TabIndex = 4;
            groupBoxHeuresSupp.TabStop = false;
            groupBoxHeuresSupp.Text = "Heures supplémentaires";
            // 
            // lblTotalHeuresSupp
            // 
            lblTotalHeuresSupp.AutoSize = true;
            lblTotalHeuresSupp.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalHeuresSupp.ForeColor = Color.White;
            lblTotalHeuresSupp.Location = new Point(1173, 115);
            lblTotalHeuresSupp.Margin = new Padding(4, 0, 4, 0);
            lblTotalHeuresSupp.Name = "lblTotalHeuresSupp";
            lblTotalHeuresSupp.Size = new Size(60, 23);
            lblTotalHeuresSupp.TabIndex = 2;
            lblTotalHeuresSupp.Text = "0.00 €";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.ForeColor = Color.White;
            label9.Location = new Point(1067, 115);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(55, 23);
            label9.TabIndex = 1;
            label9.Text = "Total :";
            // 
            // dgvHeuresSupp
            // 
            dgvHeuresSupp.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHeuresSupp.Location = new Point(20, 46);
            dgvHeuresSupp.Margin = new Padding(4, 5, 4, 5);
            dgvHeuresSupp.Name = "dgvHeuresSupp";
            dgvHeuresSupp.RowHeadersWidth = 51;
            dgvHeuresSupp.Size = new Size(1253, 60);
            dgvHeuresSupp.TabIndex = 0;
            // 
            // groupBoxAutresFrais
            // 
            groupBoxAutresFrais.Controls.Add(lblTotalAutresFrais);
            groupBoxAutresFrais.Controls.Add(label11);
            groupBoxAutresFrais.Controls.Add(dgvAutresFrais);
            groupBoxAutresFrais.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBoxAutresFrais.ForeColor = Color.White;
            groupBoxAutresFrais.Location = new Point(27, 954);
            groupBoxAutresFrais.Margin = new Padding(4, 5, 4, 5);
            groupBoxAutresFrais.Name = "groupBoxAutresFrais";
            groupBoxAutresFrais.Padding = new Padding(4, 5, 4, 5);
            groupBoxAutresFrais.Size = new Size(1547, 231);
            groupBoxAutresFrais.TabIndex = 5;
            groupBoxAutresFrais.TabStop = false;
            groupBoxAutresFrais.Text = "Autres frais (examens, etc.)";
            // 
            // lblTotalAutresFrais
            // 
            lblTotalAutresFrais.AutoSize = true;
            lblTotalAutresFrais.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalAutresFrais.ForeColor = Color.White;
            lblTotalAutresFrais.Location = new Point(1400, 177);
            lblTotalAutresFrais.Margin = new Padding(4, 0, 4, 0);
            lblTotalAutresFrais.Name = "lblTotalAutresFrais";
            lblTotalAutresFrais.Size = new Size(60, 23);
            lblTotalAutresFrais.TabIndex = 2;
            lblTotalAutresFrais.Text = "0.00 €";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10F);
            label11.ForeColor = Color.White;
            label11.Location = new Point(1293, 177);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(55, 23);
            label11.TabIndex = 1;
            label11.Text = "Total :";
            // 
            // dgvAutresFrais
            // 
            dgvAutresFrais.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAutresFrais.Location = new Point(27, 46);
            dgvAutresFrais.Margin = new Padding(4, 5, 4, 5);
            dgvAutresFrais.Name = "dgvAutresFrais";
            dgvAutresFrais.RowHeadersWidth = 51;
            dgvAutresFrais.Size = new Size(1493, 108);
            dgvAutresFrais.TabIndex = 0;
            // 
            // panelTotal
            // 
            panelTotal.BackColor = Color.FromArgb(214, 40, 40);
            panelTotal.Controls.Add(lblMontantTotal);
            panelTotal.Controls.Add(label10);
            panelTotal.Location = new Point(20, 765);
            panelTotal.Margin = new Padding(4, 5, 4, 5);
            panelTotal.Name = "panelTotal";
            panelTotal.Size = new Size(1293, 77);
            panelTotal.TabIndex = 6;
            // 
            // lblMontantTotal
            // 
            lblMontantTotal.AutoSize = true;
            lblMontantTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblMontantTotal.ForeColor = Color.White;
            lblMontantTotal.Location = new Point(960, 15);
            lblMontantTotal.Margin = new Padding(4, 0, 4, 0);
            lblMontantTotal.Name = "lblMontantTotal";
            lblMontantTotal.Size = new Size(95, 37);
            lblMontantTotal.TabIndex = 1;
            lblMontantTotal.Text = "0.00 €";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label10.ForeColor = Color.White;
            label10.Location = new Point(240, 15);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(256, 37);
            label10.TabIndex = 0;
            label10.Text = "MONTANT TOTAL :";
            // 
            // panelBoutons
            // 
            panelBoutons.Controls.Add(btnFermer);
            panelBoutons.Controls.Add(btnEnvoyerEmail);
            panelBoutons.Controls.Add(btnGenererPDF);
            panelBoutons.Dock = DockStyle.Bottom;
            panelBoutons.Location = new Point(0, 1185);
            panelBoutons.Margin = new Padding(4, 5, 4, 5);
            panelBoutons.Name = "panelBoutons";
            panelBoutons.Size = new Size(1574, 92);
            panelBoutons.TabIndex = 7;
            // 
            // btnFermer
            // 
            btnFermer.BackColor = Color.FromArgb(149, 165, 166);
            btnFermer.FlatStyle = FlatStyle.Flat;
            btnFermer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFermer.ForeColor = Color.White;
            btnFermer.Location = new Point(1107, 15);
            btnFermer.Margin = new Padding(4, 5, 4, 5);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(200, 62);
            btnFermer.TabIndex = 2;
            btnFermer.Text = "FERMER";
            btnFermer.UseVisualStyleBackColor = false;
            btnFermer.Click += btnFermer_Click;
            // 
            // btnEnvoyerEmail
            // 
            btnEnvoyerEmail.BackColor = Color.FromArgb(43, 43, 45);
            btnEnvoyerEmail.FlatStyle = FlatStyle.Flat;
            btnEnvoyerEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEnvoyerEmail.ForeColor = Color.White;
            btnEnvoyerEmail.Location = new Point(560, 15);
            btnEnvoyerEmail.Margin = new Padding(4, 5, 4, 5);
            btnEnvoyerEmail.Name = "btnEnvoyerEmail";
            btnEnvoyerEmail.Size = new Size(307, 62);
            btnEnvoyerEmail.TabIndex = 1;
            btnEnvoyerEmail.Text = "📧 ENVOYER PAR EMAIL";
            btnEnvoyerEmail.UseVisualStyleBackColor = false;
            btnEnvoyerEmail.Click += btnEnvoyerEmail_Click;
            // 
            // btnGenererPDF
            // 
            btnGenererPDF.BackColor = Color.FromArgb(214, 40, 40);
            btnGenererPDF.FlatStyle = FlatStyle.Flat;
            btnGenererPDF.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGenererPDF.ForeColor = Color.White;
            btnGenererPDF.Location = new Point(27, 15);
            btnGenererPDF.Margin = new Padding(4, 5, 4, 5);
            btnGenererPDF.Name = "btnGenererPDF";
            btnGenererPDF.Size = new Size(307, 62);
            btnGenererPDF.TabIndex = 0;
            btnGenererPDF.Text = "📄 GÉNÉRER FACTURE PDF";
            btnGenererPDF.UseVisualStyleBackColor = false;
            btnGenererPDF.Click += btnGenererPDF_Click;
            // 
            // FormBilanFinancier
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(1348, 934);
            Controls.Add(panelBoutons);
            Controls.Add(panelTotal);
            Controls.Add(groupBoxAutresFrais);
            Controls.Add(groupBoxHeuresSupp);
            Controls.Add(groupBoxForfaits);
            Controls.Add(groupBoxStats);
            Controls.Add(groupBoxInfosEleve);
            Controls.Add(lblTitre);
            Margin = new Padding(4, 5, 4, 5);
            Name = "FormBilanFinancier";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bilan Financier - CDS 49";
            Load += FormBilanFinancier_Load;
            groupBoxInfosEleve.ResumeLayout(false);
            groupBoxInfosEleve.PerformLayout();
            groupBoxStats.ResumeLayout(false);
            groupBoxStats.PerformLayout();
            groupBoxForfaits.ResumeLayout(false);
            groupBoxForfaits.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvForfaits).EndInit();
            groupBoxHeuresSupp.ResumeLayout(false);
            groupBoxHeuresSupp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHeuresSupp).EndInit();
            groupBoxAutresFrais.ResumeLayout(false);
            groupBoxAutresFrais.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAutresFrais).EndInit();
            panelTotal.ResumeLayout(false);
            panelTotal.PerformLayout();
            panelBoutons.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.GroupBox groupBoxInfosEleve;
        private System.Windows.Forms.Label lblNomEleve;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDateNaissanceEleve;
        private System.Windows.Forms.Label lblTelEleve;
        private System.Windows.Forms.Label lblEmailEleve;
        private System.Windows.Forms.GroupBox groupBoxStats;
        private System.Windows.Forms.Label lblHeuresRealisees;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblHeuresIncluses;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblHeuresSupplementaires;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBoxForfaits;
        private System.Windows.Forms.DataGridView dgvForfaits;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblTotalForfaits;
        private System.Windows.Forms.GroupBox groupBoxHeuresSupp;
        private System.Windows.Forms.Label lblTotalHeuresSupp;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dgvHeuresSupp;
        private System.Windows.Forms.GroupBox groupBoxAutresFrais;
        private System.Windows.Forms.Label lblTotalAutresFrais;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DataGridView dgvAutresFrais;
        private System.Windows.Forms.Panel panelTotal;
        private System.Windows.Forms.Label lblMontantTotal;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel panelBoutons;
        private System.Windows.Forms.Button btnGenererPDF;
        private System.Windows.Forms.Button btnEnvoyerEmail;
        private System.Windows.Forms.Button btnFermer;
    }
}

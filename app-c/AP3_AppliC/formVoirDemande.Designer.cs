namespace AP3_AppliC
{
    partial class formVoirDemande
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
            dgvDemande = new DataGridView();
            bsDemande = new BindingSource(components);
            btnAction = new Button();
            btnFermer = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDemande).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bsDemande).BeginInit();
            SuspendLayout();
            // 
            // dgvDemande
            // 
            dgvDemande.AllowUserToAddRows = false;
            dgvDemande.AllowUserToDeleteRows = false;
            dgvDemande.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvDemande.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDemande.Location = new Point(39, 56);
            dgvDemande.Name = "dgvDemande";
            dgvDemande.ReadOnly = true;
            dgvDemande.RowHeadersWidth = 51;
            dgvDemande.Size = new Size(712, 264);
            dgvDemande.TabIndex = 6;
            dgvDemande.CellContentDoubleClick += dgvDemande_CellContentDoubleClick;
            // 
            // btnAction
            // 
            btnAction.BackColor = Color.FromArgb(214, 40, 40);
            btnAction.FlatStyle = FlatStyle.Popup;
            btnAction.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAction.ForeColor = Color.White;
            btnAction.Location = new Point(39, 352);
            btnAction.Name = "btnAction";
            btnAction.Size = new Size(140, 57);
            btnAction.TabIndex = 18;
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
            btnFermer.Location = new Point(616, 352);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(135, 57);
            btnFermer.TabIndex = 19;
            btnFermer.Text = "FERMER";
            btnFermer.UseVisualStyleBackColor = false;
            btnFermer.Click += btnFermer_Click;
            // 
            // formVoirDemande
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(43, 43, 45);
            ClientSize = new Size(800, 450);
            Controls.Add(btnFermer);
            Controls.Add(btnAction);
            Controls.Add(dgvDemande);
            Name = "formVoirDemande";
            Text = "formVoirDemande";
            Load += formVoirDemande_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDemande).EndInit();
            ((System.ComponentModel.ISupportInitialize)bsDemande).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDemande;
        private BindingSource bsDemande;
        private Button btnAction;
        private Button btnFermer;
    }
}
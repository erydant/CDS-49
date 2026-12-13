using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using AP3_AppliC.Modele;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AP3_AppliC
{
    public partial class formVoirDemande : Form
    {
        private planifierLeçon formPlanificationOuvert = null;

        public formVoirDemande()
        {
            InitializeComponent();
            this.FormClosing += FormVoirDemande_FormClosing;
        }

        private void FormVoirDemande_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Fermer le formulaire de planification si ouvert
            if (formPlanificationOuvert != null && !formPlanificationOuvert.IsDisposed)
            {
                formPlanificationOuvert.Close();
            }
        }

        /// <summary>
        /// Événement Load du formulaire - Configure et charge les données
        /// </summary>
        private void formVoirDemande_Load(object sender, EventArgs e)
        {
            ConfigurerDataGridView();
            ChargerDemandes();
        }

        /// <summary>
        /// Configure les colonnes du DataGridView existant
        /// </summary>
        private void ConfigurerDataGridView()
        {
            // Vider les colonnes existantes
            dgvDemande.Columns.Clear();

            // Configuration générale du DataGridView
            dgvDemande.AutoGenerateColumns = false;
            dgvDemande.AllowUserToAddRows = false;
            dgvDemande.AllowUserToDeleteRows = false;
            dgvDemande.ReadOnly = true;
            dgvDemande.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDemande.MultiSelect = false;
            dgvDemande.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Colonne : Nom complet de l'élève
            DataGridViewTextBoxColumn colNomComplet = new DataGridViewTextBoxColumn
            {
                Name = "colNomComplet",
                HeaderText = "Élève",
                DataPropertyName = "NomCompletEleve",
                Width = 150
            };
            dgvDemande.Columns.Add(colNomComplet);

            // Colonne : Type de demande
            DataGridViewTextBoxColumn colTypeDemande = new DataGridViewTextBoxColumn
            {
                Name = "colTypeDemande",
                HeaderText = "Type de demande",
                DataPropertyName = "TypeDemande",
                Width = 150
            };
            dgvDemande.Columns.Add(colTypeDemande);

            // Colonne : Date de création
            DataGridViewTextBoxColumn colDateCreation = new DataGridViewTextBoxColumn
            {
                Name = "colDateCreation",
                HeaderText = "Date de création",
                DataPropertyName = "DateCreationFormatee",
                Width = 150
            };
            dgvDemande.Columns.Add(colDateCreation);

            // Colonne : Commentaire
            DataGridViewTextBoxColumn colCommentaire = new DataGridViewTextBoxColumn
            {
                Name = "colCommentaire",
                HeaderText = "Commentaire",
                DataPropertyName = "Commentaire",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };
            dgvDemande.Columns.Add(colCommentaire);

            // Colonne cachée : ID de la demande
            DataGridViewTextBoxColumn colIdDemande = new DataGridViewTextBoxColumn
            {
                Name = "colIdDemande",
                HeaderText = "ID",
                DataPropertyName = "IdDemande",
                Visible = false
            };
            dgvDemande.Columns.Add(colIdDemande);
        }

        /// <summary>
        /// Charge les demandes non traitées dans le DataGridView, triées par date (les plus anciennes en premier)
        /// </summary>
        private void ChargerDemandes()
        {
            try
            {
                // Récupérer uniquement les demandes non traitées, triées par date (plus anciennes d'abord)
                var demandes = ModeleDemande.ListeDemandesNonTraitees();

                // Lier les données au BindingSource
                bsDemande.DataSource = demandes;

                // Lier le BindingSource au DataGridView
                dgvDemande.DataSource = bsDemande;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des demandes : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Rafraîchit la liste des demandes
        /// </summary>
        public void RafraichirDemandes()
        {
            ChargerDemandes();
        }

        /// <summary>
        /// Récupère la demande sélectionnée dans le DataGridView
        /// </summary>
        /// <returns>L'ID de la demande sélectionnée ou -1 si aucune sélection</returns>
        public int ObtenirIdDemandeSelectionnee()
        {
            if (dgvDemande.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvDemande.SelectedRows[0];
                if (row.Cells["colIdDemande"].Value != null)
                {
                    return Convert.ToInt32(row.Cells["colIdDemande"].Value);
                }
            }
            return -1;
        }

        private void dgvDemande_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (dgvDemande.Columns[e.ColumnIndex].Name == "colCommentaire")
                {
                    var commentaire = dgvDemande.Rows[e.RowIndex].Cells["colCommentaire"].Value?.ToString();
                    MessageBox.Show(commentaire, "Commentaire complet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }



        private void btnAction_Click(object sender, EventArgs e)
        {
            int idDemande = ObtenirIdDemandeSelectionnee();

            if (idDemande == -1)
            {
                MessageBox.Show("Veuillez sélectionner une demande.", "Attention",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Récupérer l'ID de l'élève associé à la demande
            int idEleve = ModeleDemande.RecupererIdEleve(idDemande);

            if (idEleve == -1)
            {
                MessageBox.Show("Impossible de récupérer l'élève de cette demande.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Fermer l'ancien formulaire de planification s'il existe
            if (formPlanificationOuvert != null && !formPlanificationOuvert.IsDisposed)
            {
                formPlanificationOuvert.Close();
            }

            // Ouvrir le formulaire de planification avec l'élève présélectionné et l'ID de la demande (mode non-modal)
            formPlanificationOuvert = new planifierLeçon(idEleve, idDemande);

            // Gérer la fermeture du formulaire pour rafraîchir la liste
            formPlanificationOuvert.FormClosed += (s, args) =>
            {
                // Rafraîchir la liste des demandes pour masquer celles qui sont traitées
                ChargerDemandes();
            };

            // Ne pas définir Owner pour éviter que la fermeture du parent ferme l'enfant
            formPlanificationOuvert.Show(); // Au lieu de ShowDialog() pour permettre l'accès aux deux fenêtres
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

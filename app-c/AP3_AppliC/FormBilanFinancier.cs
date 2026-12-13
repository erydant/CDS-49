using AP3_AppliC.Entities;
using AP3_AppliC.Modele;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static AP3_AppliC.Modele.ModeleFacture;

namespace AP3_AppliC
{
    public partial class FormBilanFinancier : Form
    {
        private int idEleve;
        private BilanFinancier bilan;

        public FormBilanFinancier(int idEleve)
        {
            this.idEleve = idEleve;
            InitializeComponent();
        }

        private void FormBilanFinancier_Load(object sender, EventArgs e)
        {
            // Charger le bilan financier
            bilan = ModeleFacture.CalculerBilanFinancier(idEleve);

            if (bilan == null)
            {
                MessageBox.Show("Impossible de charger le bilan financier de cet élève.",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            AfficherBilan();
        }

        private void AfficherBilan()
        {
            // Informations de l'élève
            lblNomEleve.Text = $"{bilan.Eleve.Prenomeleve} {bilan.Eleve.Nomeleve}";
            lblEmailEleve.Text = bilan.Eleve.Emaileleve;
            lblTelEleve.Text = bilan.Eleve.Teleleve ?? "Non renseigné";
            lblDateNaissanceEleve.Text = bilan.Eleve.Datenaissanceeleve.ToString("dd/MM/yyyy");

            // Statistiques
            lblHeuresRealisees.Text = $"{bilan.TotalHeuresRealisees}h";
            lblHeuresIncluses.Text = $"{bilan.TotalHeuresIncluses}h";
            lblHeuresSupplementaires.Text = $"{bilan.HeuresSupplementairesEffectuees}h";

            // Charger les forfaits dans le DataGridView
            dgvForfaits.DataSource = bilan.Forfaits.Select(f => new
            {
                Date = f.DateSouscription?.ToString("dd/MM/yyyy") ?? "-",
                f.Libelle,
                f.Description,
                f.Quantite,
                PrixUnitaire = f.PrixUnitaire > 0 ? $"{f.PrixUnitaire:F2} €" : "-",
                PrixTotal = $"{f.PrixTotal:F2} €"
            }).ToList();

            // Charger les heures supplémentaires
            dgvHeuresSupp.DataSource = bilan.HeuresSupplementaires.Select(h => new
            {
                h.Libelle,
                h.Description,
                h.Quantite,
                PrixUnitaire = $"{h.PrixUnitaire:F2} €",
                PrixTotal = $"{h.PrixTotal:F2} €"
            }).ToList();

           

            // Totaux
            lblTotalForfaits.Text = $"{bilan.TotalForfaits:F2} €";
            lblTotalHeuresSupp.Text = $"{bilan.TotalHeuresSupplementaires:F2} €";
            lblMontantTotal.Text = $"{bilan.MontantTotal:F2} €";

            // Masquer les sections selon le contexte
            // Pour les forfaits de perfectionnement, masquer la section heures supplémentaires
            // car les heures sont facturées directement dans le forfait
            groupBoxHeuresSupp.Visible = !bilan.EstForfaitPerfectionnement;

            // Toujours masquer la section "Autres frais" car non géré en base de données
            groupBoxAutresFrais.Visible = false;

            // Configurer les DataGridView
            ConfigurerDataGridViews();
        }

        private void ConfigurerDataGridViews()
        {
            foreach (var dgv in new[] { dgvForfaits, dgvHeuresSupp, dgvAutresFrais })
            {
                dgv.AutoGenerateColumns = true;
                dgv.AllowUserToAddRows = false;
                dgv.AllowUserToDeleteRows = false;
                dgv.ReadOnly = true;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv.RowHeadersVisible = false;

                // Couleurs pour le DataGridView
                dgv.BackgroundColor = Color.White;
                dgv.DefaultCellStyle.BackColor = Color.White;
                dgv.DefaultCellStyle.ForeColor = Color.Black;
                dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 40, 40);
                dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(43, 43, 45);
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                dgv.EnableHeadersVisualStyles = false;
            }
        }

        private void btnGenererPDF_Click(object sender, EventArgs e)
        {
            try
            {
                // Demander le chemin de sauvegarde
                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Fichier PDF|*.pdf";
                    saveDialog.Title = "Enregistrer la facture";
                    saveDialog.FileName = $"Facture_{bilan.Eleve.Nomeleve}_{bilan.Eleve.Prenomeleve}_{DateTime.Now:yyyyMMdd}.pdf";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Générer le PDF
                        bool success = ModeleFacturePDF.GenererFacturePDF(bilan, saveDialog.FileName);

                        if (success)
                        {
                            var result = MessageBox.Show(
                                "La facture a été générée avec succès !\n\nSouhaitez-vous ouvrir le fichier ?",
                                "Succès",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Information);

                            if (result == DialogResult.Yes)
                            {
                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                                {
                                    FileName = saveDialog.FileName,
                                    UseShellExecute = true
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la génération du PDF : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnvoyerEmail_Click(object sender, EventArgs e)
        {
            try
            {
                // Générer le PDF temporaire
                string tempPdfPath = System.IO.Path.Combine(
                    System.IO.Path.GetTempPath(),
                    $"Facture_{bilan.Eleve.Nomeleve}_{bilan.Eleve.Prenomeleve}_{DateTime.Now:yyyyMMddHHmmss}.pdf");

                bool pdfGenerated = ModeleFacturePDF.GenererFacturePDF(bilan, tempPdfPath);

                if (!pdfGenerated)
                {
                    MessageBox.Show("Erreur lors de la génération du PDF.",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Envoyer l'email avec la facture en pièce jointe
                Controleur.EnvoyerEmailFacture(
                    bilan.Eleve.Emaileleve,
                    bilan.Eleve.Nomeleve,
                    bilan.Eleve.Prenomeleve,
                    bilan.MontantTotal,
                    tempPdfPath);

                MessageBox.Show("La facture a été envoyée par email avec succès !",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Supprimer le fichier temporaire après un délai
                System.Threading.Tasks.Task.Delay(5000).ContinueWith(_ =>
                {
                    try
                    {
                        if (System.IO.File.Exists(tempPdfPath))
                            System.IO.File.Delete(tempPdfPath);
                    }
                    catch { }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'envoi de l'email : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

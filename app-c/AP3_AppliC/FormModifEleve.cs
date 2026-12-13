using AP3_AppliC.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AP3_AppliC
{
    public partial class FormModifEleve : Form
    {
        private int _idEleve;
        public FormModifEleve(int idEleve)
        {
            InitializeComponent();
            _idEleve = idEleve;
        }

        

        private void ChargerDonneesEleve()
        {
            // Récupérer l'élève à partir de la liste
            Eleve eleve = Modele.ModeleEleve.listeEleves().FirstOrDefault(x => x.Ideleve == _idEleve);

            if (eleve != null)
            {
                tbNom.Text = eleve.Nomeleve;
                tbPrenom.Text = eleve.Prenomeleve;
                tbEmail.Text = eleve.Emaileleve;
                dtpNaissance.Value = eleve.Datenaissanceeleve.ToDateTime(TimeOnly.MinValue);
                dtpNaissance.Enabled = false;
                tbTel.Text = eleve.Teleleve ?? "";

                // Charger les forfaits disponibles
                ChargerForfaits();

                // Cocher les forfaits de l'élève
                var forfaitsEleve = Modele.ModeleEleve.listeForfaitsParEleve(_idEleve);
                foreach (var inscription in forfaitsEleve)
                {
                    for (int i = 0; i < cblForfaits.Items.Count; i++)
                    {
                        if (cblForfaits.Items[i] is Forfait forfait && forfait.Idforfait == inscription.Idforfait)
                        {
                            cblForfaits.SetItemChecked(i, true);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Élève introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void ChargerForfaits()
        {
            var forfaits = Modele.ModeleForfait.listeForfaits();
            cblForfaits.Items.Clear();
            cblForfaits.DisplayMember = "Libelleforfait";
            cblForfaits.ValueMember = "Idforfait";

            foreach (var forfait in forfaits)
            {
                cblForfaits.Items.Add(forfait);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            // Validation des champs
            if (string.IsNullOrWhiteSpace(tbNom.Text))
            {
                MessageBox.Show("Le nom est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(tbPrenom.Text))
            {
                MessageBox.Show("Le prénom est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(tbEmail.Text))
            {
                MessageBox.Show("L'email est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(tbTel.Text))
            {
                MessageBox.Show("Le numéro de téléphon est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Récupérer les IDs des forfaits cochés
            List<int> idsForfaitsSelectionnes = new List<int>();
            foreach (var item in cblForfaits.CheckedItems)
            {
                if (item is Forfait forfait)
                {
                    idsForfaitsSelectionnes.Add(forfait.Idforfait);
                }
            }

            if (idsForfaitsSelectionnes.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner au moins un forfait.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Modifier l'élève
            bool succes = Modele.ModeleEleve.ModifierEleve(
                _idEleve,
                tbNom.Text.Trim(),
                tbPrenom.Text.Trim(),
                tbEmail.Text.Trim(),
                tbTel.Text.Trim(),
                idsForfaitsSelectionnes
            );

            if (succes)
            {
                MessageBox.Show("Élève modifié avec succès !",
                               "Succès",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Erreur lors de la modification de l'élève.",
                               "Erreur",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void FormModifEleve_Load(object sender, EventArgs e)
        {
            ChargerDonneesEleve();
        }
    }
}

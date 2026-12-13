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
    public partial class FormInscriptionEleve : Form
    {
        public FormInscriptionEleve()
        {
            InitializeComponent();
        }

        private void lblMdp_Click(object sender, EventArgs e)
        {

        }

        private void FormInscriptionEleve_Load(object sender, EventArgs e)
        {
            var listeForfaits = Modele.ModeleForfait.listeForfaits();

            cblForfaits.DataSource = listeForfaits;
            cblForfaits.DisplayMember = "libelleforfait";
            cblForfaits.ValueMember = "idforfait";
        }

        private void btnAjouter_Click(object sender, EventArgs e)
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

            // Validation de l'âge minimum (15 ans)
            DateTime dateNaissance = dtpNaissance.Value.Date;
            int age = DateTime.Today.Year - dateNaissance.Year;

            // Ajustement si l'anniversaire n'est pas encore passé cette année
            if (dateNaissance.Date > DateTime.Today.AddYears(-age))
            {
                age--;
            }

            if (age < 15)
            {
                MessageBox.Show("L'élève doit avoir au moins 15 ans pour s'inscrire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Récupérer les IDs des forfaits cochés
            List<int> idsForfaitsSelectionnes = new List<int>();

            foreach (var item in cblForfaits.CheckedItems)
            {
                // Attention : utilisez le bon type et la bonne propriété
                if (item is Forfait forfait)
                {
                    idsForfaitsSelectionnes.Add(forfait.Idforfait);
                }
            }

            // Valider qu'au moins un forfait est sélectionné
            if (idsForfaitsSelectionnes.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner au moins un forfait.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ajouter l'élève
            bool succes = Modele.ModeleEleve.AjouterEleve(
                tbNom.Text.Trim(),
                tbPrenom.Text.Trim(),
                tbEmail.Text.Trim(),
                DateOnly.FromDateTime(dtpNaissance.Value.Date),
                tbTel.Text.Trim(),
                idsForfaitsSelectionnes
            );

            if (succes)
            {
                MessageBox.Show("Élève ajouté avec succès ! Un email de confirmation a été envoyé.",
                               "Succès",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Erreur lors de l'ajout de l'élève.",
                               "Erreur",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Error);
            }
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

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
    public partial class FormAjoutForfait : Form
    {
        public FormAjoutForfait()
        {
            InitializeComponent();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(tbLibelle.Text) ||
                string.IsNullOrEmpty(tbDescription.Text) ||
                string.IsNullOrEmpty(tbContenue.Text) ||
                string.IsNullOrEmpty(tbPrixForfait.Text) ||
                string.IsNullOrEmpty(tbNbHeure.Text))
            {
                MessageBox.Show("Les champs Libellé, Description, Contenu, Prix Forfait et Nombre d'heures sont obligatoires.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (!int.TryParse(tbPrixForfait.Text, out int prixForfait) || prixForfait <= 0)
            {
                MessageBox.Show("Le prix forfait doit être un entier positif.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (!int.TryParse(tbNbHeure.Text, out int nbHeures) || nbHeures < 0)
            {
                MessageBox.Show("Le nombre d'heures doit être un entier positif ou nul.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Modele.ModeleForfait.LibelleExiste(tbLibelle.Text))
            {
                MessageBox.Show("Un forfait avec ce libellé existe déjà. Veuillez en choisir un autre.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int? prixHoraire = null;

            if (!string.IsNullOrEmpty(tbPrixHoraire.Text))
            {
                if (!int.TryParse(tbPrixHoraire.Text, out int PrixHoraire) || PrixHoraire <= 0)
                {
                    MessageBox.Show("Le prix horaire doit être un entier positif.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                prixHoraire = PrixHoraire;
            }
            else if (nbHeures <= 1)
            {
                MessageBox.Show("Le prix horaire est obligatoire si le nombre d'heures est inférieur ou égal à 1.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            bool ajoutOk = Modele.ModeleForfait.AjoutForfait(
                tbLibelle.Text,
                tbDescription.Text,
                tbContenue.Text,
                prixForfait,
                nbHeures,
                prixHoraire ?? 0
            );

            if (ajoutOk)
            {
                MessageBox.Show("Forfait ajouté avec succès !");
                tbLibelle.Text = "";
                tbDescription.Text = "";
                tbContenue.Text = "";
                tbPrixForfait.Text = "";
                tbNbHeure.Text = "";
                tbPrixHoraire.Text = "";




            }
            else
            {
                MessageBox.Show("Erreur lors de l'ajout du forfait.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormAjoutForfait_Load(object sender, EventArgs e)
        {

        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tbLibelle_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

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
using System.Windows.Input;

namespace AP3_AppliC
{
    public partial class FormForfaits : Form
    {
        public FormForfaits()
        {
            InitializeComponent();
        }



        public void RemplirListeForfaits()
        {
            var forfaits = Modele.ModeleForfait.listeForfaits();

            // Créer une liste avec un élément par défaut en première position
            var listeAvecDefault = new List<dynamic>
            {
                new { Idforfait = -1, Libelleforfait = "Liste des forfaits" }
            };

            // Ajouter tous les forfaits
            listeAvecDefault.AddRange(forfaits.Select(f => new { f.Idforfait, f.Libelleforfait }));

            cbForfaits.ValueMember = "Idforfait";
            cbForfaits.DisplayMember = "Libelleforfait";
            cbForfaits.DataSource = listeAvecDefault;
            cbForfaits.SelectedIndex = 0;
        }
        private void FormForfaits_Load(object sender, EventArgs e)
        {
            RemplirListeForfaits();
            lbDetails.Visible = false;
            btnSupprimer.Visible = false;
        }

        private void cbForfaits_SelectedIndexChanged(object sender, EventArgs e)
        {
            bsForfaits_CurrentChanged(sender, e);
        }

        private void bsForfaits_CurrentChanged(object sender, EventArgs e)
        {
            int idForfait = Convert.ToInt32(cbForfaits.SelectedValue);

            // Si c'est l'option par défaut (id = -1), ne rien afficher
            if (idForfait == -1)
            {
                lbDetails.Visible = false;
                btnSupprimer.Visible = false;
                return;
            }

            // si un forfait est sélectionné dans la liste
            if (cbForfaits.SelectedIndex != -1)
            {
                lbDetails.Items.Clear();
                // récupération du forfait sélectionné depuis la base de données
                var forfaits = Modele.ModeleForfait.listeForfaits();
                Forfait F = forfaits.FirstOrDefault(f => f.Idforfait == idForfait);

                if (F != null)
                {
                    // mise à jour des infos du forfait dans la listBox
                    lbDetails.Items.Add("Identifiant : " + F.Idforfait);
                    lbDetails.Items.Add("Libellé : " + F.Libelleforfait);
                    lbDetails.Items.Add("Description : " + F.Descriptionforfait);
                    lbDetails.Items.Add("Contenu : " + F.Contenuforfait);
                    lbDetails.Items.Add("Prix du forfait : " + F.Prixforfait);
                    lbDetails.Items.Add("Nombre d'heures : " + F.Nbheures);
                    if (F.Prixhoraire > 0) {
                        lbDetails.Items.Add("Prix horaire : " + F.Prixhoraire);
                    }
                    lbDetails.Visible = true;
                    btnSupprimer.Visible = true;
                }
            }
            else
            {
                lbDetails.Visible = false;
                btnSupprimer.Visible = false;
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int idForfait = Convert.ToInt32(cbForfaits.SelectedValue);

            // Si c'est l'option par défaut (id = -1), ne rien faire
            if (idForfait == -1)
                return;

            // si un forfait est sélectionné dans la liste
            if (cbForfaits.SelectedIndex != -1)
            {
                if (MessageBox.Show("Etes vous sur de vouloir supprimer ce forfait : " + idForfait, "Suppression", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    if (Modele.ModeleForfait.SupprimerForfait(idForfait))
                    {
                        FormForfaits_Load(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("Erreur dans la suppression du forfait : \nimpossible de le supprimer, des élèves sont inscrits", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}

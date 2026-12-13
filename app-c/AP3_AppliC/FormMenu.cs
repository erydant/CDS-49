using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.EntityFrameworkCore;
using AP3_AppliC.Entities;

namespace AP3_AppliC
{
    public partial class FormMenu : Form
    {
        // Variables pour les graphiques
        private Chart chartElevesParMois;
        private Chart chartForfaits;

        public FormMenu()
        {
            InitializeComponent();
        }





        public Form activeForm = null;
        public void openChildForm(Form formEnfant)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = formEnfant;
            formEnfant.TopLevel = false;
            formEnfant.FormBorderStyle = FormBorderStyle.None;
            formEnfant.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Add(formEnfant);
            panelPrincipal.Tag = formEnfant;
            formEnfant.BringToFront();
            formEnfant.Show();
        }

        private void qUITTERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void listeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openChildForm(new FormListeEleves());
        }

        private void listeToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            openChildForm(new FormForfaits());
        }

        private void listeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            openChildForm(new FormMoniteurs(AP3_AppliC.EtatGestionMoniteur.Read));
        }

        private void ajoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openChildForm(new FormMoniteurs(AP3_AppliC.EtatGestionMoniteur.Create));
        }

        private void modificationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openChildForm(new FormMoniteurs(AP3_AppliC.EtatGestionMoniteur.Update));
        }

        private void inscriptionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openChildForm(new FormInscriptionEleve());
        }

        private void gestionDesForfaitsToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ajoutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            openChildForm(new FormAjoutForfait());
        }

        private void seDéconnectéToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private void statistiquesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openChildForm(new statistique());
        }

        private void panelPrincipal_Paint(object sender, PaintEventArgs e)
        {

        }

        private void listeToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            openChildForm(new GestionVehicules(AP3_AppliC.EtatGestionVehicule.Read_sup));
        }

        private void ajoutToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            openChildForm(new GestionVehicules(AP3_AppliC.EtatGestionVehicule.Create));
        }

        private void modifiéToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openChildForm(new GestionVehicules(AP3_AppliC.EtatGestionVehicule.Update));
        }




        private void consultationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormConsultationPlanning formPlanning = new FormConsultationPlanning();
            formPlanning.ShowDialog();
        }

        private void planifierLeçconToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openChildForm(new planifierLeçon());
        }

        private void listesuppressionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openChildForm(new FormQuestion(AP3_AppliC.EtatGestionQuestion.Read));
        }

        private void ajoutToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            openChildForm(new FormQuestion(AP3_AppliC.EtatGestionQuestion.Create));
        }

        private void modificationToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            openChildForm(new FormQuestion(AP3_AppliC.EtatGestionQuestion.Update));
        }

        private void ListeSuppressionCatégoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openChildForm(new FormGestionThemes(AP3_AppliC.EtatGestionTheme.Read));
        }

        private void AjoutCatégorieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openChildForm(new FormGestionThemes(AP3_AppliC.EtatGestionTheme.Create));
        }

        private void ModificationCatégorieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openChildForm(new FormGestionThemes(AP3_AppliC.EtatGestionTheme.Update));
        }
    }
}
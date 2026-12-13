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
    public partial class planifierLeçon : Form
    {
        private string lieuRdv;
        private int? eleveIdPreselectionne = null;
        private int? idDemandeAssociee = null;

        public planifierLeçon()
        {
            InitializeComponent();
        }

        public planifierLeçon(int idEleve) : this()
        {
            eleveIdPreselectionne = idEleve;
        }

        public planifierLeçon(int idEleve, int idDemande) : this()
        {
            eleveIdPreselectionne = idEleve;
            idDemandeAssociee = idDemande;
        }

        private void planifierLeçon_Load(object sender, EventArgs e)
        {
            // Charger les élèves actifs
            cbEleve.ValueMember = "Ideleve";
            cbEleve.DisplayMember = "NomComplet";
            cbEleve.DataSource = Modele.ModeleEleve.listeEleveNonArchive()
                .Select(e => new
                {
                    e.Ideleve,
                    NomComplet = $"{e.Nomeleve} {e.Prenomeleve}"
                })
                .OrderBy(e => e.NomComplet)
                .ToList();

            // Présélectionner l'élève si un ID a été passé
            if (eleveIdPreselectionne.HasValue)
            {
                cbEleve.SelectedValue = eleveIdPreselectionne.Value;
            }
            else
            {
                cbEleve.SelectedIndex = -1;
            }

            // Charger les moniteurs
            cbMoniteur.ValueMember = "Idmoniteur";
            cbMoniteur.DisplayMember = "NomComplet";
            cbMoniteur.DataSource = Modele.ModeleMoniteur.listeMoniteurs()
                .Select(m => new
                {
                    m.Idmoniteur,
                    NomComplet = $"{m.Nommoniteur} {m.Prenommoniteur}"
                })
                .OrderBy(m => m.NomComplet)
                .ToList();
            cbMoniteur.SelectedIndex = -1;

            // Charger les véhicules actifs (non archivés)
            cbVehicule.ValueMember = "Idvehicule";
            cbVehicule.DisplayMember = "Designation";
            cbVehicule.DataSource = Modele.ModelVehicule.listeVehicule()
                .Where(v => !v.Archiver)
                .Select(v => new
                {
                    v.Idvehicule,
                    Designation = $"{v.Immatriculation} - {v.Designation}"
                })
                .ToList();
            cbVehicule.SelectedIndex = -1;

            dtpDateHeure.MinDate = DateTime.Today;
            dtpDateHeure.Value = DateTime.Today;
            dtpDateHeure.Format = DateTimePickerFormat.Short;
            dtpDateHeure.ShowUpDown = false;

         
            nudHeure.Minimum = 8;
            nudHeure.Maximum = 18;
            nudHeure.Value = 9;

           
            nudMinutes.Minimum = 0;
            nudMinutes.Maximum = 55;
            nudMinutes.Increment = 5; 
            nudMinutes.Value = 0;

            // Charger les lieux dans la ComboBox
            ChargerLieux();
        }

        private void ChargerLieux()
        {
            // Liste des 30 lieux de rendez-vous réels à Angers
            string[] lieuxRDV = new string[]
            {
            "à l'auto-école",
            "Place du Ralliement",
            "Gare d'Angers, Place de la Gare",
            "Château d'Angers, 2 Promenade du Bout du Monde",
            "Lac de Maine, Avenue du Lac de Maine",
            "Centre Atoll, Rue de la Gabelle",
            "CHU, 4 Rue Larrey",
            "Parc Balzac, Boulevard Carnot",
            "Stade Raymond Kopa, 73 Boulevard Pierre de Coubertin",
            "Terra Botanica, Route d'Épinard",
            "Campus Belle-Beille, Boulevard Lavoisier",
            "Place Molière",
            "Jardin des Plantes, Place Pierre Mendès France",
            "Galerie Lafayette, 11 Rue Alsace Lorraine",
            "Mairie d'Angers, Place du Freppel",
            "Bibliothèque Toussaint, 49 Rue Toussaint",
            "Musée des Beaux-Arts, 14 Rue du Musée",
            "Collégiale Saint-Martin, Place de la Laiterie",
            "Parc Saint-Nicolas, Quai du Roi René",
            "Technopole, Rue Fleming",
            "Rond-Point des Haras, Boulevard du Général de Gaulle",
            "Piscine Jean Bouin, Avenue de Lattre de Tassigny",
            "Parc Anjou Aventure, Route de Beaufort",
            "La Cité, Boulevard du Doyenné",
            "Quai Ligny",
            "Pont de Verdun, Boulevard du Roi René",
            "Place Imbach",
            "Cours Saint-Laud",
            "Parking Leclerc, Route de Bouchemaine",
            "Boulevard Foch"
            };

            cbLieu.Items.AddRange(lieuxRDV);
            cbLieu.SelectedIndex = 0; // Auto-école par défaut

           
        }

        private void cbLieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            lieuRdv = cbLieu.Text;
        }

        private void btnAJOUTER_Click(object sender, EventArgs e)
        {
            // Vérifications
            if (cbEleve.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un élève.",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbMoniteur.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un moniteur.",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbVehicule.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un véhicule.",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idEleve = (int)cbEleve.SelectedValue;
            int idMoniteur = (int)cbMoniteur.SelectedValue;
            int idVehicule = (int)cbVehicule.SelectedValue;
            DateTime dateHeureLecon = dtpDateHeure.Value.Date
                .AddHours((double)nudHeure.Value)
                .AddMinutes((double)nudMinutes.Value);

            // Vérifier que la date/heure est dans le futur
            if (dateHeureLecon < DateTime.Now)
            {
                MessageBox.Show("La date et l'heure de la leçon doivent être dans le futur.",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Vérifier que c'est pendant les heures de travail (8h-19h)
            if (dateHeureLecon.Hour < 8 || dateHeureLecon.Hour >= 19)
            {
                MessageBox.Show("Les leçons de conduite sont planifiées entre 8h et 19h.",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Vérifier les disponibilités
            var disponibilite = Modele.ModeleConduire.VerifierDisponibilites(idEleve, idMoniteur, idVehicule, dateHeureLecon);

            if (!disponibilite.EstDisponible)
            {
                MessageBox.Show(disponibilite.MessageErreur, "Créneau indisponible",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Récupérer les noms pour confirmation
            string nomEleve = cbEleve.Text;
            string nomMoniteur = cbMoniteur.Text;
            string designationVehicule = cbVehicule.Text;
            string lieu = string.IsNullOrEmpty(lieuRdv) ? "Auto-École" : lieuRdv;

            // Message de confirmation
            DialogResult confirmation = MessageBox.Show(
                $"Confirmer la planification de cette leçon ?\n\n" +
                $"📚 Élève : {nomEleve}\n" +
                $"👨‍🏫 Moniteur : {nomMoniteur}\n" +
                $"🚗 Véhicule : {designationVehicule}\n" +
                $"📅 Date/Heure : {dateHeureLecon:dd/MM/yyyy à HH:mm}\n" +
                $"📍 Lieu : {lieu}",
                "Confirmation de planification",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);

            if (confirmation == DialogResult.OK)
            {
                if (Modele.ModeleConduire.PlanifierLecon(idEleve, idMoniteur, idVehicule, dateHeureLecon, lieuRdv))
                {
                    // Si cette leçon est créée suite à une demande, marquer la demande comme traitée
                    if (idDemandeAssociee.HasValue)
                    {
                        Modele.ModeleDemande.MarquerDemandeTraitee(idDemandeAssociee.Value);
                    }

                    MessageBox.Show("Leçon de conduite planifiée avec succès ! ✅",
                                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la planification de la leçon.",
                                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnFERMER_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

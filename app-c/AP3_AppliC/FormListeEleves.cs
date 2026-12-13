using AP3_AppliC.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace AP3_AppliC
{
    public partial class FormListeEleves : Form
    {
        private List<dynamic> elevesComplets; // Stocke tous les élèves pour le filtrage

        public FormListeEleves()
        {
            InitializeComponent();
        }

        private void FormListeEleves_Load(object sender, EventArgs e)
        {
            ChargerEleves();

            // Configurer le DataGridView pour la sélection de ligne complète
            dgvEleves.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEleves.MultiSelect = false;
            ConfigurerMenuContextuelLecons();
            dgvForfaits.Visible = false;
        }

        private void ChargerEleves()
        {
            var elevesAvecDetails = Modele.ModeleEleve.listeElevesAvecHeures();

            elevesComplets = elevesAvecDetails
                .Select(x => new
                {
                    x.Ideleve,
                    x.IsArchive,
                    x.Nomeleve,
                    x.Prenomeleve,
                    x.Emaileleve,
                    x.Datenaissanceeleve,
                    x.Teleleve,
                    HeuresRealisees = x.Conduires.Count,
                    PrixPaye = CalculerPrixPaye(x)
                }).OrderBy(x => x.Nomeleve).Cast<dynamic>().ToList();

            AppliquerFiltres();
        }

        private void AppliquerFiltres()
        {
            if (elevesComplets == null)
                return;

            var elevesFiltres = elevesComplets.AsEnumerable();

            // Filtre par recherche (nom, prénom, email)
            if (!string.IsNullOrWhiteSpace(txtRecherche?.Text))
            {
                string recherche = txtRecherche.Text.ToLower();
                elevesFiltres = elevesFiltres.Where(x =>
                    x.Nomeleve.ToString().ToLower().Contains(recherche) ||
                    x.Prenomeleve.ToString().ToLower().Contains(recherche) ||
                    x.Emaileleve.ToString().ToLower().Contains(recherche)
                );
            }

            bsEleves.DataSource = elevesFiltres.ToList();
            dgvEleves.DataSource = bsEleves;

            // Configurer les en-têtes des colonnes
            if (dgvEleves.Columns.Count > 0)
            {
                dgvEleves.Columns[0].HeaderText = "Identifiant";
                dgvEleves.Columns[0].Visible = false;
                dgvEleves.Columns[1].HeaderText = "Archivé?";
                dgvEleves.Columns[2].HeaderText = "Nom";
                dgvEleves.Columns[3].HeaderText = "Prénom";
                dgvEleves.Columns[4].HeaderText = "Email";
                dgvEleves.Columns[5].HeaderText = "Date de Naissance";
                dgvEleves.Columns[6].HeaderText = "Numéro de téléphone";
                dgvEleves.Columns[7].HeaderText = "Heures Réalisées";
                dgvEleves.Columns[8].HeaderText = "Prix Payé (€)";
            }
        }

        private void TxtRecherche_TextChanged(object sender, EventArgs e)
        {
            AppliquerFiltres();
        }

        private void BtnReinitialiserFiltres_Click(object sender, EventArgs e)
        {
            txtRecherche.Text = string.Empty;
            AppliquerFiltres();
        }

        private decimal CalculerPrixPaye(Eleve eleve)
        {
            if (eleve == null || eleve.Inscrires == null || eleve.Conduires == null)
                return 0;

            decimal totalPrix = 0;

            // Tri des inscriptions par date (la plus ancienne en premier)
            var inscriptionsTriees = eleve.Inscrires
                .OrderBy(i => i.Dateinscription)
                .ToList();

            // Tri des heures de conduite par date (la plus ancienne en premier)
            var heuresConduiteTriees = eleve.Conduires
                .OrderBy(c => c.Heuredebut)
                .ToList();

            // Si l'élève n'a aucune inscription, retour 0
            if (!inscriptionsTriees.Any())
                return 0;

            // Pour chaque inscription, compter les heures réalisées entre cette inscription et la suivante
            for (int i = 0; i < inscriptionsTriees.Count; i++)
            {
                var inscription = inscriptionsTriees[i];
                var forfait = inscription.IdforfaitNavigation;

                if (forfait == null)
                    continue;

                DateTime dateDebutForfait = inscription.Dateinscription.ToDateTime(TimeOnly.MinValue);
                DateTime? dateFinForfait = (i < inscriptionsTriees.Count - 1)
                    ? inscriptionsTriees[i + 1].Dateinscription.ToDateTime(TimeOnly.MinValue)
                    : (DateTime?)null;

                // Filtrer les heures réalisées PENDANT ce forfait
                var heuresPourCeForfait = heuresConduiteTriees
                    .Where(c => c.Heuredebut >= dateDebutForfait &&
                               (!dateFinForfait.HasValue || c.Heuredebut < dateFinForfait.Value))
                    .ToList();

                // Si c'est un forfait à l'heure (ex: Leçon de perfectionnement)
                if (forfait.Prixhoraire.HasValue && forfait.Prixhoraire > 0)
                {
                    totalPrix += heuresPourCeForfait.Count * forfait.Prixhoraire.Value;
                }
                // Si c'est un forfait classique (prix fixe)
                else if (forfait.Prixforfait.HasValue)
                {
                    totalPrix += forfait.Prixforfait.Value;
                }
            }

            return totalPrix;
        }



        private void voirSesForfaitsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Type type = bsEleves.Current.GetType();
            int idE = (int)type.GetProperty("Ideleve").GetValue(bsEleves.Current, null);
            List<Inscrire> lesForfaits = Modele.ModeleEleve.listeForfaitsParEleve(idE);
            if (lesForfaits.Count != 0)
            {
                bsForfaitsparEleve.DataSource = (lesForfaits).Select(static x => new
                {
                    x.Idforfait,
                    x.IdforfaitNavigation.Libelleforfait,
                    x.Dateinscription,
                    x.IdforfaitNavigation.Prixforfait,
                    x.IdforfaitNavigation.Nbheures
                });
                dgvForfaits.DataSource = bsForfaitsparEleve;
                dgvForfaits.Columns[0].HeaderText = "Identifiant";
                dgvForfaits.Columns[1].HeaderText = "Libellé";
                dgvForfaits.Columns[2].HeaderText = "Date Inscription";
                dgvForfaits.Columns[3].HeaderText = "Prix";
                dgvForfaits.Columns[4].HeaderText = "Nb Heures";
                dgvForfaits.Visible = true;
            }
            else
            {
                dgvForfaits.Visible = false;
                MessageBox.Show("Pas d'inscription pour cet élève");
            }
        }

        private void dgvEleves_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvEleves_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dgvForfaits.Visible = false;
            dgvLecons.Visible = false;
        }

        private void dgvEleves_Click(object sender, EventArgs e)
        {
            dgvForfaits.Visible = false;
            dgvLecons.Visible = false;
        }

        private void OuvrirFormulaireModification()
        {
            if (bsEleves.Current != null)
            {
                System.Type type = bsEleves.Current.GetType();
                int idE = (int)type.GetProperty("Ideleve").GetValue(bsEleves.Current, null);

                FormModifEleve formModifier = new FormModifEleve(idE);
                formModifier.ShowDialog();

                // Rafraîchir la liste après modification
                ChargerEleves();
            }
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void attribuerUnForfaitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Type type = bsEleves.Current.GetType();
            int idE = (int)type.GetProperty("Ideleve").GetValue(bsEleves.Current, null);
            FormAttribuerForfait F = new FormAttribuerForfait(idE);
            F.Show();
        }

        private void archiToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void archiverLélèveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Type type = bsEleves.Current.GetType();
            int idE = (int)type.GetProperty("Ideleve").GetValue(bsEleves.Current, null);
            Eleve eleve = new Eleve();
            eleve = Modele.ModeleEleve.RecupererEleve(idE);
            DialogResult confirmation = MessageBox.Show(
            $"Êtes-vous sûr de vouloir archiver cet élève ?\n\n" +
            $"Nom : {eleve.Nomeleve}\n" +
            $"Prénom : {eleve.Prenomeleve}\n" +
            $"Email : {eleve.Emaileleve}\n\n" +
            $"Cette action marquera l'élève comme archivé.",
            "Confirmation d'archivage",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Question);

            // Si l'admin confirme
            if (confirmation == DialogResult.OK)
            {
                if (Modele.ModeleEleve.ArchiverEleve(idE))
                {
                    MessageBox.Show($"L'élève {eleve.Prenomeleve} {eleve.Nomeleve} a été archivé avec succès.",
                                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Rafraîchir la liste
                    ChargerEleves();
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'archivage de l'élève.",
                                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void désarchiverLélèveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Type type = bsEleves.Current.GetType();
            int idE = (int)type.GetProperty("Ideleve").GetValue(bsEleves.Current, null);
            Eleve eleve = new Eleve();
            eleve = Modele.ModeleEleve.RecupererEleve(idE);

            // Vérifier si l'élève est bien archivé
            if (!eleve.IsArchive)
            {
                MessageBox.Show("Cet élève n'est pas archivé.",
                                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirmation = MessageBox.Show(
            $"Êtes-vous sûr de vouloir désarchiver cet élève ?\n\n" +
            $"Nom : {eleve.Nomeleve}\n" +
            $"Prénom : {eleve.Prenomeleve}\n" +
            $"Email : {eleve.Emaileleve}\n\n" +
            $"Cette action réactivera le compte de l'élève.",
            "Confirmation de désarchivage",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Question);

            // Si l'admin confirme
            if (confirmation == DialogResult.OK)
            {
                if (Modele.ModeleEleve.DesarchiverEleve(idE))
                {
                    MessageBox.Show($"L'élève {eleve.Prenomeleve} {eleve.Nomeleve} a été désarchivé avec succès.",
                                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Rafraîchir la liste
                    ChargerEleves();
                }
                else
                {
                    MessageBox.Show("Erreur lors du désarchivage de l'élève.",
                                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void modifierLélèveToolStripMenuItem_Click(object sender, EventArgs e)
        {


            OuvrirFormulaireModification();
        }

        private void voirSesLeçonsÀVenirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Type type = bsEleves.Current.GetType();
            int idE = (int)type.GetProperty("Ideleve").GetValue(bsEleves.Current, null);

            List<Conduire> lesLecons = Modele.ModeleConduire.ListeLeconsParEleve(idE);

            // Filtrer uniquement les leçons à venir
            DateTime maintenant = DateTime.Now;
            var leconsAVenir = lesLecons.Where(l => l.Heuredebut >= maintenant).ToList();

            if (leconsAVenir.Count != 0)
            {
                // Préparer les données pour affichage
                var dataLecons = leconsAVenir.Select(x => new
                {
                    Date = x.Heuredebut.ToString("dd/MM/yyyy"),
                    Heure = x.Heuredebut.ToString("HH:mm"),
                    Moniteur = $"{x.IdmoniteurNavigation?.Prenommoniteur} {x.IdmoniteurNavigation?.Nommoniteur}",
                    Véhicule = x.IdvehiculeNavigation?.Immatriculation ?? "N/A",
                    Lieu_de_RDV = string.IsNullOrEmpty(x.Lieurdv) ? "Auto-École (par défaut)" : x.Lieurdv
                }).ToList();

                bsLeconsParEleve.DataSource = dataLecons;
                dgvLecons.DataSource = bsLeconsParEleve;

                // IMPORTANT : Forcer le type de la colonne Lieu
                if (dgvLecons.Columns["Lieu_de_RDV"] != null)
                {
                    dgvLecons.Columns["Lieu_de_RDV"].ValueType = typeof(string);
                }

                // Configurer les en-têtes
                dgvLecons.Columns["Date"].HeaderText = "Date";
                dgvLecons.Columns["Heure"].HeaderText = "Heure";
                dgvLecons.Columns["Moniteur"].HeaderText = "Moniteur";
                dgvLecons.Columns["Véhicule"].HeaderText = "Véhicule";
                dgvLecons.Columns["Lieu_de_RDV"].HeaderText = "Lieu de RDV";

                // Largeur des colonnes
                dgvLecons.Columns["Date"].Width = 100;
                dgvLecons.Columns["Heure"].Width = 70;
                dgvLecons.Columns["Moniteur"].Width = 180;
                dgvLecons.Columns["Véhicule"].Width = 110;
                dgvLecons.Columns["Lieu_de_RDV"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                // Style bleu pour les leçons à venir
                dgvLecons.DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 251); // Bleu clair
                dgvLecons.DefaultCellStyle.ForeColor = Color.FromArgb(41, 128, 185); // Bleu foncé
                dgvLecons.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(220, 237, 246);

                dgvLecons.Visible = true;
            }
            else
            {
                dgvLecons.Visible = false;
                MessageBox.Show("Aucune leçon de conduite à venir pour cet élève",
                    "Pas de leçons à venir",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        private void ConfigurerMenuContextuelLecons()
        {
            // Créer le menu contextuel
            ContextMenuStrip menuLecons = new ContextMenuStrip();

            // Option pour modifier le créneau
            ToolStripMenuItem modifierCreneauItem = new ToolStripMenuItem
            {
                Text = "Modifier le créneau de la leçon",
                Name = "modifierCreneauToolStripMenuItem"
            };
            modifierCreneauItem.Click += ModifierCreneauLeconToolStripMenuItem_Click;

            // Option pour annuler la leçon
            ToolStripMenuItem annulerLeconItem = new ToolStripMenuItem
            {
                Text = "Annuler cette leçon",
                Name = "annulerLeconToolStripMenuItem"
            };
            annulerLeconItem.Click += AnnulerLeconToolStripMenuItem_Click;

            menuLecons.Items.Add(modifierCreneauItem);
            menuLecons.Items.Add(annulerLeconItem);

            // Attacher au DataGridView
            dgvLecons.ContextMenuStrip = menuLecons;
        }

        private void ModifierCreneauLeconToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvLecons.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une leçon à modifier.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Récupérer les informations de la leçon sélectionnée
            DataGridViewRow row = dgvLecons.SelectedRows[0];

            string dateStr = row.Cells["Date"].Value?.ToString();
            string heureStr = row.Cells["Heure"].Value?.ToString();
            string moniteur = row.Cells["Moniteur"].Value?.ToString();
            string vehicule = row.Cells["Véhicule"].Value?.ToString();

            // Reconstituer la date/heure
            if (!DateTime.TryParseExact($"{dateStr} {heureStr}", "dd/MM/yyyy HH:mm",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime heureDebut))
            {
                MessageBox.Show("Erreur lors de la lecture de la date.",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Récupérer l'ID de l'élève actuel
            System.Type type = bsEleves.Current.GetType();
            int idEleve = (int)type.GetProperty("Ideleve").GetValue(bsEleves.Current, null);

            // Récupérer la leçon complète depuis la base
            using (var context = new Ap3JjjContext())
            {
                var leconSelectionnee = context.Conduires
                    .Include(c => c.IdeleveNavigation)
                    .Include(c => c.IdmoniteurNavigation)
                    .Include(c => c.IdvehiculeNavigation)
                    .FirstOrDefault(c => c.Ideleve == idEleve && c.Heuredebut == heureDebut);

                if (leconSelectionnee == null)
                {
                    MessageBox.Show("Leçon introuvable.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Créer le formulaire de modification
                Form formModif = new Form
                {
                    Text = "Modifier le créneau de la leçon",
                    Size = new Size(450, 280),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    BackColor = Color.FromArgb(43, 43, 45),
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                // Informations sur l'élève
                Label lblEleve = new Label
                {
                    Text = $"Élève : {leconSelectionnee.IdeleveNavigation.Prenomeleve} {leconSelectionnee.IdeleveNavigation.Nomeleve}",
                    Location = new Point(20, 20),
                    Size = new Size(400, 25),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold)
                };

                // Créneau actuel
                Label lblCreneauActuel = new Label
                {
                    Text = $"Créneau actuel : {leconSelectionnee.Heuredebut:dd/MM/yyyy à HH:mm}",
                    Location = new Point(20, 50),
                    Size = new Size(400, 25),
                    ForeColor = Color.LightGray,
                    Font = new Font("Segoe UI", 9)
                };

                // Nouvelle date
                Label lblNouvelleDate = new Label
                {
                    Text = "Nouvelle date :",
                    Location = new Point(20, 90),
                    Size = new Size(120, 25),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9)
                };

                DateTimePicker dtpDate = new DateTimePicker
                {
                    Location = new Point(20, 115),
                    Size = new Size(200, 25),
                    Format = DateTimePickerFormat.Short,
                    MinDate = DateTime.Today,
                    Value = leconSelectionnee.Heuredebut.Date
                };

                // Nouvelle heure
                Label lblNouvelleHeure = new Label
                {
                    Text = "Nouvelle heure :",
                    Location = new Point(247, 90),
                    Size = new Size(120, 25),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9)
                };

                // Heure (NumericUpDown)
                NumericUpDown nudHeure = new NumericUpDown
                {
                    Location = new Point(247, 115),
                    Size = new Size(60, 25),
                    Minimum = 8,
                    Maximum = 18,
                    Value = leconSelectionnee.Heuredebut.Hour
                };

                Label lblHeureH = new Label
                {
                    Text = "h",
                    Location = new Point(312, 117),
                    Size = new Size(20, 25),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9)
                };

                // Minutes (NumericUpDown)
                NumericUpDown nudMinutes = new NumericUpDown
                {
                    Location = new Point(335, 115),
                    Size = new Size(60, 25),
                    Minimum = 0,
                    Maximum = 55,
                    Increment = 5,
                    Value = (leconSelectionnee.Heuredebut.Minute / 5) * 5 // Arrondir aux 5 minutes
                };

                // Bouton Modifier
                Button btnModifier = new Button
                {
                    Text = "✅ Modifier",
                    Location = new Point(100, 180),
                    Size = new Size(120, 40),
                    BackColor = Color.FromArgb(46, 204, 113),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };

                // Bouton Annuler
                Button btnAnnuler = new Button
                {
                    Text = "❌ Annuler",
                    Location = new Point(240, 180),
                    Size = new Size(120, 40),
                    BackColor = Color.FromArgb(214, 40, 40),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };

                // Événement du bouton Modifier
                btnModifier.Click += (s, ev) =>
                {
                    // Créer la nouvelle date/heure
                    DateTime nouvelleDate = dtpDate.Value.Date
                        .AddHours((double)nudHeure.Value)
                        .AddMinutes((double)nudMinutes.Value);

                    // Validation : date dans le futur
                    if (nouvelleDate < DateTime.Now)
                    {
                        MessageBox.Show("La nouvelle date doit être dans le futur.",
                            "Date invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Validation : horaires d'ouverture (8h-19h)
                    if (nouvelleDate.Hour < 8 || nouvelleDate.Hour >= 19)
                    {
                        MessageBox.Show("Les leçons sont planifiées entre 8h et 19h.",
                            "Horaire invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Appeler la méthode de modification depuis le modèle
                    if (Modele.ModeleConduire.ModifierCreneauLecon(leconSelectionnee, nouvelleDate))
                    {
                        MessageBox.Show("Le créneau a été modifié avec succès.",
                            "Modification réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        formModif.DialogResult = DialogResult.OK;
                        formModif.Close();
                    }
                };

                // Événement du bouton Annuler
                btnAnnuler.Click += (s, ev) =>
                {
                    formModif.DialogResult = DialogResult.Cancel;
                    formModif.Close();
                };

                // Ajouter les contrôles au formulaire
                formModif.Controls.Add(lblEleve);
                formModif.Controls.Add(lblCreneauActuel);
                formModif.Controls.Add(lblNouvelleDate);
                formModif.Controls.Add(dtpDate);
                formModif.Controls.Add(lblNouvelleHeure);
                formModif.Controls.Add(nudHeure);
                formModif.Controls.Add(lblHeureH);
                formModif.Controls.Add(nudMinutes);
                formModif.Controls.Add(btnModifier);
                formModif.Controls.Add(btnAnnuler);

                // Afficher le formulaire
                if (formModif.ShowDialog() == DialogResult.OK)
                {
                    // Rafraîchir l'affichage des leçons
                    voirSesLeçonsÀVenirToolStripMenuItem_Click(sender, e);
                }
            }
        }

        private void AnnulerLeconToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvLecons.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une leçon à annuler.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Récupérer les informations de la leçon sélectionnée
            DataGridViewRow row = dgvLecons.SelectedRows[0];

            string dateStr = row.Cells["Date"].Value?.ToString();
            string heureStr = row.Cells["Heure"].Value?.ToString();
            string moniteur = row.Cells["Moniteur"].Value?.ToString();
            string vehicule = row.Cells["Véhicule"].Value?.ToString();
            string lieu = row.Cells["Lieu_de_RDV"].Value?.ToString();

            // Reconstituer la date/heure
            if (!DateTime.TryParseExact($"{dateStr} {heureStr}", "dd/MM/yyyy HH:mm",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime heureDebut))
            {
                MessageBox.Show("Erreur lors de la lecture de la date.",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Récupérer l'ID de l'élève actuel
            System.Type type = bsEleves.Current.GetType();
            int idEleve = (int)type.GetProperty("Ideleve").GetValue(bsEleves.Current, null);

            // Récupérer la leçon complète depuis la base
            using (var context = new Ap3JjjContext())
            {
                var lecon = context.Conduires
                    .Include(c => c.IdeleveNavigation)
                    .Include(c => c.IdmoniteurNavigation)
                    .Include(c => c.IdvehiculeNavigation)
                    .FirstOrDefault(c => c.Ideleve == idEleve && c.Heuredebut == heureDebut);

                if (lecon == null)
                {
                    MessageBox.Show("Leçon introuvable.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Message de confirmation
                string message = $"Êtes-vous sûr de vouloir annuler cette leçon ?\n\n" +
                                 $"📅 Date : {lecon.Heuredebut:dd/MM/yyyy à HH:mm}\n" +
                                 $"👨‍🏫 Moniteur : {moniteur}\n" +
                                 $"🚗 Véhicule : {vehicule}\n" +
                                 $"📍 Lieu : {lieu}\n\n" +
                                 $"⚠️ Cette action est irréversible !";

                DialogResult confirmation = MessageBox.Show(message,
                    "Confirmation d'annulation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmation == DialogResult.Yes)
                {
                    if (Modele.ModeleConduire.SupprimerLecon(lecon))
                    {
                        MessageBox.Show("La leçon a été annulée avec succès.",
                            "Annulation réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Rafraîchir l'affichage
                        voirSesLeçonsÀVenirToolStripMenuItem_Click(sender, e);
                    }
                }
            }
        }

        /// <summary>
        /// Ouvre le formulaire de bilan financier/facture pour l'élève sélectionné
        /// </summary>
        private void VoirBilanFinancierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (bsEleves.Current == null)
            {
                MessageBox.Show("Veuillez sélectionner un élève.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Récupérer l'ID de l'élève
            System.Type type = bsEleves.Current.GetType();
            int idEleve = (int)type.GetProperty("Ideleve").GetValue(bsEleves.Current, null);

            // Ouvrir le formulaire de bilan financier
            FormBilanFinancier formBilan = new FormBilanFinancier(idEleve);
            formBilan.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Vérifier s'il y a des demandes non traitées avant d'ouvrir le formulaire
            var demandes = Modele.ModeleDemande.ListeDemandesNonTraitees();

            if (demandes.Count == 0)
            {
                MessageBox.Show("Aucune demande non traitée à afficher.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            formVoirDemande formDemande = new formVoirDemande();
            formDemande.ShowDialog();
        }
    }
}
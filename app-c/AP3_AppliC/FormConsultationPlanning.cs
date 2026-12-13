using AP3_AppliC.Entities;
using AP3_AppliC.Modele;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AP3_AppliC
{
    public partial class FormConsultationPlanning : Form
    {
        private MonthCalendar calendar;
        private ListBox lbLeconsDuJour;
        private Panel panelFiltres;
        private ComboBox cbFiltreEleve;
        private ComboBox cbFiltreMoniteur;
        private ComboBox cbFiltreVehicule;
        private Button btnAppliquerFiltres;
        private Button btnResetFiltres;
        private Label lblStats;
        private Label lblDateSelectionnee;
        private Panel panelDetails;
        private Button btnFermer;

        private List<Conduire> toutesLesLecons;
        private List<Conduire> leconsFiltrees;

        public FormConsultationPlanning()
        {
            InitializeComponent(); // Appel du Designer (vide)
            InitialiserInterface(); // Appel de notre code personnalisé
        }

        private void InitialiserInterface()
        {
            this.Text = "📅 Consultation du Planning";
            this.Size = new Size(1050, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(43, 43, 45);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // TITRE
            Label lblTitre = new Label
            {
                Text = "Consultation du Planning des Leçons",
                Location = new Point(15, 15),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };
            this.Controls.Add(lblTitre);

            CreerPanelFiltres();
            CreerCalendrier();
            CreerPanelDetails();
            CreerBoutonFermer();

            lblStats = new Label
            {
                Location = new Point(360, 625),
                Size = new Size(750, 30),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(127, 140, 141),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(lblStats);

            ChargerDonnees();
        }

        private void CreerPanelFiltres()
        {
            panelFiltres = new Panel
            {
                Location = new Point(15, 55),
                Size = new Size(250, 560),
                BackColor = Color.FromArgb(43, 43, 45),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitreFiltres = new Label
            {
                Text = "Filtres",
                Location = new Point(15, 15),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };
            panelFiltres.Controls.Add(lblTitreFiltres);

            // Filtre Élève
            Label lblEleve = new Label
            {
                Text = "Élève :",
                Location = new Point(15, 60),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };
            panelFiltres.Controls.Add(lblEleve);

            cbFiltreEleve = new ComboBox
            {
                Location = new Point(15, 85),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            panelFiltres.Controls.Add(cbFiltreEleve);

            // Filtre Moniteur
            Label lblMoniteur = new Label
            {
                Text = "Moniteur :",
                Location = new Point(15, 130),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };
            panelFiltres.Controls.Add(lblMoniteur);

            cbFiltreMoniteur = new ComboBox
            {
                Location = new Point(15, 155),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            panelFiltres.Controls.Add(cbFiltreMoniteur);

            // Filtre Véhicule
            Label lblVehicule = new Label
            {
                Text = "Véhicule :",
                Location = new Point(15, 200),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };
            panelFiltres.Controls.Add(lblVehicule);

            cbFiltreVehicule = new ComboBox
            {
                Location = new Point(15, 225),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };
            panelFiltres.Controls.Add(cbFiltreVehicule);

            // Boutons
            btnAppliquerFiltres = new Button
            {
                Text = "✅ Appliquer les filtres",
                Location = new Point(15, 270),
                Size = new Size(220, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAppliquerFiltres.FlatAppearance.BorderSize = 0;
            btnAppliquerFiltres.Click += BtnAppliquerFiltres_Click;
            panelFiltres.Controls.Add(btnAppliquerFiltres);

            btnResetFiltres = new Button
            {
                Text = "Réinitialiser",
                Location = new Point(15, 315),
                Size = new Size(220, 32),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnResetFiltres.FlatAppearance.BorderSize = 0;
            btnResetFiltres.Click += BtnResetFiltres_Click;
            panelFiltres.Controls.Add(btnResetFiltres);

            // Légende
            Label lblLegende = new Label
            {
                Text = "Légende :",
                Location = new Point(15, 400),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };
            panelFiltres.Controls.Add(lblLegende);


            Label lblBleu = new Label
            {
                Text = "Jours avec leçons en gras",
                Location = new Point(15, 430),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9)
            };
            panelFiltres.Controls.Add(lblBleu);

            this.Controls.Add(panelFiltres);
        }

        private void CreerCalendrier()
        {
            calendar = new MonthCalendar
            {
                Location = new Point(263, 55),
                CalendarDimensions = new Size(2, 2),
                MaxSelectionCount = 1,
                Font = new Font("Segoe UI", 6F),
                ShowToday = true,
                ShowTodayCircle = true,
                FirstDayOfWeek = Day.Monday
            };
            calendar.DateChanged += Calendar_DateChanged;
            this.Controls.Add(calendar);
        }

        private void CreerPanelDetails()
        {
            panelDetails = new Panel
            {
                Location = new Point(720, 55),
                Size = new Size(300, 560),
                BackColor = Color.FromArgb(43,43,45),
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true
            };

            lblDateSelectionnee = new Label
            {
                Text = "Sélectionnez une date",
                Location = new Point(10, 10),
                Size = new Size(280, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelDetails.Controls.Add(lblDateSelectionnee);

            lbLeconsDuJour = new ListBox
            {
                Location = new Point(10, 45),
                Size = new Size(275, 360),
                Font = new Font("Segoe UI", 8),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(43, 43, 45),
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 110
            };
            lbLeconsDuJour.DrawItem += LbLeconsDuJour_DrawItem;
            panelDetails.Controls.Add(lbLeconsDuJour);

            Button btnModifierLecon = new Button
            {
                Text = "✏️ Modifier le créneau",
                Location = new Point(10, 415),
                Size = new Size(280, 40),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false,
                Name = "btnModifierLecon"
            };
            btnModifierLecon.FlatAppearance.BorderSize = 0;
            btnModifierLecon.Click += BtnModifierLecon_Click;
            panelDetails.Controls.Add(btnModifierLecon);

            Button btnAnnulerLecon = new Button
            {
                Text = "❌ Annuler la leçon sélectionnée",
                Location = new Point(10, 465),
                Size = new Size(280, 40),
                BackColor = Color.FromArgb(214, 40, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false,
                Name = "btnAnnulerLecon"
            };
            btnAnnulerLecon.FlatAppearance.BorderSize = 0;
            btnAnnulerLecon.Click += BtnAnnulerLecon_Click;
            panelDetails.Controls.Add(btnAnnulerLecon);

            this.Controls.Add(panelDetails);
        }

        private void CreerBoutonFermer()
        {
            btnFermer = new Button
            {
                Text = "FERMER",
                Location = new Point(430, 575),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(214, 40, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnFermer.FlatAppearance.BorderSize = 0;
            btnFermer.Click += (s, e) => this.Close();
            this.Controls.Add(btnFermer);
        }

        private void ChargerDonnees()
        {
            using (var context = new Ap3JjjContext())
            {
                toutesLesLecons = context.Conduires
                    .Include(c => c.IdeleveNavigation)
                    .Include(c => c.IdmoniteurNavigation)
                    .Include(c => c.IdvehiculeNavigation)
                    .OrderBy(c => c.Heuredebut)
                    .ToList();

                leconsFiltrees = new List<Conduire>(toutesLesLecons);

                ChargerFiltres();
                MettreAJourCalendrier();
                AfficherStatistiques();
                AfficherLeconsDuJour(DateTime.Today);
            }
        }

        private void ChargerFiltres()
        {
            // Élèves
            var eleves = ModeleEleve.listeEleveNonArchive()
                .Select(e => new { e.Ideleve, NomComplet = $"{e.Nomeleve} {e.Prenomeleve}" })
                .OrderBy(e => e.NomComplet)
                .ToList();

            cbFiltreEleve.Items.Add(new { Ideleve = 0, NomComplet = "-- Tous les élèves --" });
            foreach (var eleve in eleves)
                cbFiltreEleve.Items.Add(eleve);
            cbFiltreEleve.DisplayMember = "NomComplet";
            cbFiltreEleve.ValueMember = "Ideleve";
            cbFiltreEleve.SelectedIndex = 0;

            // Moniteurs
            var moniteurs = ModeleMoniteur.listeMoniteurs()
                .Select(m => new { m.Idmoniteur, NomComplet = $"{m.Nommoniteur} {m.Prenommoniteur}" })
                .OrderBy(m => m.NomComplet)
                .ToList();

            cbFiltreMoniteur.Items.Add(new { Idmoniteur = 0, NomComplet = "-- Tous les moniteurs --" });
            foreach (var moniteur in moniteurs)
                cbFiltreMoniteur.Items.Add(moniteur);
            cbFiltreMoniteur.DisplayMember = "NomComplet";
            cbFiltreMoniteur.ValueMember = "Idmoniteur";
            cbFiltreMoniteur.SelectedIndex = 0;

            // Véhicules
            var vehicules = ModelVehicule.listeVehicule()
                .Select(v => new { v.Idvehicule, Designation = $"{v.Immatriculation} - {v.Designation}" })
                .ToList();

            cbFiltreVehicule.Items.Add(new { Idvehicule = 0, Designation = "-- Tous les véhicules --" });
            foreach (var vehicule in vehicules)
                cbFiltreVehicule.Items.Add(vehicule);
            cbFiltreVehicule.DisplayMember = "Designation";
            cbFiltreVehicule.ValueMember = "Idvehicule";
            cbFiltreVehicule.SelectedIndex = 0;
        }

        private void BtnAppliquerFiltres_Click(object sender, EventArgs e)
        {
            leconsFiltrees = new List<Conduire>(toutesLesLecons);

            // Filtre élève
            if (cbFiltreEleve.SelectedIndex > 0)
            {
                dynamic eleveSelectionne = cbFiltreEleve.SelectedItem;
                int idEleve = eleveSelectionne.Ideleve;
                leconsFiltrees = leconsFiltrees.Where(l => l.Ideleve == idEleve).ToList();
            }

            // Filtre moniteur
            if (cbFiltreMoniteur.SelectedIndex > 0)
            {
                dynamic moniteurSelectionne = cbFiltreMoniteur.SelectedItem;
                int idMoniteur = moniteurSelectionne.Idmoniteur;
                leconsFiltrees = leconsFiltrees.Where(l => l.Idmoniteur == idMoniteur).ToList();
            }

            // Filtre véhicule
            if (cbFiltreVehicule.SelectedIndex > 0)
            {
                dynamic vehiculeSelectionne = cbFiltreVehicule.SelectedItem;
                int idVehicule = vehiculeSelectionne.Idvehicule;
                leconsFiltrees = leconsFiltrees.Where(l => l.Idvehicule == idVehicule).ToList();
            }

            MettreAJourCalendrier();
            AfficherStatistiques();
            AfficherLeconsDuJour(calendar.SelectionStart);

            MessageBox.Show($"{leconsFiltrees.Count} leçon(s) trouvée(s)",
                "Filtres appliqués", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnResetFiltres_Click(object sender, EventArgs e)
        {
            cbFiltreEleve.SelectedIndex = 0;
            cbFiltreMoniteur.SelectedIndex = 0;
            cbFiltreVehicule.SelectedIndex = 0;

            leconsFiltrees = new List<Conduire>(toutesLesLecons);

            MettreAJourCalendrier();
            AfficherStatistiques();
            AfficherLeconsDuJour(calendar.SelectionStart);
        }

        private void MettreAJourCalendrier()
        {
            var datesAvecLecons = leconsFiltrees
                .Select(l => l.Heuredebut.Date)
                .Distinct()
                .ToArray();

            calendar.BoldedDates = datesAvecLecons;
        }

        private void Calendar_DateChanged(object sender, DateRangeEventArgs e)
        {
            AfficherLeconsDuJour(e.Start);
        }

        private void AfficherLeconsDuJour(DateTime date)
        {
            lblDateSelectionnee.Text = $"📅 {date:dddd dd MMMM yyyy}";

            var leconsDuJour = leconsFiltrees
                .Where(l => l.Heuredebut.Date == date.Date)
                .OrderBy(l => l.Heuredebut)
                .ToList();

            lbLeconsDuJour.Items.Clear();

            // Trouver les boutons
            Button btnAnnuler = panelDetails.Controls.Find("btnAnnulerLecon", false).FirstOrDefault() as Button;
            Button btnModifier = panelDetails.Controls.Find("btnModifierLecon", false).FirstOrDefault() as Button;

            if (leconsDuJour.Count == 0)
            {
                lbLeconsDuJour.Items.Add("Aucune leçon ce jour");
                if (btnAnnuler != null)
                    btnAnnuler.Visible = false;
                if (btnModifier != null)
                    btnModifier.Visible = false;
            }
            else
            {
                foreach (var lecon in leconsDuJour)
                {
                    lbLeconsDuJour.Items.Add(lecon);
                }

                // Afficher les boutons
                if (btnAnnuler != null)
                    btnAnnuler.Visible = true;
                if (btnModifier != null)
                    btnModifier.Visible = true;
            }
        }

        private void LbLeconsDuJour_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            var lecon = lbLeconsDuJour.Items[e.Index] as Conduire;

            if (lecon == null)
            {
                e.Graphics.DrawString(
                    lbLeconsDuJour.Items[e.Index].ToString(),
                    new Font("Segoe UI", 9, FontStyle.Italic),
                    Brushes.Gray,
                    e.Bounds.Left + 10,
                    e.Bounds.Top + 35
                );
            }
            else
            {
                Rectangle cardRect = new Rectangle(
                    e.Bounds.Left + 5,
                    e.Bounds.Top + 5,
                    e.Bounds.Width - 10,
                    e.Bounds.Height - 10
                );

                e.Graphics.FillRectangle(Brushes.White, cardRect);
                e.Graphics.DrawRectangle(Pens.LightGray, cardRect);

                // Bande colorée
                Rectangle bandeRect = new Rectangle(cardRect.Left, cardRect.Top, 5, cardRect.Height);
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(214, 40, 40)), bandeRect);

                int x = cardRect.Left + 15;
                int y = cardRect.Top + 8;

                // Heure
                e.Graphics.DrawString(
                    $" {lecon.Heuredebut:HH:mm}",
                    new Font("Segoe UI", 10, FontStyle.Bold),
                    Brushes.Black,
                    x, y
                );

                // Élève
                e.Graphics.DrawString(
                    $" {lecon.IdeleveNavigation?.Prenomeleve} {lecon.IdeleveNavigation?.Nomeleve}",
                    new Font("Segoe UI", 8),
                    Brushes.Black,
                    x, y + 24
                );

                // Moniteur
                e.Graphics.DrawString(
                    $" {lecon.IdmoniteurNavigation?.Prenommoniteur} {lecon.IdmoniteurNavigation?.Nommoniteur}",
                    new Font("Segoe UI", 8),
                    Brushes.Black,
                    x, y + 42
                );

                // Véhicule
                e.Graphics.DrawString(
                    $" {lecon.IdvehiculeNavigation?.Immatriculation}",
                    new Font("Segoe UI", 8),
                    Brushes.Black,
                    x, y + 60
                );

                // Lieu (si défini)
                if (!string.IsNullOrEmpty(lecon.Lieurdv))
                {
                    string lieuAffiche = lecon.Lieurdv.Length > 28
                        ? lecon.Lieurdv.Substring(0, 25) + "..."
                        : lecon.Lieurdv;
                    e.Graphics.DrawString(
                        $" {lieuAffiche}",
                        new Font("Segoe UI", 8),
                        Brushes.Black,
                        x, y + 75
                    );
                }
            }

            e.DrawFocusRectangle();
        }

        private void AfficherStatistiques()
        {
            int nbTotal = leconsFiltrees.Count;
            int nbPassees = leconsFiltrees.Count(l => l.Heuredebut < DateTime.Now);
            int nbFutures = leconsFiltrees.Count(l => l.Heuredebut >= DateTime.Now);

            lblStats.Text = $"📊 Total : {nbTotal} leçons  |  " +
                           $"✅ Passées : {nbPassees}  |  " +
                           $"📅 À venir : {nbFutures}";
        }
        private void BtnAnnulerLecon_Click(object sender, EventArgs e)
        {
            if (lbLeconsDuJour.SelectedItem == null || !(lbLeconsDuJour.SelectedItem is Conduire))
            {
                MessageBox.Show("Veuillez sélectionner une leçon à annuler.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Conduire leconSelectionnee = lbLeconsDuJour.SelectedItem as Conduire;

            // Message de confirmation détaillé
            string message = $"Êtes-vous sûr de vouloir annuler cette leçon ?\n\n" +
                             $"📅 Date : {leconSelectionnee.Heuredebut:dd/MM/yyyy à HH:mm}\n" +
                             $"👤 Élève : {leconSelectionnee.IdeleveNavigation?.Prenomeleve} {leconSelectionnee.IdeleveNavigation?.Nomeleve}\n" +
                             $"👨‍🏫 Moniteur : {leconSelectionnee.IdmoniteurNavigation?.Prenommoniteur} {leconSelectionnee.IdmoniteurNavigation?.Nommoniteur}\n" +
                             $"🚗 Véhicule : {leconSelectionnee.IdvehiculeNavigation?.Immatriculation}\n\n" +
                             $"⚠️ Cette action est irréversible !";

            DialogResult confirmation = MessageBox.Show(message,
                "Confirmation d'annulation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmation == DialogResult.Yes)
            {
                if (Modele.ModeleConduire.SupprimerLecon(leconSelectionnee))
                {
                    MessageBox.Show("La leçon a été annulée avec succès.",
                        "Annulation réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Recharger les données
                    ChargerDonnees();

                    // Rafraîchir l'affichage du jour sélectionné
                    AfficherLeconsDuJour(calendar.SelectionStart);
                }
            }
        }

        private void BtnModifierLecon_Click(object sender, EventArgs e)
        {
            if (lbLeconsDuJour.SelectedItem == null || !(lbLeconsDuJour.SelectedItem is Conduire))
            {
                MessageBox.Show("Veuillez sélectionner une leçon à modifier.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Conduire leconSelectionnee = lbLeconsDuJour.SelectedItem as Conduire;

            // Créer un formulaire de dialogue pour la modification
            Form formModif = new Form
            {
                Text = "Modifier le créneau de la leçon",
                Size = new Size(400, 250),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(43, 43, 45)
            };

            Label lblInfo = new Label
            {
                Text = $"Élève : {leconSelectionnee.IdeleveNavigation?.Prenomeleve} {leconSelectionnee.IdeleveNavigation?.Nomeleve}\n" +
                       $"Créneau actuel : {leconSelectionnee.Heuredebut:dd/MM/yyyy à HH:mm}",
                Location = new Point(20, 20),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9)
            };
            formModif.Controls.Add(lblInfo);

            Label lblDate = new Label
            {
                Text = "Nouvelle date :",
                Location = new Point(20, 80),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            formModif.Controls.Add(lblDate);

            DateTimePicker dtpDate = new DateTimePicker
            {
                Location = new Point(20, 105),
                Width = 150,
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                Value = leconSelectionnee.Heuredebut.Date
            };
            formModif.Controls.Add(dtpDate);

            Label lblHeure = new Label
            {
                Text = "Nouvelle heure :",
                Location = new Point(200, 80),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            formModif.Controls.Add(lblHeure);

            NumericUpDown nudHeure = new NumericUpDown
            {
                Location = new Point(200, 105),
                Width = 50,
                Minimum = 8,
                Maximum = 18,
                Value = leconSelectionnee.Heuredebut.Hour
            };
            formModif.Controls.Add(nudHeure);

            Label lblSep = new Label
            {
                Text = "h",
                Location = new Point(255, 108),
                AutoSize = true,
                ForeColor = Color.White
            };
            formModif.Controls.Add(lblSep);

            NumericUpDown nudMinutes = new NumericUpDown
            {
                Location = new Point(275, 105),
                Width = 50,
                Minimum = 0,
                Maximum = 55,
                Increment = 5,
                Value = leconSelectionnee.Heuredebut.Minute
            };
            formModif.Controls.Add(nudMinutes);

            Button btnValider = new Button
            {
                Text = "✅ Modifier",
                Location = new Point(80, 160),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnValider.FlatAppearance.BorderSize = 0;
            btnValider.Click += (s, ev) =>
            {
                DateTime nouvelleDate = dtpDate.Value.Date
                    .AddHours((double)nudHeure.Value)
                    .AddMinutes((double)nudMinutes.Value);

                // Vérifier que la nouvelle date est dans le futur
                if (nouvelleDate < DateTime.Now)
                {
                    MessageBox.Show("La nouvelle date doit être dans le futur.",
                        "Date invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Vérifier les heures de travail
                if (nouvelleDate.Hour < 8 || nouvelleDate.Hour >= 19)
                {
                    MessageBox.Show("Les leçons sont planifiées entre 8h et 19h.",
                        "Horaire invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (Modele.ModeleConduire.ModifierCreneauLecon(leconSelectionnee, nouvelleDate))
                {
                    MessageBox.Show("Le créneau de la leçon a été modifié avec succès !",
                        "Modification réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    formModif.DialogResult = DialogResult.OK;
                    formModif.Close();

                    // Recharger les données
                    ChargerDonnees();
                    AfficherLeconsDuJour(calendar.SelectionStart);
                }
            };
            formModif.Controls.Add(btnValider);

            Button btnAnnuler = new Button
            {
                Text = "❌ Annuler",
                Location = new Point(200, 160),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(214, 40, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            btnAnnuler.FlatAppearance.BorderSize = 0;
            btnAnnuler.Click += (s, ev) => formModif.Close();
            formModif.Controls.Add(btnAnnuler);

            formModif.ShowDialog();
        }
    }
}
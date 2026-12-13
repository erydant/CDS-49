using AP3_AppliC.Entities;
using AP3_AppliC.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AP3_AppliC
{

    public enum EtatGestionQuestion
    {
        Read,
        Create,
        Update
    }

    public partial class FormQuestion : Form
    {
        private EtatGestionQuestion etat;
        private string photoUrl;
        private int? questionSelectionneeId = null;

        public FormQuestion(EtatGestionQuestion etat)
        {
            InitializeComponent();
            this.etat = etat;
        }

        private void FormQuestion_Load(object sender, EventArgs e)
        {
            ChargerThemes();
            ChargerQuestions();

            // Connecter les événements
            btnAction.Click += BtnAction_Click;
            btnFermer.Click += BtnFermer_Click;
            cbListeQuestion.SelectedIndexChanged += CbListeQuestion_SelectedIndexChanged;
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;

            // tbPhotoUrl est toujours en lecture seule (l'URL est générée automatiquement)
            tbPhotoUrl.ReadOnly = true;

            // Configuration selon l'état
            if (etat == EtatGestionQuestion.Read)
            {
                label1.Text = "Gestion des Questions : Liste en consultation";
                cbListeQuestion.Visible = true;
                gbInfos.Visible = false;
                groupBox1.Visible = false;
                btnAction.Visible = true;
                btnAction.Text = "SUPPRIMER";
            }

            if (etat == EtatGestionQuestion.Create)
            {
                label1.Text = "Gestion des Questions : Ajout";
                cbListeQuestion.Visible = false;
                gbInfos.Visible = true;
                groupBox1.Visible = true;
                btnAction.Visible = true;
                btnAction.Text = "AJOUTER";
                ViderChamps();
            }

            if (etat == EtatGestionQuestion.Update)
            {
                label1.Text = "Gestion des Questions : Modification";
                cbListeQuestion.Visible = true;
                gbInfos.Visible = true;
                groupBox1.Visible = true;
                btnAction.Visible = true;
                btnAction.Text = "MODIFIER";
            }
        }

        private void ChargerThemes()
        {
            var themes = Modele.ModeleQuestion.ListeThemes();

            comboBox1.DataSource = themes;
            comboBox1.DisplayMember = "Libelletheme";
            comboBox1.ValueMember = "Idtheme";
        }

        private void ChargerQuestions()
        {
            var questions = Modele.ModeleQuestion.ListeQuestions();

            // Créer une liste avec un élément par défaut en première position
            var listeAvecDefault = new List<dynamic>
            {
                new { Idquestion = 0, Libellequestion = "Liste des questions" }
            };

            // Ajouter toutes les questions
            listeAvecDefault.AddRange(questions.Select(q => new { q.Idquestion, q.Libellequestion }));

            cbListeQuestion.DataSource = listeAvecDefault;
            cbListeQuestion.DisplayMember = "Libellequestion";
            cbListeQuestion.ValueMember = "Idquestion";

            // Sélectionner par défaut la première ligne
            cbListeQuestion.SelectedIndex = 0;
        }

        private void CbListeQuestion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbListeQuestion.SelectedValue == null)
                return;

            int idQuestion = Convert.ToInt32(cbListeQuestion.SelectedValue);

            // Si c'est l'option par défaut (id = 0), ne rien charger
            if (idQuestion == 0)
            {
                questionSelectionneeId = null;
                // Masquer les groupbox en mode Read
                if (etat == EtatGestionQuestion.Read)
                {
                    gbInfos.Visible = false;
                    groupBox1.Visible = false;
                }
                return;
            }

            questionSelectionneeId = idQuestion;

            // En mode Read ou Update, charger la question sélectionnée
            if (etat == EtatGestionQuestion.Read)
            {
                ChargerQuestion(idQuestion);
                // Afficher les groupbox pour consultation
                gbInfos.Visible = true;
                groupBox1.Visible = true;

                // Désactiver tous les contrôles en mode lecture seule
                DesactiverControles();
            }
            else if (etat == EtatGestionQuestion.Update)
            {
                ChargerQuestion(idQuestion);
            }
        }

        private void DesactiverControles()
        {
            // Désactiver les champs de la question
            tbNom.ReadOnly = true;
            comboBox1.Enabled = false;

            // Désactiver les champs des réponses
            textBox4.ReadOnly = true;
            textBox3.ReadOnly = true;
            textBox2.ReadOnly = true;

            // Désactiver les checkboxes
            chbR1.Enabled = false;
            chbR2.Enabled = false;
            chbR3.Enabled = false;
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // En mode création, charger automatiquement l'image du thème
            if (etat == EtatGestionQuestion.Create)
            {
                ChargerImageTheme();
            }
        }

        private void ChargerImageTheme()
        {
            if (comboBox1.SelectedValue != null)
            {
                int themeId = Convert.ToInt32(comboBox1.SelectedValue);
                var theme = Modele.ModeleQuestion.ListeThemes()
                    .FirstOrDefault(t => t.Idtheme == themeId);

                if (theme != null && !string.IsNullOrEmpty(theme.Imagetheme))
                {
                    tbPhotoUrl.Text = theme.Imagetheme;

                    // Charger l'image dans le PictureBox
                    try
                    {
                        pbPhotoProfil.Load(theme.Imagetheme);
                        pbPhotoProfil.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    catch
                    {
                        // En cas d'erreur de chargement, ignorer silencieusement
                    }
                }
            }
        }

        private void ChargerQuestion(int idQuestion)
        {
            var question = Modele.ModeleQuestion.RecupererQuestion(idQuestion);

            if (question == null)
                return;

            // Charger les informations de la question
            tbNom.Text = question.Libellequestion;
            comboBox1.SelectedValue = question.ThemeId;

            // ✅ Utiliser l'image du thème par défaut (toutes les questions utilisent l'image de leur thème)
            string imageUrl = question.Theme?.Imagetheme ?? "";

            tbPhotoUrl.Text = imageUrl;

            // Charger l'image dans le PictureBox
            if (!string.IsNullOrEmpty(imageUrl))
            {
                try
                {
                    pbPhotoProfil.Load(imageUrl);
                    pbPhotoProfil.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch
                {
                    // En cas d'erreur de chargement, ignorer silencieusement
                }
            }

            // Charger les réponses (jusqu'à 3 réponses)
            var reponses = question.Reponses.OrderBy(r => r.Numreponse).ToList();

            // Réponse 1
            if (reponses.Count > 0)
            {
                textBox4.Text = reponses[0].Libellereponse;
                chbR1.Checked = reponses[0].Valide ?? false;
            }
            else
            {
                textBox4.Text = "";
                chbR1.Checked = false;
            }

            // Réponse 2
            if (reponses.Count > 1)
            {
                textBox3.Text = reponses[1].Libellereponse;
                chbR2.Checked = reponses[1].Valide ?? false;
            }
            else
            {
                textBox3.Text = "";
                chbR2.Checked = false;
            }

            // Réponse 3
            if (reponses.Count > 2)
            {
                textBox2.Text = reponses[2].Libellereponse;
                chbR3.Checked = reponses[2].Valide ?? false;
            }
            else
            {
                textBox2.Text = "";
                chbR3.Checked = false;
            }
        }

        private void ViderChamps()
        {
            tbNom.Text = "";
            tbPhotoUrl.Text = "";
            comboBox1.SelectedIndex = -1;

            textBox4.Text = "";
            textBox3.Text = "";
            textBox2.Text = "";

            chbR1.Checked = false;
            chbR2.Checked = false;
            chbR3.Checked = false;
        }

        

        private async void BtnChoisirPhoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Fichiers Image|*.jpg;*.jpeg;*.png;*.bmp;*.webp";
            openFileDialog.Title = "Sélectionner une photo de profil";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string localFilePath = openFileDialog.FileName;

                try
                {
                    // Vérifier la taille du fichier (max 5 Mo)
                    FileInfo fileInfo = new FileInfo(localFilePath);
                    if (fileInfo.Length > 5 * 1024 * 1024)
                    {
                        MessageBox.Show("L'image ne doit pas dépasser 5 Mo.",
                                      "Erreur",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Warning);
                        return;
                    }

                    // Libérer l'image précédente
                    if (pbPhotoProfil.Image != null)
                    {
                        pbPhotoProfil.Image.Dispose();
                        pbPhotoProfil.Image = null;
                    }

                    // Charger l'image localement pour l'aperçu
                    using (var fileStream = new FileStream(localFilePath, FileMode.Open, FileAccess.Read))
                    {
                        pbPhotoProfil.Image = Image.FromStream(fileStream);
                        pbPhotoProfil.SizeMode = PictureBoxSizeMode.Zoom;
                    }

                    
                }
                catch (OutOfMemoryException)
                {
                    MessageBox.Show("L'image est trop volumineuse ou corrompue. Veuillez choisir une autre image.",
                                  "Erreur",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                    pbPhotoProfil.Image = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors du chargement de la photo : {ex.Message}",
                                  "Erreur",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                    pbPhotoProfil.Image = null;
                }
            }
        }

        private void BtnAction_Click(object sender, EventArgs e)
        {
            if (etat == EtatGestionQuestion.Read)
            {
                // Mode suppression
                BtnSupprimer_Click(sender, e);
            }
            else if (etat == EtatGestionQuestion.Create)
            {
                // Mode ajout
                AjouterQuestion();
            }
            else if (etat == EtatGestionQuestion.Update)
            {
                // Mode modification
                ModifierQuestion();
            }
        }

        private void AjouterQuestion()
        {
            // Validation
            if (string.IsNullOrWhiteSpace(tbNom.Text))
            {
                MessageBox.Show("Veuillez saisir le libellé de la question.",
                    "Champ requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un thème.",
                    "Champ requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Collecter les réponses
            var reponses = new List<(string libelle, bool estValide)>();

            if (!string.IsNullOrWhiteSpace(textBox4.Text))
                reponses.Add((textBox4.Text, chbR1.Checked));

            if (!string.IsNullOrWhiteSpace(textBox3.Text))
                reponses.Add((textBox3.Text, chbR2.Checked));

            if (!string.IsNullOrWhiteSpace(textBox2.Text))
                reponses.Add((textBox2.Text, chbR3.Checked));

            if (reponses.Count < 2)
            {
                MessageBox.Show("Veuillez saisir au moins 2 réponses.",
                    "Réponses requises", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!reponses.Any(r => r.estValide))
            {
                MessageBox.Show("Au moins une réponse doit être marquée comme valide (cochez une case).",
                    "Réponse valide requise", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool succes = Modele.ModeleQuestion.AjouterQuestion(
                tbNom.Text,
                Convert.ToInt32(comboBox1.SelectedValue),
                tbPhotoUrl.Text,
                reponses
            );

            if (succes)
            {
                ViderChamps();
            }
        }

        private void ModifierQuestion()
        {
            if (!questionSelectionneeId.HasValue)
            {
                MessageBox.Show("Veuillez sélectionner une question à modifier.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validation
            if (string.IsNullOrWhiteSpace(tbNom.Text))
            {
                MessageBox.Show("Veuillez saisir le libellé de la question.",
                    "Champ requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un thème.",
                    "Champ requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Collecter les réponses
            var reponses = new List<(string libelle, bool estValide)>();

            if (!string.IsNullOrWhiteSpace(textBox4.Text))
                reponses.Add((textBox4.Text, chbR1.Checked));

            if (!string.IsNullOrWhiteSpace(textBox3.Text))
                reponses.Add((textBox3.Text, chbR2.Checked));

            if (!string.IsNullOrWhiteSpace(textBox2.Text))
                reponses.Add((textBox2.Text, chbR3.Checked));

            if (reponses.Count < 2)
            {
                MessageBox.Show("Veuillez saisir au moins 2 réponses.",
                    "Réponses requises", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!reponses.Any(r => r.estValide))
            {
                MessageBox.Show("Au moins une réponse doit être marquée comme valide (cochez une case).",
                    "Réponse valide requise", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool succes = Modele.ModeleQuestion.ModifierQuestion(
                questionSelectionneeId.Value,
                tbNom.Text,
                Convert.ToInt32(comboBox1.SelectedValue),
                tbPhotoUrl.Text,
                reponses
            );

            if (succes)
            {
                ChargerQuestions();
            }
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            if (!questionSelectionneeId.HasValue)
            {
                MessageBox.Show("Veuillez sélectionner une question existante à supprimer.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Modele.ModeleQuestion.SupprimerQuestion(questionSelectionneeId.Value))
            {
                ChargerQuestions();
                ViderChamps();
                gbInfos.Visible = false;
                groupBox1.Visible = false;
                questionSelectionneeId = null;
            }
        }

        private void BtnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using AP3_AppliC.Entities;
using AP3_AppliC.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AP3_AppliC
{
    public enum EtatGestionTheme
    {
        Read,
        Create,
        Update
    }

    public partial class FormGestionThemes : Form
    {
        private EtatGestionTheme etat;
        private string photoUrl;
        private int? themeSelectionneId = null;

        public FormGestionThemes(EtatGestionTheme etat)
        {
            InitializeComponent();
            this.etat = etat;
        }

        private void FormGestionThemes_Load(object sender, EventArgs e)
        {
            ChargerThemes();

            // Connecter les événements
            btnAction.Click += BtnAction_Click;
            btnFermer.Click += BtnFermer_Click;
            cbListeThemes.SelectedIndexChanged += CbListeThemes_SelectedIndexChanged;

            // tbImageUrl est toujours en lecture seule
            tbImageUrl.ReadOnly = true;

            // Configuration selon l'état
            if (etat == EtatGestionTheme.Read)
            {
                label1.Text = "Gestion des Thèmes : Liste en consultation";
                cbListeThemes.Visible = true;
                gbInfos.Visible = false;
                btnAction.Visible = true;
                btnAction.Text = "SUPPRIMER";
            }

            if (etat == EtatGestionTheme.Create)
            {
                label1.Text = "Gestion des Thèmes : Ajout";
                cbListeThemes.Visible = false;
                gbInfos.Visible = true;
                btnAction.Visible = true;
                btnAction.Text = "AJOUTER";
                ViderChamps();
            }

            if (etat == EtatGestionTheme.Update)
            {
                label1.Text = "Gestion des Thèmes : Modification";
                cbListeThemes.Visible = true;
                gbInfos.Visible = true;
                btnAction.Visible = true;
                btnAction.Text = "MODIFIER";
            }
        }

        private void ChargerThemes()
        {
            var themes = Modele.ModeleTheme.ListeThemes();

            // Créer une liste avec un élément par défaut en première position
            var listeAvecDefault = new List<dynamic>
            {
                new { Idtheme = -1, Libelletheme = "Liste des thèmes" }
            };

            // Ajouter tous les thèmes
            listeAvecDefault.AddRange(themes.Select(t => new { t.Idtheme, t.Libelletheme }));

            cbListeThemes.DataSource = listeAvecDefault;
            cbListeThemes.DisplayMember = "Libelletheme";
            cbListeThemes.ValueMember = "Idtheme";

            // Sélectionner par défaut la première ligne
            cbListeThemes.SelectedIndex = 0;
        }

        private void CbListeThemes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbListeThemes.SelectedValue == null)
                return;

            int idTheme = Convert.ToInt32(cbListeThemes.SelectedValue);

            // Si c'est l'option par défaut (id = -1), ne rien charger
            if (idTheme == -1)
            {
                themeSelectionneId = null;
                // Masquer les groupbox en mode Read
                if (etat == EtatGestionTheme.Read)
                {
                    gbInfos.Visible = false;
                    pbImage.Visible = false;
                    lblNbQuestions.Visible = false;
                }
                return;
            }

            themeSelectionneId = idTheme;

            // En mode Read ou Update, charger le thème sélectionné
            if (etat == EtatGestionTheme.Read)
            {
                ChargerTheme(idTheme);
                // Afficher les groupbox pour consultation
                gbInfos.Visible = true;
                pbImage.Visible = true;
                lblNbQuestions.Visible = true;

                // Désactiver tous les contrôles en mode lecture seule
                DesactiverControles();
            }
            else if (etat == EtatGestionTheme.Update)
            {
                ChargerTheme(idTheme);
            }
        }

        private void DesactiverControles()
        {
            // Désactiver les champs du thème
            tbLibelle.ReadOnly = true;
            btnChoisirPhoto.Enabled = false;
        }

        private void ChargerTheme(int idTheme)
        {
            var theme = Modele.ModeleTheme.RecupererTheme(idTheme);

            if (theme == null)
                return;

            // Charger les informations du thème
            tbLibelle.Text = theme.Libelletheme;
            tbImageUrl.Text = theme.Imagetheme ?? "";

            // Afficher le nombre de questions associées
            lblNbQuestions.Text = $"Nombre de questions associées : {theme.Questions.Count}";

            // Charger l'image dans le PictureBox
            if (!string.IsNullOrEmpty(theme.Imagetheme))
            {
                try
                {
                    pbImage.Load(theme.Imagetheme);
                    pbImage.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch
                {
                    pbImage.Image = null;
                }
            }
            else
            {
                pbImage.Image = null;
            }
        }

        private void ViderChamps()
        {
            tbLibelle.Text = "";
            tbImageUrl.Text = "";
            lblNbQuestions.Text = "";
            pbImage.Image = null;
            themeSelectionneId = null;
        }

        private void BtnAction_Click(object sender, EventArgs e)
        {
            if (etat == EtatGestionTheme.Read)
            {
                // Mode suppression
                SupprimerTheme();
            }
            else if (etat == EtatGestionTheme.Create)
            {
                // Mode ajout
                AjouterTheme();
            }
            else if (etat == EtatGestionTheme.Update)
            {
                // Mode modification
                ModifierTheme();
            }
        }

        private void AjouterTheme()
        {
            // Validation
            if (string.IsNullOrWhiteSpace(tbLibelle.Text))
            {
                MessageBox.Show("Veuillez saisir le libellé du thème.",
                    "Champ requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool succes = Modele.ModeleTheme.AjouterTheme(
                tbLibelle.Text,
                tbImageUrl.Text
            );

            if (succes)
            {
                ViderChamps();
            }
        }

        private void ModifierTheme()
        {
            if (!themeSelectionneId.HasValue)
            {
                MessageBox.Show("Veuillez sélectionner un thème à modifier.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validation
            if (string.IsNullOrWhiteSpace(tbLibelle.Text))
            {
                MessageBox.Show("Veuillez saisir le libellé du thème.",
                    "Champ requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool succes = Modele.ModeleTheme.ModifierTheme(
                themeSelectionneId.Value,
                tbLibelle.Text,
                tbImageUrl.Text
            );

            if (succes)
            {
                ChargerThemes();
            }
        }

        private void SupprimerTheme()
        {
            if (!themeSelectionneId.HasValue)
            {
                MessageBox.Show("Veuillez sélectionner un thème à supprimer.",
                    "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Modele.ModeleTheme.SupprimerTheme(themeSelectionneId.Value))
            {
                ChargerThemes();
                ViderChamps();
                gbInfos.Visible = false;
                pbImage.Visible = false;
                lblNbQuestions.Visible = false;
                themeSelectionneId = null;
            }
        }

        private void BtnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnChoisirPhoto_Click(object sender, EventArgs e)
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
                    if (pbImage.Image != null)
                    {
                        pbImage.Image.Dispose();
                        pbImage.Image = null;
                    }

                    // Charger l'image localement pour l'aperçu
                    using (var fileStream = new FileStream(localFilePath, FileMode.Open, FileAccess.Read))
                    {
                        pbImage.Image = Image.FromStream(fileStream);
                        pbImage.SizeMode = PictureBoxSizeMode.Zoom;
                    }

                    // ✅ Upload vers ImgBB au lieu d'Azure
                    await UploadPhotoToImgBB(localFilePath);

                    MessageBox.Show("Photo chargée et téléversée avec succès !",
                                  "Succès",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                }
                catch (OutOfMemoryException)
                {
                    MessageBox.Show("L'image est trop volumineuse ou corrompue. Veuillez choisir une autre image.",
                                  "Erreur",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                    pbImage.Image = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors du chargement de la photo : {ex.Message}",
                                  "Erreur",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                    pbImage.Image = null;
                }
            }

        }
        private async Task UploadPhotoToImgBB(string localFilePath)
        {
            try
            {
                // Afficher un message de chargement
                btnChoisirPhoto.Enabled = false;
                btnChoisirPhoto.Text = "⏳ Upload...";
                Application.DoEvents();

                // Upload vers ImgBB
                photoUrl = await ImgBBService.UploadImageMoniteur(localFilePath);
                tbImageUrl.Text = photoUrl;

                // Réactiver le bouton
                btnChoisirPhoto.Enabled = true;
                btnChoisirPhoto.Text = "choisir une photo";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du téléchargement de la photo : {ex.Message}",
                              "Erreur",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                btnChoisirPhoto.Enabled = true;
                btnChoisirPhoto.Text = "choisir une photo";
            }
        }
    }
}

using AP3_AppliC.Entities;
using AP3_AppliC.Services;
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AP3_AppliC
{
    public enum EtatGestionMoniteur
    {
        Read,
        Create,
        Update
    }

    public partial class FormMoniteurs : Form
    {
        private EtatGestionMoniteur etat;
        private string photoUrl;
        private bool isLoading = false;

        public FormMoniteurs(EtatGestionMoniteur etat)
        {
            InitializeComponent();
            this.etat = etat;
        }

        // ✅ Méthode pour charger une photo depuis une URL (compatible ImgBB)
        private async Task ChargerPhotoDepuisUrl(string url)
        {
            try
            {
                if (string.IsNullOrEmpty(url))
                {
                    pbPhotoProfil.Image = null;
                    pbPhotoProfil.Visible = false;
                    return;
                }

                if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                {
                    pbPhotoProfil.Image = null;
                    pbPhotoProfil.Visible = false;
                    return;
                }

                using (WebClient webClient = new WebClient())
                {
                    byte[] imageBytes = await webClient.DownloadDataTaskAsync(url);
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        pbPhotoProfil.Image = Image.FromStream(ms);
                        pbPhotoProfil.Visible = true;
                        pbPhotoProfil.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement de la photo : {ex.Message}");
                pbPhotoProfil.Image = null;
                pbPhotoProfil.Visible = false;
            }
        }

        // ✅ NOUVELLE MÉTHODE : Upload vers ImgBB au lieu d'Azure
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
                tbPhotoUrl.Text = photoUrl;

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

        public void RemplirListeMoniteurs()
        {
            isLoading = true;

            var moniteurs = Modele.ModeleMoniteur.listeMoniteurs()
                .Select(x => new { x.Idmoniteur, nomComplet = x.Nommoniteur + " " + x.Prenommoniteur })
                .OrderBy(x => x.nomComplet)
                .ToList();

            // Créer une liste avec un élément par défaut en première position
            var listeAvecDefault = new List<dynamic>
            {
                new { Idmoniteur = -1, nomComplet = "Liste des moniteurs" }
            };

            // Ajouter tous les moniteurs
            listeAvecDefault.AddRange(moniteurs);

            cbListeMoniteurs.ValueMember = "Idmoniteur";
            cbListeMoniteurs.DisplayMember = "nomComplet";
            cbListeMoniteurs.DataSource = listeAvecDefault;
            cbListeMoniteurs.SelectedIndex = 0;

            isLoading = false;
        }

        private void FormMoniteurs_Load(object sender, EventArgs e)
        {
            if (etat == EtatGestionMoniteur.Read)
            {
                label1.Text = "Gestion des Moniteurs : Liste en consultation";
                RemplirListeMoniteurs();
                cbListeMoniteurs.Visible = true;
                gbInfos.Visible = false;
                btnAction.Visible = false;
                pbPhotoProfil.Visible = false;

                tbNom.Visible = false;
                tbPrenom.Visible = false;
                tbEmail.Visible = false;
                tbPhotoUrl.Visible = false;
                btnChoisirPhoto.Visible = false;
            }
            if (etat == EtatGestionMoniteur.Create)
            {
                label1.Text = "Gestion des Moniteurs : Ajout";
                btnAction.Text = "AJOUTER";
                tbNom.Clear();
                tbPrenom.Clear();
                tbEmail.Clear();
                tbPhotoUrl.Clear();
                pbPhotoProfil.Image = null;
                gbInfos.Visible = true;
                cbListeMoniteurs.Visible = false;
                btnAction.Visible = true;
                pbPhotoProfil.Visible = true;
            }
            if (etat == EtatGestionMoniteur.Update)
            {
                label1.Text = "Gestion des Moniteurs : Modification";
                btnAction.Text = "MODIFIER";
                gbInfos.Visible = false;
                cbListeMoniteurs.Visible = true;
                btnAction.Visible = false;
                pbPhotoProfil.Visible = true;
                pbPhotoProfil.Image = null;
                RemplirListeMoniteurs();
            }
        }

        private async void bsMoniteurs_CurrentChanged(object sender, EventArgs e)
        {
            if (isLoading) return;

            if (cbListeMoniteurs.SelectedIndex != -1 && cbListeMoniteurs.SelectedValue != null)
            {
                try
                {
                    int idmoniteur = Convert.ToInt32(cbListeMoniteurs.SelectedValue);

                    // Si c'est l'option par défaut (id = -1), masquer les infos
                    if (idmoniteur == -1)
                    {
                        gbInfos.Visible = false;
                        btnAction.Visible = false;
                        pbPhotoProfil.Image = null;
                        if (etat == EtatGestionMoniteur.Read)
                        {
                            pbPhotoProfil.Visible = false;
                        }
                        return;
                    }

                    Moniteur M = Modele.ModeleMoniteur.RecupererMoniteur(idmoniteur);

                    tbNom.Text = M.Nommoniteur;
                    tbPrenom.Text = M.Prenommoniteur;
                    tbEmail.Text = M.Emailmoniteur;
                    tbPhotoUrl.Text = M.PhotoProfilUrl;

                    await ChargerPhotoDepuisUrl(M.PhotoProfilUrl);

                    if (etat == EtatGestionMoniteur.Read)
                    {
                        pbPhotoProfil.Visible = true;
                        gbInfos.Visible = true;
                        tbNom.ReadOnly = true;
                        tbPrenom.ReadOnly = true;
                        tbEmail.ReadOnly = true;
                        tbNom.Visible = true;
                        tbPrenom.Visible = true;
                        tbEmail.Visible = true;
                        btnChoisirPhoto.Visible = false;
                    }
                    else if (etat == EtatGestionMoniteur.Update)
                    {
                        gbInfos.Visible = true;
                        btnAction.Visible = true;
                        btnChoisirPhoto.Visible = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur : {ex.Message}");
                }
            }
            else
            {
                gbInfos.Visible = false;
                btnAction.Visible = false;
                pbPhotoProfil.Image = null;
                if (etat == EtatGestionMoniteur.Read)
                {
                    pbPhotoProfil.Visible = false;
                }
                tbNom.Clear();
                tbPrenom.Clear();
                tbEmail.Clear();
                tbPhotoUrl.Clear();
            }
        }

        private void cbListeMoniteurs_SelectedIndexChanged(object sender, EventArgs e)
        {
            bsMoniteurs_CurrentChanged(sender, e);
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            if (tbNom.Text != "" && tbPrenom.Text != "" && tbEmail.Text != "")
            {
                if (!Controleur.ValidMail(tbEmail.Text))
                {
                    MessageBox.Show("Erreur dans le format de l'adresse mail", "ERREUR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    if (etat == EtatGestionMoniteur.Create)
                    {
                        if (Modele.ModeleMoniteur.AjoutMoniteur(tbNom.Text, tbPrenom.Text, tbEmail.Text, tbPhotoUrl.Text))
                        {
                            MessageBox.Show("Moniteur ajouté, un email lui a été envoyé pour valider son inscription.");
                            Controleur.CreationEmail(tbEmail.Text, tbNom.Text, tbPrenom.Text);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Erreur dans l'ajout d'un moniteur", "ERREUR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    if (etat == EtatGestionMoniteur.Update)
                    {
                        int idmoniteur = Convert.ToInt32(cbListeMoniteurs.SelectedValue);

                        if (Modele.ModeleMoniteur.ModificationMoniteur(idmoniteur, tbNom.Text, tbPrenom.Text, tbEmail.Text, tbPhotoUrl.Text))
                        {
                            MessageBox.Show("Moniteur modifié");
                            gbInfos.Visible = false;
                            btnAction.Visible = false;

                            isLoading = true;
                            cbListeMoniteurs.SelectedIndex = -1;
                            isLoading = false;

                            pbPhotoProfil.Image = null;
                        }
                        else
                        {
                            MessageBox.Show("Erreur dans la mise à jour d'un moniteur", "ERREUR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Enregistrement impossible : Il faut saisir tous les champs", "ERREUR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ MÉTHODE MODIFIÉE : Upload vers ImgBB
        private async void btnChoisirPhoto_Click_1(object sender, EventArgs e)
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
    }
}
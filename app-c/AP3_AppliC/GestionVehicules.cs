using AP3_AppliC.Entities;
using AP3_AppliC.Services;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AP3_AppliC
{
    public enum EtatGestionVehicule
    {
        Read_sup,
        Create,
        Update
    }

    public partial class GestionVehicules : Form
    {
        private EtatGestionVehicule etat;
        private string photoUrl;
        private BindingSource bsVehiculeArchive = new BindingSource();

        public GestionVehicules()
        {
            InitializeComponent();
        }

        public GestionVehicules(EtatGestionVehicule etat)
        {
            InitializeComponent();

            if (pbPhotoVehicule.Image != null)
            {
                pbPhotoVehicule.Image.Dispose();
                pbPhotoVehicule.Image = null;
            }
            pbPhotoVehicule.Visible = false;
            pbPhotoVehicule.SizeMode = PictureBoxSizeMode.Zoom;

            this.etat = etat;
            cbManuel.Items.AddRange(new object[] { "True", "False" });
        }

        // ✅ Méthode pour charger une photo depuis une URL (compatible ImgBB)
        private async Task ChargerPhotoDepuisUrl(string url)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(url) ||
                    !Uri.IsWellFormedUriString(url, UriKind.Absolute))
                {
                    pbPhotoVehicule.Image?.Dispose();
                    pbPhotoVehicule.Image = null;
                    pbPhotoVehicule.Visible = false;
                    return;
                }

                using (WebClient webClient = new WebClient())
                {
                    webClient.Headers.Add("User-Agent", "Mozilla/5.0");
                    byte[] imageBytes = await webClient.DownloadDataTaskAsync(url);

                    if (imageBytes == null || imageBytes.Length == 0)
                    {
                        pbPhotoVehicule.Image?.Dispose();
                        pbPhotoVehicule.Image = null;
                        pbPhotoVehicule.Visible = false;
                        return;
                    }

                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        pbPhotoVehicule.Image?.Dispose();
                        pbPhotoVehicule.Image = Image.FromStream(ms);
                        pbPhotoVehicule.Visible = true;
                        pbPhotoVehicule.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }
            catch (ArgumentException)
            {
                // Image invalide
                pbPhotoVehicule.Image?.Dispose();
                pbPhotoVehicule.Image = null;
                pbPhotoVehicule.Visible = false;
            }
            catch (WebException)
            {
                // Image introuvable
                pbPhotoVehicule.Image?.Dispose();
                pbPhotoVehicule.Image = null;
                pbPhotoVehicule.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement de la photo : {ex.Message}");
                pbPhotoVehicule.Image?.Dispose();
                pbPhotoVehicule.Image = null;
                pbPhotoVehicule.Visible = false;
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
                photoUrl = await ImgBBService.UploadImageVehicule(localFilePath);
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

        public void RemplirListeVehicule()
        {
            cbListeVehicules.DataSource = null;

            bsVehicule.DataSource = Modele.ModelVehicule.listeVehicule()
                .Select(x => new { x.Idvehicule, immat = x.Immatriculation + " - " + x.Designation })
                .OrderBy(x => x.immat)
                .ToList();

            cbListeVehicules.DataSource = bsVehicule;
            cbListeVehicules.ValueMember = "Idvehicule";
            cbListeVehicules.DisplayMember = "immat";
            cbListeVehicules.SelectedIndex = -1;
        }

        public void RemplirListeVehiculeArchiver()
        {
            cbVarchiver.DataSource = null;

            bsVehiculeArchive.DataSource = Modele.ModelVehicule.listeVehiculeArchiver()
                .Select(x => new { x.Idvehicule, immat = x.Immatriculation + " - " + x.Designation })
                .OrderBy(x => x.immat)
                .ToList();

            cbVarchiver.DataSource = bsVehiculeArchive;
            cbVarchiver.ValueMember = "Idvehicule";
            cbVarchiver.DisplayMember = "immat";
            cbVarchiver.SelectedIndex = -1;
        }

        private async void AfficherInfosVehicule(int idVehicule, bool isArchived = false)
        {
            // Réinitialiser les champs
            tbNbPassager.Clear();
            tbImmat.Clear();
            tbMarque.Clear();
            tbPhotoUrl.Clear();
            cbManuel.SelectedIndex = -1;

            // Réinitialiser la PictureBox
            pbPhotoVehicule.Image?.Dispose();
            pbPhotoVehicule.Image = null;
            pbPhotoVehicule.Visible = false;

            Vehicule V = Modele.ModelVehicule.RecupererVehicule(idVehicule);
            if (V == null)
            {
                MessageBox.Show("Le véhicule n'a pas été trouvé.");
                return;
            }

            // Mettre à jour les champs
            tbNbPassager.Text = V.Nbpassagers?.ToString() ?? string.Empty;
            tbImmat.Text = V.Immatriculation ?? string.Empty;
            tbMarque.Text = V.Designation ?? string.Empty;
            tbPhotoUrl.Text = V.PhotoUrl ?? string.Empty;

            if (V.Manuel.HasValue)
                cbManuel.SelectedItem = V.Manuel.Value ? "True" : "False";
            else
                cbManuel.SelectedIndex = -1;

            gbInfos.Visible = true;

            // Chargement de la photo
            if (!string.IsNullOrEmpty(V.PhotoUrl))
            {
                await ChargerPhotoDepuisUrl(V.PhotoUrl);
            }
            else
            {
                pbPhotoVehicule.Image?.Dispose();
                pbPhotoVehicule.Image = null;
                pbPhotoVehicule.Visible = false;
            }

            // Gestion lecture seule ou modification
            if (etat == EtatGestionVehicule.Read_sup)
            {
                tbNbPassager.ReadOnly = true;
                tbImmat.ReadOnly = true;
                tbMarque.ReadOnly = true;
                cbManuel.Enabled = false;
                btnChoisirPhoto.Visible = false;
                if (isArchived)
                {
                    btnAction.Text = "DÉSARCHIVER";
                    btnAction.Visible = true;
                }
                else
                {
                    btnAction.Text = "ARCHIVER";
                    btnAction.Visible = true;
                }
            }
            else if (etat == EtatGestionVehicule.Update)
            {
                tbNbPassager.ReadOnly = false;
                tbImmat.ReadOnly = false;
                tbMarque.ReadOnly = false;
                cbManuel.Enabled = true;
                btnChoisirPhoto.Visible = true;
                btnAction.Visible = true;
            }
        }

        private void cbListeVehicules_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbListeVehicules.SelectedIndex != -1)
            {
                cbVarchiver.SelectedIndexChanged -= cbVarchiver_SelectedIndexChanged;
                cbVarchiver.SelectedIndex = -1;
                cbVarchiver.SelectedIndexChanged += cbVarchiver_SelectedIndexChanged;

                dynamic selectedItem = cbListeVehicules.SelectedItem;
                if (selectedItem != null)
                {
                    int idVehicule = ((dynamic)selectedItem).Idvehicule;
                    AfficherInfosVehicule(idVehicule, false);
                }
            }
            else
            {
                gbInfos.Visible = false;
                btnAction.Visible = false;
                pbPhotoVehicule.Image?.Dispose();
                pbPhotoVehicule.Image = null;
                pbPhotoVehicule.Visible = false;
            }
        }

        private void cbVarchiver_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbVarchiver.SelectedIndex != -1)
            {
                cbListeVehicules.SelectedIndexChanged -= cbListeVehicules_SelectedIndexChanged;
                cbListeVehicules.SelectedIndex = -1;
                cbListeVehicules.SelectedIndexChanged += cbListeVehicules_SelectedIndexChanged;

                dynamic selectedItem = cbVarchiver.SelectedItem;
                if (selectedItem != null)
                {
                    int idVehicule = ((dynamic)selectedItem).Idvehicule;
                    AfficherInfosVehicule(idVehicule, true);
                }
            }
            else
            {
                gbInfos.Visible = false;
                btnAction.Visible = false;
                pbPhotoVehicule.Image?.Dispose();
                pbPhotoVehicule.Image = null;
                pbPhotoVehicule.Visible = false;
            }
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            if (tbNbPassager.Text != "" && tbImmat.Text != "" && tbMarque.Text != "" && cbManuel.SelectedIndex != -1)
            {
                int nbPassager = Convert.ToInt32(tbNbPassager.Text);
                bool manuel = cbManuel.SelectedItem.ToString() == "True";

                if (etat == EtatGestionVehicule.Read_sup)
                {
                    if (cbListeVehicules.SelectedIndex != -1)
                    {
                        dynamic selectedItem = cbListeVehicules.SelectedItem;
                        int idVehicule = ((dynamic)selectedItem).Idvehicule;
                        Vehicule V = Modele.ModelVehicule.RecupererVehicule(idVehicule);
                        if (MessageBox.Show($"Êtes-vous sûr de vouloir archiver ce véhicule : {V.Immatriculation}", "Archivage", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            if (Modele.ModelVehicule.ArchiverVehicule(V.Idvehicule))
                            {
                                MessageBox.Show("Véhicule archivé avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                gbInfos.Visible = false;
                                btnAction.Visible = false;
                                RemplirListeVehicule();
                                RemplirListeVehiculeArchiver();
                            }
                        }
                    }
                    else if (cbVarchiver.SelectedIndex != -1)
                    {
                        dynamic selectedItem = cbVarchiver.SelectedItem;
                        int idVehicule = ((dynamic)selectedItem).Idvehicule;
                        Vehicule V = Modele.ModelVehicule.RecupererVehicule(idVehicule);
                        if (MessageBox.Show($"Êtes-vous sûr de vouloir désarchiver ce véhicule : {V.Immatriculation}", "Désarchivage", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            if (Modele.ModelVehicule.DesarchiverVehicule(V.Idvehicule))
                            {
                                MessageBox.Show("Véhicule désarchivé avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                gbInfos.Visible = false;
                                btnAction.Visible = false;
                                RemplirListeVehicule();
                                RemplirListeVehiculeArchiver();
                            }
                        }
                    }
                }
                else if (etat == EtatGestionVehicule.Create)
                {
                    if (Modele.ModelVehicule.AjoutVehicule(nbPassager, tbImmat.Text, tbMarque.Text, manuel, photoUrl))
                    {
                        MessageBox.Show("Véhicule ajouté", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Erreur dans l'ajout d'un véhicule", "ERREUR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (etat == EtatGestionVehicule.Update)
                {
                    if (cbListeVehicules.SelectedIndex != -1)
                    {
                        int idVehicule = ((dynamic)cbListeVehicules.SelectedItem).Idvehicule;
                        if (Modele.ModelVehicule.ModificationVehicule(idVehicule, nbPassager, tbImmat.Text, tbMarque.Text, manuel, photoUrl))
                        {
                            MessageBox.Show("Véhicule modifié", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            gbInfos.Visible = false;
                            btnAction.Visible = false;
                            pbPhotoVehicule.Image?.Dispose();
                            pbPhotoVehicule.Image = null;
                            RemplirListeVehicule();
                        }
                        else
                        {
                            MessageBox.Show("Erreur dans la mise à jour d'un véhicule", "ERREUR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Enregistrement impossible : Il faut saisir tous les champs", "ERREUR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GestionVehicules_Load(object sender, EventArgs e)
        {
            if (pbPhotoVehicule.Image != null)
            {
                pbPhotoVehicule.Image.Dispose();
                pbPhotoVehicule.Image = null;
            }
            pbPhotoVehicule.Visible = false;

            if (etat == EtatGestionVehicule.Read_sup)
            {
                lblVehicule.Text = "Gestion des Véhicules : Liste en consultation et archivage";

                cbListeVehicules.SelectedIndexChanged -= cbListeVehicules_SelectedIndexChanged;
                cbVarchiver.SelectedIndexChanged -= cbVarchiver_SelectedIndexChanged;

                RemplirListeVehicule();
                RemplirListeVehiculeArchiver();

                cbListeVehicules.SelectedIndex = -1;
                cbVarchiver.SelectedIndex = -1;

                gbInfos.Visible = false;
                btnAction.Visible = false;
                pbPhotoVehicule.Visible = false;

                cbListeVehicules.SelectedIndexChanged += cbListeVehicules_SelectedIndexChanged;
                cbVarchiver.SelectedIndexChanged += cbVarchiver_SelectedIndexChanged;

                cbListeVehicules.Visible = true;
                btnAction.Text = "ARCHIVER";
                cbVarchiver.Visible = true;
            }
            else if (etat == EtatGestionVehicule.Create)
            {
                lblVehicule.Text = "Gestion des Véhicules : Ajout";
                btnAction.Text = "AJOUTER";
                tbNbPassager.Clear();
                tbImmat.Clear();
                tbMarque.Clear();
                tbPhotoUrl.Clear();
                if (pbPhotoVehicule.Image != null)
                {
                    pbPhotoVehicule.Image.Dispose();
                    pbPhotoVehicule.Image = null;
                }
                cbManuel.SelectedIndex = -1;
                gbInfos.Visible = true;
                cbListeVehicules.Visible = false;
                cbVarchiver.Visible = false;
                btnAction.Visible = true;
                lblVarchiver.Visible = false;
                lblV.Visible = false;
                pbPhotoVehicule.Visible = true;
                btnChoisirPhoto.Visible = true;
            }
            else if (etat == EtatGestionVehicule.Update)
            {
                lblVehicule.Text = "Gestion des Véhicules : Modification";
                btnAction.Text = "MODIFIER";
                gbInfos.Visible = false;

                cbListeVehicules.SelectedIndexChanged -= cbListeVehicules_SelectedIndexChanged;

                RemplirListeVehicule();

                cbListeVehicules.SelectedIndex = -1;

                cbListeVehicules.SelectedIndexChanged += cbListeVehicules_SelectedIndexChanged;

                cbListeVehicules.Visible = true;
                cbVarchiver.Visible = false;
                btnAction.Visible = false;
                lblVarchiver.Visible = false;
                lblV.Visible = false;
                pbPhotoVehicule.Visible = false;
                if (pbPhotoVehicule.Image != null)
                {
                    pbPhotoVehicule.Image.Dispose();
                    pbPhotoVehicule.Image = null;
                }
            }
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ✅ MÉTHODE MODIFIÉE : Upload vers ImgBB
        private async void btnChoisirPhoto_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Fichiers Image|*.jpg;*.jpeg;*.png;*.bmp;*.webp";
            openFileDialog.Title = "Sélectionner une photo de véhicule";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string localFilePath = openFileDialog.FileName;

                try
                {
                    FileInfo fileInfo = new FileInfo(localFilePath);
                    if (fileInfo.Length > 5 * 1024 * 1024)
                    {
                        MessageBox.Show("L'image ne doit pas dépasser 5 Mo.",
                                      "Erreur",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Warning);
                        return;
                    }

                    if (pbPhotoVehicule.Image != null)
                    {
                        pbPhotoVehicule.Image.Dispose();
                        pbPhotoVehicule.Image = null;
                    }

                    using (var fileStream = new FileStream(localFilePath, FileMode.Open, FileAccess.Read))
                    {
                        pbPhotoVehicule.Image = Image.FromStream(fileStream);
                        pbPhotoVehicule.SizeMode = PictureBoxSizeMode.Zoom;
                        pbPhotoVehicule.Visible = true;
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
                    pbPhotoVehicule.Image?.Dispose();
                    pbPhotoVehicule.Image = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors du chargement de la photo : {ex.Message}",
                                  "Erreur",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                    pbPhotoVehicule.Image?.Dispose();
                    pbPhotoVehicule.Image = null;
                }
            }
        }
    }
}
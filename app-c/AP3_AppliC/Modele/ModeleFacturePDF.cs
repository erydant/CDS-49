using AP3_AppliC.Entities;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using static AP3_AppliC.Modele.ModeleFacture;

namespace AP3_AppliC.Modele
{
    public static class ModeleFacturePDF
    {
        private static BilanFinancier bilanEnCours;
        private static string cheminFichier;
        private static int pageActuelle = 0;
        private static float yPosition = 0;

        /// <summary>
        /// Génère une facture au format PDF
        /// </summary>
        /// <param name="bilan">Le bilan financier à imprimer</param>
        /// <param name="cheminSauvegarde">Chemin où sauvegarder le PDF</param>
        /// <returns>True si la génération a réussi</returns>
        public static bool GenererFacturePDF(BilanFinancier bilan, string cheminSauvegarde)
        {
            try
            {
                bilanEnCours = bilan;
                cheminFichier = cheminSauvegarde;
                pageActuelle = 0;

                // Créer un document d'impression
                PrintDocument printDocument = new PrintDocument();
                printDocument.PrintPage += new PrintPageEventHandler(PrintPage);

                // Utiliser Microsoft Print to PDF ou un équivalent
                printDocument.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                printDocument.PrinterSettings.PrintToFile = true;
                printDocument.PrinterSettings.PrintFileName = cheminSauvegarde;

                // Si Microsoft Print to PDF n'est pas disponible, essayer une alternative
                if (!printDocument.PrinterSettings.IsValid)
                {
                    // Fallback: créer une image et la sauvegarder
                    return GenererFactureImage(bilan, cheminSauvegarde);
                }

                printDocument.Print();
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Erreur lors de la génération du PDF : {ex.Message}",
                    "Erreur", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }

        private static void PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontTitre = new Font("Arial", 20, FontStyle.Bold);
            Font fontSousTitre = new Font("Arial", 14, FontStyle.Bold);
            Font fontNormal = new Font("Arial", 10);
            Font fontBold = new Font("Arial", 10, FontStyle.Bold);
            Font fontPetit = new Font("Arial", 8);

            Brush brush = Brushes.Black;
            Brush brushGris = Brushes.Gray;
            Brush brushBleu = Brushes.DarkBlue;
            Brush brushVert = new SolidBrush(Color.FromArgb(46, 204, 113));

            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float largeur = e.MarginBounds.Width;

            // En-tête avec logo et informations de l'auto-école
            g.FillRectangle(new SolidBrush(Color.FromArgb(41, 128, 185)), x, y, largeur, 80);

            g.DrawString("CHEVROLLIER DRIVING SCHOOL 49", fontTitre, Brushes.White, x + 20, y + 15);
            g.DrawString("Auto-École - Formation à la conduite", fontNormal, Brushes.White, x + 20, y + 50);

            y += 100;

            // Titre de la facture
            g.DrawString("FACTURE / BILAN FINANCIER", fontSousTitre, brushBleu, x, y);
            y += 30;

            // Date d'émission
            g.DrawString($"Date d'émission : {DateTime.Now:dd/MM/yyyy}", fontNormal, brush, x, y);
            g.DrawString($"N° Facture : CDS49-{bilanEnCours.Eleve.Ideleve}-{DateTime.Now:yyyyMMdd}",
                fontNormal, brush, x + 400, y);
            y += 40;

            // Informations de l'élève
            g.DrawString("INFORMATIONS CLIENT", fontBold, brush, x, y);
            y += 20;
            g.DrawRectangle(Pens.Gray, x, y, largeur, 100);
            y += 10;
            g.DrawString($"Nom : {bilanEnCours.Eleve.Nomeleve} {bilanEnCours.Eleve.Prenomeleve}",
                fontNormal, brush, x + 10, y);
            y += 20;
            g.DrawString($"Email : {bilanEnCours.Eleve.Emaileleve}", fontNormal, brush, x + 10, y);
            y += 20;
            g.DrawString($"Téléphone : {bilanEnCours.Eleve.Teleleve ?? "Non renseigné"}",
                fontNormal, brush, x + 10, y);
            y += 20;
            g.DrawString($"Date de naissance : {bilanEnCours.Eleve.Datenaissanceeleve:dd/MM/yyyy}",
                fontNormal, brush, x + 10, y);
            y += 40;

            // Statistiques
            g.DrawString("STATISTIQUES", fontBold, brush, x, y);
            y += 20;
            g.DrawString($"Heures de conduite réalisées : {bilanEnCours.TotalHeuresRealisees}h",
                fontNormal, brush, x, y);
            y += 20;
            g.DrawString($"Heures incluses dans les forfaits : {bilanEnCours.TotalHeuresIncluses}h",
                fontNormal, brush, x, y);
            y += 20;
            g.DrawString($"Heures supplémentaires : {bilanEnCours.HeuresSupplementairesEffectuees}h",
                fontNormal, brushVert, x, y);
            y += 40;

            // Détail des forfaits
            if (bilanEnCours.Forfaits.Any())
            {
                g.DrawString("FORFAITS SOUSCRITS", fontBold, brush, x, y);
                y += 20;

                // En-têtes de tableau
                g.FillRectangle(new SolidBrush(Color.LightGray), x, y, largeur, 25);
                g.DrawString("Date", fontBold, brush, x + 5, y + 5);
                g.DrawString("Libellé", fontBold, brush, x + 80, y + 5);
                g.DrawString("Prix", fontBold, brush, x + largeur - 100, y + 5);
                y += 25;

                foreach (var forfait in bilanEnCours.Forfaits)
                {
                    if (y > e.MarginBounds.Bottom - 100)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    g.DrawString(forfait.DateSouscription?.ToString("dd/MM/yyyy") ?? "-",
                        fontNormal, brush, x + 5, y);
                    g.DrawString(forfait.Libelle, fontNormal, brush, x + 80, y);
                    g.DrawString($"{forfait.PrixTotal:F2} €", fontNormal, brush, x + largeur - 100, y);
                    y += 20;
                }

                g.DrawString($"Sous-total forfaits : {bilanEnCours.TotalForfaits:F2} €",
                    fontBold, brushVert, x + largeur - 200, y);
                y += 30;
            }

            // Heures supplémentaires (masqué pour forfait perfectionnement)
            if (!bilanEnCours.EstForfaitPerfectionnement && bilanEnCours.HeuresSupplementaires.Any())
            {
                g.DrawString("HEURES SUPPLÉMENTAIRES", fontBold, brush, x, y);
                y += 20;

                foreach (var heure in bilanEnCours.HeuresSupplementaires)
                {
                    g.DrawString(heure.Description, fontNormal, brush, x, y);
                    y += 20;
                    g.DrawString($"{heure.PrixTotal:F2} €", fontBold, brush, x + largeur - 100, y - 20);
                }

                y += 10;
            }

            // Autres frais - section masquée car non géré en base de données
            // if (bilanEnCours.AutresFrais.Any())
            // {
            //     g.DrawString("AUTRES FRAIS", fontBold, brush, x, y);
            //     y += 20;
            //
            //     foreach (var frais in bilanEnCours.AutresFrais)
            //     {
            //         g.DrawString($"{frais.Libelle} - {frais.Description}", fontNormal, brush, x, y);
            //         g.DrawString($"{frais.PrixTotal:F2} €", fontNormal, brush, x + largeur - 100, y);
            //         y += 20;
            //     }
            //
            //     y += 10;
            // }

            // Total général
            y += 20;
            g.FillRectangle(new SolidBrush(Color.FromArgb(46, 204, 113)), x, y, largeur, 40);
            g.DrawString("MONTANT TOTAL :", new Font("Arial", 14, FontStyle.Bold),
                Brushes.White, x + 20, y + 10);
            g.DrawString($"{bilanEnCours.MontantTotal:F2} €", new Font("Arial", 14, FontStyle.Bold),
                Brushes.White, x + largeur - 150, y + 10);

            y += 60;

            // Pied de page
            g.DrawString("Chevrollier Driving School 49 - Auto-École agréée", fontPetit, brushGris, x, y);
            y += 15;
            g.DrawString("Adresse : 49 Rue de l'Auto-École, 49000 Angers", fontPetit, brushGris, x, y);
            y += 15;
            g.DrawString("Téléphone : 02 41 XX XX XX | Email : contact@cds49.com", fontPetit, brushGris, x, y);

            e.HasMorePages = false;
        }

        /// <summary>
        /// Méthode alternative pour générer une facture sous forme d'image si l'impression PDF échoue
        /// </summary>
        private static bool GenererFactureImage(BilanFinancier bilan, string cheminSauvegarde)
        {
            try
            {
                // Créer une image de grande résolution
                int width = 800;
                int height = 1100;

                using (Bitmap bitmap = new Bitmap(width, height))
                {
                    using (Graphics g = Graphics.FromImage(bitmap))
                    {
                        g.Clear(Color.White);

                        Font fontTitre = new Font("Arial", 18, FontStyle.Bold);
                        Font fontNormal = new Font("Arial", 10);
                        Font fontBold = new Font("Arial", 10, FontStyle.Bold);

                        float y = 20;
                        float x = 20;

                        // En-tête
                        g.FillRectangle(new SolidBrush(Color.FromArgb(41, 128, 185)), 0, 0, width, 60);
                        g.DrawString("CHEVROLLIER DRIVING SCHOOL 49", fontTitre, Brushes.White, x, 15);

                        y = 80;

                        // Titre
                        g.DrawString("FACTURE / BILAN FINANCIER", fontBold, Brushes.Black, x, y);
                        y += 30;

                        // Date
                        g.DrawString($"Date : {DateTime.Now:dd/MM/yyyy}", fontNormal, Brushes.Black, x, y);
                        y += 30;

                        // Informations élève
                        g.DrawString($"Élève : {bilan.Eleve.Prenomeleve} {bilan.Eleve.Nomeleve}", fontBold, Brushes.Black, x, y);
                        y += 20;
                        g.DrawString($"Email : {bilan.Eleve.Emaileleve}", fontNormal, Brushes.Black, x, y);
                        y += 40;

                        // Forfaits
                        g.DrawString("FORFAITS SOUSCRITS", fontBold, Brushes.Black, x, y);
                        y += 20;

                        foreach (var forfait in bilan.Forfaits)
                        {
                            g.DrawString($"{forfait.Libelle} : {forfait.PrixTotal:F2} €", fontNormal, Brushes.Black, x, y);
                            y += 20;
                        }

                        g.DrawString($"Total forfaits : {bilan.TotalForfaits:F2} €", fontBold, Brushes.Green, x, y);
                        y += 40;

                        // Heures supplémentaires
                        if (bilan.HeuresSupplementaires.Any())
                        {
                            g.DrawString("HEURES SUPPLÉMENTAIRES", fontBold, Brushes.Black, x, y);
                            y += 20;

                            foreach (var heure in bilan.HeuresSupplementaires)
                            {
                                g.DrawString($"{heure.Libelle} : {heure.PrixTotal:F2} €", fontNormal, Brushes.Black, x, y);
                                y += 20;
                            }

                            y += 20;
                        }

                        // Total
                        y += 20;
                        g.FillRectangle(new SolidBrush(Color.FromArgb(46, 204, 113)), 0, (int)y, width, 40);
                        g.DrawString($"MONTANT TOTAL : {bilan.MontantTotal:F2} €",
                            new Font("Arial", 14, FontStyle.Bold), Brushes.White, x, y + 10);
                    }

                    // Sauvegarder en PNG si l'extension est .pdf
                    string cheminImage = cheminSauvegarde.Replace(".pdf", ".png");
                    bitmap.Save(cheminImage, System.Drawing.Imaging.ImageFormat.Png);

                    System.Windows.Forms.MessageBox.Show(
                        $"Le PDF n'a pas pu être généré, mais une image a été créée à la place :\n{cheminImage}",
                        "Information", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);

                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Erreur lors de la génération de l'image : {ex.Message}",
                    "Erreur", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }
    }
}

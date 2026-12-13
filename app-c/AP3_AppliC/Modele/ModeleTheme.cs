using AP3_AppliC.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AP3_AppliC.Modele
{
    public static class ModeleTheme
    {
        /// <summary>
        /// Récupère tous les thèmes disponibles
        /// </summary>
        public static List<Theme> ListeThemes()
        {
            using (var context = new Ap3JjjContext())
            {
                return context.Themes
                    .Include(t => t.Questions)
                    .OrderBy(t => t.Libelletheme)
                    .ToList();
            }
        }

        /// <summary>
        /// Récupère un thème spécifique avec ses questions
        /// </summary>
        public static Theme RecupererTheme(int idTheme)
        {
            using (var context = new Ap3JjjContext())
            {
                return context.Themes
                    .Include(t => t.Questions)
                    .FirstOrDefault(t => t.Idtheme == idTheme);
            }
        }

        /// <summary>
        /// Ajoute un nouveau thème
        /// </summary>
        public static bool AjouterTheme(string libelleTheme, string imageUrl)
        {
            try
            {
                // Validation : libellé obligatoire
                if (string.IsNullOrWhiteSpace(libelleTheme))
                {
                    MessageBox.Show("Le libellé du thème est obligatoire.",
                        "Erreur de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                using (var context = new Ap3JjjContext())
                {
                    // Vérifier que le thème n'existe pas déjà
                    if (context.Themes.Any(t => t.Libelletheme.ToLower() == libelleTheme.ToLower()))
                    {
                        MessageBox.Show("Un thème avec ce libellé existe déjà.",
                            "Erreur de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    // Créer le nouveau thème
                    var nouveauTheme = new Theme
                    {
                        Libelletheme = libelleTheme,
                        Imagetheme = string.IsNullOrEmpty(imageUrl) ? null : imageUrl
                    };

                    context.Themes.Add(nouveauTheme);
                    context.SaveChanges();

                    MessageBox.Show("Le thème a été ajouté avec succès.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'ajout du thème : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Modifie un thème existant
        /// </summary>
        public static bool ModifierTheme(int idTheme, string libelleTheme, string imageUrl)
        {
            try
            {
                // Validation : libellé obligatoire
                if (string.IsNullOrWhiteSpace(libelleTheme))
                {
                    MessageBox.Show("Le libellé du thème est obligatoire.",
                        "Erreur de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                using (var context = new Ap3JjjContext())
                {
                    // Récupérer le thème existant
                    var theme = context.Themes.FirstOrDefault(t => t.Idtheme == idTheme);

                    if (theme == null)
                    {
                        MessageBox.Show("Thème introuvable.",
                            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    // Vérifier que le libellé n'est pas déjà utilisé par un autre thème
                    if (context.Themes.Any(t => t.Idtheme != idTheme &&
                                               t.Libelletheme.ToLower() == libelleTheme.ToLower()))
                    {
                        MessageBox.Show("Un autre thème utilise déjà ce libellé.",
                            "Erreur de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    // Mettre à jour le thème
                    theme.Libelletheme = libelleTheme;
                    theme.Imagetheme = string.IsNullOrEmpty(imageUrl) ? null : imageUrl;

                    context.SaveChanges();

                    MessageBox.Show("Le thème a été modifié avec succès.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification du thème : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Supprime un thème avec vérification des questions associées
        /// </summary>
        public static bool SupprimerTheme(int idTheme)
        {
            try
            {
                using (var context = new Ap3JjjContext())
                {
                    var theme = context.Themes
                        .Include(t => t.Questions)
                        .FirstOrDefault(t => t.Idtheme == idTheme);

                    if (theme == null)
                    {
                        MessageBox.Show("Thème introuvable.",
                            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    // Vérifier s'il y a des questions associées
                    if (theme.Questions.Any())
                    {
                        var resultat = MessageBox.Show(
                            $"Ce thème contient {theme.Questions.Count} question(s).\n\n" +
                            $"Voulez-vous vraiment supprimer ce thème et TOUTES ses questions ?\n\n" +
                            $"Cette action est irréversible !",
                            "Attention - Questions associées",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (resultat != DialogResult.Yes)
                            return false;

                        // Supprimer toutes les questions et leurs réponses
                        foreach (var question in theme.Questions.ToList())
                        {
                            // Supprimer les réponses de la question
                            var reponses = context.Reponses.Where(r => r.Idquestion == question.Idquestion);
                            context.Reponses.RemoveRange(reponses);

                            // Supprimer la question
                            context.Questions.Remove(question);
                        }
                    }
                    else
                    {
                        // Confirmation de suppression simple
                        var confirmation = MessageBox.Show(
                            $"Êtes-vous sûr de vouloir supprimer ce thème ?\n\n" +
                            $"Thème : {theme.Libelletheme}\n\n" +
                            $"Cette action est irréversible !",
                            "Confirmation de suppression",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (confirmation != DialogResult.Yes)
                            return false;
                    }

                    // Supprimer le thème
                    context.Themes.Remove(theme);
                    context.SaveChanges();

                    MessageBox.Show("Le thème a été supprimé avec succès.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la suppression du thème : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}

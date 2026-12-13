using AP3_AppliC.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AP3_AppliC.Modele
{
    public static class ModeleQuestion
    {
        /// <summary>
        /// Récupère toutes les questions avec leurs réponses et thèmes
        /// </summary>
        public static List<Question> ListeQuestions()
        {
            using (var context = new Ap3JjjContext())
            {
                return context.Questions
                    .Include(q => q.Reponses)
                    .Include(q => q.Theme)
                    .OrderBy(q => q.Idquestion)
                    .ToList();
            }
        }

        /// <summary>
        /// Récupère tous les thèmes disponibles
        /// </summary>
        public static List<Theme> ListeThemes()
        {
            using (var context = new Ap3JjjContext())
            {
                return context.Themes
                    .OrderBy(t => t.Libelletheme)
                    .ToList();
            }
        }

        /// <summary>
        /// Récupère une question spécifique avec ses réponses
        /// </summary>
        public static Question RecupererQuestion(int idQuestion)
        {
            using (var context = new Ap3JjjContext())
            {
                return context.Questions
                    .Include(q => q.Reponses)
                    .Include(q => q.Theme)
                    .FirstOrDefault(q => q.Idquestion == idQuestion);
            }
        }

        /// <summary>
        /// Ajoute une nouvelle question avec ses réponses
        /// </summary>
        public static bool AjouterQuestion(string libelleQuestion, int themeId, string cheminImage,
            List<(string libelle, bool estValide)> reponses)
        {
            try
            {
                // Validation : au moins une réponse valide
                if (!reponses.Any(r => r.estValide))
                {
                    MessageBox.Show("Au moins une réponse doit être marquée comme valide.",
                        "Erreur de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validation : au moins 2 réponses
                if (reponses.Count < 2)
                {
                    MessageBox.Show("Une question doit avoir au moins 2 réponses.",
                        "Erreur de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                using (var context = new Ap3JjjContext())
                {
                    // Créer la nouvelle question
                    var nouvelleQuestion = new Question
                    {
                        Libellequestion = libelleQuestion,
                        ThemeId = themeId,
                        Imagequestion = string.IsNullOrEmpty(cheminImage) ? "" : cheminImage
                    };

                    context.Questions.Add(nouvelleQuestion);
                    context.SaveChanges();

                    // Ajouter les réponses
                    int numReponse = 1;
                    foreach (var reponse in reponses.Where(r => !string.IsNullOrWhiteSpace(r.libelle)))
                    {
                        var nouvelleReponse = new Reponse
                        {
                            Idquestion = nouvelleQuestion.Idquestion,
                            Numreponse = numReponse,
                            Libellereponse = reponse.libelle,
                            Valide = reponse.estValide
                        };

                        context.Reponses.Add(nouvelleReponse);
                        numReponse++;
                    }

                    context.SaveChanges();

                    MessageBox.Show("La question a été ajoutée avec succès.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'ajout de la question : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Modifie une question existante avec ses réponses
        /// </summary>
        public static bool ModifierQuestion(int idQuestion, string libelleQuestion, int themeId,
            string cheminImage, List<(string libelle, bool estValide)> reponses)
        {
            try
            {
                // Validation : au moins une réponse valide
                if (!reponses.Any(r => r.estValide))
                {
                    MessageBox.Show("Au moins une réponse doit être marquée comme valide.",
                        "Erreur de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Validation : au moins 2 réponses
                if (reponses.Count < 2)
                {
                    MessageBox.Show("Une question doit avoir au moins 2 réponses.",
                        "Erreur de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                using (var context = new Ap3JjjContext())
                {
                    // Récupérer la question existante
                    var question = context.Questions
                        .Include(q => q.Reponses)
                        .FirstOrDefault(q => q.Idquestion == idQuestion);

                    if (question == null)
                    {
                        MessageBox.Show("Question introuvable.",
                            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    // Mettre à jour la question
                    question.Libellequestion = libelleQuestion;
                    question.ThemeId = themeId;
                    question.Imagequestion = string.IsNullOrEmpty(cheminImage) ? "" : cheminImage;

                    // Supprimer les anciennes réponses
                    context.Reponses.RemoveRange(question.Reponses);

                    // Ajouter les nouvelles réponses
                    int numReponse = 1;
                    foreach (var reponse in reponses.Where(r => !string.IsNullOrWhiteSpace(r.libelle)))
                    {
                        var nouvelleReponse = new Reponse
                        {
                            Idquestion = idQuestion,
                            Numreponse = numReponse,
                            Libellereponse = reponse.libelle,
                            Valide = reponse.estValide
                        };

                        context.Reponses.Add(nouvelleReponse);
                        numReponse++;
                    }

                    context.SaveChanges();

                    MessageBox.Show("La question a été modifiée avec succès.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification de la question : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Supprime une question avec toutes ses réponses
        /// </summary>
        public static bool SupprimerQuestion(int idQuestion)
        {
            try
            {
                using (var context = new Ap3JjjContext())
                {
                    var question = context.Questions
                        .Include(q => q.Reponses)
                        .FirstOrDefault(q => q.Idquestion == idQuestion);

                    if (question == null)
                    {
                        MessageBox.Show("Question introuvable.",
                            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    // Confirmation de suppression
                    var confirmation = MessageBox.Show(
                        $"Êtes-vous sûr de vouloir supprimer cette question ?\n\n" +
                        $"Question : {question.Libellequestion}\n" +
                        $"Nombre de réponses : {question.Reponses.Count}\n\n" +
                        $"Cette action est irréversible !",
                        "Confirmation de suppression",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirmation != DialogResult.Yes)
                        return false;

                    // Supprimer les réponses
                    context.Reponses.RemoveRange(question.Reponses);

                    // Supprimer la question
                    context.Questions.Remove(question);
                    context.SaveChanges();

                    MessageBox.Show("La question a été supprimée avec succès.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la suppression de la question : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}

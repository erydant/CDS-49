using AP3_AppliC.Entities;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP3_AppliC.Modele
{
    public static class ModeleDemande
    {
        /// <summary>
        /// Retourne uniquement les demandes non traitées, triées par date (les plus anciennes en premier)
        /// </summary>
        /// <returns>Liste des demandes non traitées</returns>
        public static List<DemandeAvecDetails> ListeDemandesNonTraitees()
        {
            try
            {
                var demandes = Modele.Connexion.MonModel.Demanders
                    .Include(d => d.IdeleveNavigation)
                    .Include(d => d.IdtypedemandeNavigation)
                    .Where(d => !d.Etatdemande) // Seulement les demandes non traitées
                    .Select(d => new DemandeAvecDetails
                    {
                        IdDemande = d.Iddemande,
                        NomEleve = d.IdeleveNavigation.Nomeleve,
                        PrenomEleve = d.IdeleveNavigation.Prenomeleve,
                        TypeDemande = d.IdtypedemandeNavigation.Nomtypedemande,
                        DateCreation = d.Datecreationdemande,
                        Commentaire = d.Commentaire ?? "Aucun commentaire",
                        EtatDemande = d.Etatdemande
                    })
                    .OrderBy(d => d.DateCreation) // Tri par date : les plus anciennes en premier
                    .ToList();

                return demandes;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la récupération des demandes : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<DemandeAvecDetails>();
            }
        }

        /// <summary>
        /// Récupère une demande spécifique par son ID
        /// </summary>
        /// <param name="idDemande">ID de la demande</param>
        /// <returns>La demande correspondante</returns>
        public static Demander RecupererDemande(int idDemande)
        {
            try
            {
                return Modele.Connexion.MonModel.Demanders
                    .Include(d => d.IdeleveNavigation)
                    .Include(d => d.IdtypedemandeNavigation)
                    .FirstOrDefault(d => d.Iddemande == idDemande);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la récupération de la demande : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// Récupère l'ID de l'élève associé à une demande
        /// </summary>
        /// <param name="idDemande">ID de la demande</param>
        /// <returns>L'ID de l'élève ou -1 si non trouvé</returns>
        public static int RecupererIdEleve(int idDemande)
        {
            try
            {
                var demande = Modele.Connexion.MonModel.Demanders
                    .FirstOrDefault(d => d.Iddemande == idDemande);
                return demande?.Ideleve ?? -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la récupération de l'ID élève : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        /// <summary>
        /// Marque une demande comme traitée (Etatdemande = true)
        /// </summary>
        /// <param name="idDemande">ID de la demande à marquer comme traitée</param>
        /// <returns>True si la mise à jour a réussi, False sinon</returns>
        public static bool MarquerDemandeTraitee(int idDemande)
        {
            try
            {
                var demande = Modele.Connexion.MonModel.Demanders
                    .FirstOrDefault(d => d.Iddemande == idDemande);

                if (demande == null)
                {
                    MessageBox.Show("Demande introuvable.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                demande.Etatdemande = true;
                Modele.Connexion.MonModel.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la mise à jour de la demande : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }

    /// <summary>
    /// Classe pour représenter une demande avec tous ses détails (pour l'affichage)
    /// </summary>
    public class DemandeAvecDetails
    {
        public int IdDemande { get; set; }
        public string NomEleve { get; set; }
        public string PrenomEleve { get; set; }
        public string TypeDemande { get; set; }
        public DateTime DateCreation { get; set; }
        public string Commentaire { get; set; }
        public bool EtatDemande { get; set; }

        // Propriétés calculées pour l'affichage
        public string NomCompletEleve => $"{PrenomEleve} {NomEleve}";
        public string DateCreationFormatee => DateCreation.ToString("dd/MM/yyyy HH:mm");
    }
}

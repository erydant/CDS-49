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
    public static class ModeleConduire
    {
        // Classe pour retourner le résultat de vérification
        public class ResultatDisponibilite
        {
            public bool EstDisponible { get; set; }
            public string MessageErreur { get; set; }
        }

        // Vérifier les disponibilités (élève, moniteur, véhicule)
        public static ResultatDisponibilite VerifierDisponibilites(
            int idEleve, int idMoniteur, int idVehicule, DateTime dateHeure)
        {
            try
            {
                using (var context = new Ap3JjjContext())
                {
                    // Vérifier si l'élève est déjà occupé à ce créneau
                    bool eleveOccupe = context.Conduires.Any(c =>
                        c.Ideleve == idEleve &&
                        c.Heuredebut == dateHeure);

                    if (eleveOccupe)
                    {
                        return new ResultatDisponibilite
                        {
                            EstDisponible = false,
                            MessageErreur = "L'élève a déjà une leçon planifiée à cette date et heure."
                        };
                    }

                    // Vérifier si le moniteur est déjà occupé
                    bool moniteurOccupe = context.Conduires.Any(c =>
                        c.Idmoniteur == idMoniteur &&
                        c.Heuredebut == dateHeure);

                    if (moniteurOccupe)
                    {
                        return new ResultatDisponibilite
                        {
                            EstDisponible = false,
                            MessageErreur = "Le moniteur a déjà une leçon planifiée à cette date et heure."
                        };
                    }

                    // Vérifier si le véhicule est déjà utilisé
                    bool vehiculeOccupe = context.Conduires.Any(c =>
                        c.Idvehicule == idVehicule &&
                        c.Heuredebut == dateHeure);

                    if (vehiculeOccupe)
                    {
                        return new ResultatDisponibilite
                        {
                            EstDisponible = false,
                            MessageErreur = "Le véhicule est déjà utilisé à cette date et heure."
                        };
                    }

                    // Tout est disponible ✅
                    return new ResultatDisponibilite
                    {
                        EstDisponible = true,
                        MessageErreur = null
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResultatDisponibilite
                {
                    EstDisponible = false,
                    MessageErreur = $"Erreur lors de la vérification : {ex.Message}"
                };
            }
        }

        // Planifier une leçon de conduite
        public static bool PlanifierLecon(
            int idEleve, int idMoniteur, int idVehicule, DateTime dateHeure, string lieu)
        {
            try
            {
                using (var context = new Ap3JjjContext())
                {
                    // Vérifier une dernière fois les disponibilités
                    var dispo = VerifierDisponibilites(idEleve, idMoniteur, idVehicule, dateHeure);

                    if (!dispo.EstDisponible)
                    {
                        MessageBox.Show(dispo.MessageErreur, "Conflit détecté",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    // Récupérer les informations pour l'email AVANT de créer la leçon
                    var eleve = context.Eleves.FirstOrDefault(e => e.Ideleve == idEleve);
                    var moniteur = context.Moniteurs.FirstOrDefault(m => m.Idmoniteur == idMoniteur);
                    var vehicule = context.Vehicules.FirstOrDefault(v => v.Idvehicule == idVehicule);

                    if (eleve == null || moniteur == null || vehicule == null)
                    {
                        MessageBox.Show("Erreur : données introuvables.", "Erreur",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    // Créer la leçon de conduite
                    var lecon = new Conduire
                    {
                        Ideleve = idEleve,
                        Idmoniteur = idMoniteur,
                        Idvehicule = idVehicule,
                        Heuredebut = dateHeure,
                        Lieurdv = lieu // NULL = auto-école, sinon adresse complète
                    };

                    context.Conduires.Add(lecon);
                    context.SaveChanges();

                    // Envoyer l'email de notification d'ajout de leçon
                    try
                    {
                        string emailEleve = eleve.Emaileleve;
                        string nomEleve = eleve.Nomeleve;
                        string prenomEleve = eleve.Prenomeleve;
                        string nomMoniteur = $"{moniteur.Prenommoniteur} {moniteur.Nommoniteur}";
                        string designationVehicule = vehicule.Designation ?? "N/A";
                        string lieuRdv = string.IsNullOrEmpty(lieu) ? "à l'auto-école" : lieu;

                        Controleur.EmailAjoutLecon(emailEleve, nomEleve, prenomEleve,
                            dateHeure, nomMoniteur, designationVehicule, lieuRdv);
                    }
                    catch (Exception emailEx)
                    {
                        Console.WriteLine($"Erreur lors de l'envoi de l'email d'ajout de leçon : {emailEx.Message}");
                        // On continue même si l'email n'a pas pu être envoyé
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la planification : {ex.Message}",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Récupérer les créneaux disponibles pour un moniteur sur une journée
        public static List<DateTime> GetCreneauxDisponibles(int idMoniteur, DateTime date)
        {
            using (var context = new Ap3JjjContext())
            {
                // Heures de travail : 8h à 19h (créneaux d'1 heure)
                List<DateTime> tousLesCreneaux = new List<DateTime>();

                for (int heure = 8; heure < 19; heure++)
                {
                    tousLesCreneaux.Add(new DateTime(date.Year, date.Month, date.Day, heure, 0, 0));
                }

                // Retirer les créneaux déjà occupés par ce moniteur
                var creneauxOccupes = context.Conduires
                    .Where(c => c.Idmoniteur == idMoniteur &&
                               c.Heuredebut.Date == date.Date)
                    .Select(c => c.Heuredebut)
                    .ToList();

                return tousLesCreneaux.Except(creneauxOccupes).ToList();
            }
        }

        // Récupérer les leçons planifiées
        public static List<Conduire> GetLeconsPlanifiees(DateTime? dateDebut = null, DateTime? dateFin = null)
        {
            using (var context = new Ap3JjjContext())
            {
                var query = context.Conduires
                    .Include(c => c.IdeleveNavigation)
                    .Include(c => c.IdmoniteurNavigation)
                    .Include(c => c.IdvehiculeNavigation)
                    .AsQueryable();

                if (dateDebut.HasValue)
                {
                    query = query.Where(c => c.Heuredebut >= dateDebut.Value);
                }

                if (dateFin.HasValue)
                {
                    query = query.Where(c => c.Heuredebut <= dateFin.Value);
                }

                return query.OrderBy(c => c.Heuredebut).ToList();
            }
        }
        public static List<Conduire> ListeLeconsParEleve(int idEleve)
        {
            using (var context = new Ap3JjjContext())
            {
                return context.Conduires
                    .Include(c => c.IdmoniteurNavigation)
                    .Include(c => c.IdvehiculeNavigation)
                    .Where(c => c.Ideleve == idEleve)
                    .OrderBy(c => c.Heuredebut)
                    .ToList();
            }
        }
        /// <summary>
        /// Supprime une leçon de conduite et envoie un email de notification
        /// </summary>
        /// <param name="idEleve">ID de l'élève</param>
        /// <param name="idMoniteur">ID du moniteur</param>
        /// <param name="idVehicule">ID du véhicule</param>
        /// <param name="heureDebut">Date et heure de début de la leçon</param>
        /// <returns>True si la suppression a réussi</returns>
        public static bool SupprimerLecon(int idEleve, int idMoniteur, int idVehicule, DateTime heureDebut)
        {
            try
            {
                using (var context = new Ap3JjjContext())
                {
                    // Rechercher la leçon avec la clé primaire composite
                    var lecon = context.Conduires
                        .Include(c => c.IdeleveNavigation)
                        .Include(c => c.IdmoniteurNavigation)
                        .Include(c => c.IdvehiculeNavigation)
                        .FirstOrDefault(c =>
                            c.Ideleve == idEleve &&
                            c.Idmoniteur == idMoniteur &&
                            c.Idvehicule == idVehicule &&
                            c.Heuredebut == heureDebut);

                    if (lecon == null)
                    {
                        MessageBox.Show("Leçon introuvable.", "Erreur",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    // Vérifier si la leçon n'est pas déjà passée
                    if (lecon.Heuredebut < DateTime.Now)
                    {
                        var confirmation = MessageBox.Show(
                            "Cette leçon est déjà passée. Voulez-vous vraiment la supprimer ?",
                            "Leçon passée",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (confirmation != DialogResult.Yes)
                        {
                            return false;
                        }
                    }

                    // Sauvegarder les informations pour l'email AVANT suppression
                    string emailEleve = lecon.IdeleveNavigation?.Emaileleve;
                    string nomEleve = lecon.IdeleveNavigation?.Nomeleve;
                    string prenomEleve = lecon.IdeleveNavigation?.Prenomeleve;
                    string nomMoniteur = $"{lecon.IdmoniteurNavigation?.Prenommoniteur} {lecon.IdmoniteurNavigation?.Nommoniteur}";
                    string vehicule = lecon.IdvehiculeNavigation?.Designation ?? "N/A";
                    string lieu = string.IsNullOrEmpty(lecon.Lieurdv) ? "Auto-École (par défaut)" : lecon.Lieurdv;
                    DateTime dateHeureLecon = lecon.Heuredebut;

                    // Supprimer la leçon
                    context.Conduires.Remove(lecon);
                    context.SaveChanges();

                    // Envoyer l'email de notification via le Controleur
                    if (!string.IsNullOrEmpty(emailEleve) &&
                        !string.IsNullOrEmpty(nomEleve) &&
                        !string.IsNullOrEmpty(prenomEleve))
                    {
                        Controleur.EmailAnnulationLecon(emailEleve, nomEleve, prenomEleve,
                            dateHeureLecon, nomMoniteur, vehicule, lieu);
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la suppression : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Supprime une leçon directement à partir de l'objet Conduire
        /// </summary>
        /// <param name="lecon">Objet Conduire à supprimer</param>
        /// <returns>True si la suppression a réussi</returns>
        public static bool SupprimerLecon(Conduire lecon)
        {
            if (lecon == null)
                return false;

            return SupprimerLecon(lecon.Ideleve, lecon.Idmoniteur, lecon.Idvehicule, lecon.Heuredebut);
        }

        /// <summary>
        /// Modifie le créneau horaire d'une leçon existante
        /// </summary>
        /// <param name="ancienneLecon">La leçon à modifier</param>
        /// <param name="nouvelleDate">Nouvelle date et heure</param>
        /// <returns>True si la modification a réussi</returns>
        public static bool ModifierCreneauLecon(Conduire ancienneLecon, DateTime nouvelleDate)
        {
            try
            {
                using (var context = new Ap3JjjContext())
                {
                    // Vérifier la disponibilité du nouveau créneau
                    var dispo = VerifierDisponibilites(ancienneLecon.Ideleve, ancienneLecon.Idmoniteur,
                        ancienneLecon.Idvehicule, nouvelleDate);

                    if (!dispo.EstDisponible)
                    {
                        MessageBox.Show(dispo.MessageErreur, "Créneau indisponible",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    // Retrouver la leçon existante
                    var leconExistante = context.Conduires
                        .Include(c => c.IdeleveNavigation)
                        .Include(c => c.IdmoniteurNavigation)
                        .Include(c => c.IdvehiculeNavigation)
                        .FirstOrDefault(c =>
                            c.Ideleve == ancienneLecon.Ideleve &&
                            c.Idmoniteur == ancienneLecon.Idmoniteur &&
                            c.Idvehicule == ancienneLecon.Idvehicule &&
                            c.Heuredebut == ancienneLecon.Heuredebut);

                    if (leconExistante == null)
                    {
                        MessageBox.Show("Leçon introuvable.", "Erreur",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    // Sauvegarder les infos pour l'email
                    string emailEleve = leconExistante.IdeleveNavigation?.Emaileleve;
                    string nomEleve = leconExistante.IdeleveNavigation?.Nomeleve;
                    string prenomEleve = leconExistante.IdeleveNavigation?.Prenomeleve;
                    string nomMoniteur = $"{leconExistante.IdmoniteurNavigation?.Prenommoniteur} {leconExistante.IdmoniteurNavigation?.Nommoniteur}";
                    string vehicule = leconExistante.IdvehiculeNavigation?.Designation ?? "N/A";
                    string lieu = string.IsNullOrEmpty(leconExistante.Lieurdv) ? "Auto-École" : leconExistante.Lieurdv;
                    DateTime ancienneDateHeure = leconExistante.Heuredebut;

                    // Créer une nouvelle leçon avec le nouveau créneau
                    var nouvelleLecon = new Conduire
                    {
                        Ideleve = leconExistante.Ideleve,
                        Idmoniteur = leconExistante.Idmoniteur,
                        Idvehicule = leconExistante.Idvehicule,
                        Heuredebut = nouvelleDate,
                        Lieurdv = leconExistante.Lieurdv
                    };

                    // Supprimer l'ancienne et ajouter la nouvelle
                    context.Conduires.Remove(leconExistante);
                    context.Conduires.Add(nouvelleLecon);
                    context.SaveChanges();

                    // Envoyer l'email de notification
                    if (!string.IsNullOrEmpty(emailEleve))
                    {
                        Controleur.EmailModificationLecon(emailEleve, nomEleve, prenomEleve,
                            ancienneDateHeure, nouvelleDate, nomMoniteur, vehicule, lieu);
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }

}

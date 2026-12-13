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
    public static class ModeleEleve
    {
        /// <summary>
        /// Retourne la liste des élèves
        /// </summary>
        /// <returns></returns>
        public static List<Entities.Eleve> listeEleves()
        {
            return Modele.Connexion.MonModel.Eleves.ToList();
        }

        public static List<Entities.Eleve> listeEleveNonArchive()
        {
            return Modele.Connexion.MonModel.Eleves
                .Where(e => !e.IsArchive)
                .ToList();
        }

        /// <summary>
        /// Récupère l'objet entier de l'élève dont l'identifiant est passé en paramètre
        /// </summary>
        /// <param name="idE"></param>
        /// <returns></returns>
        public static Eleve RecupererEleve(int idE)
        {
            Eleve unE = new Eleve();
            try
            {
                unE = Modele.Connexion.MonModel.Eleves.First(x => x.Ideleve == idE);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
            return unE;
        }

        /// <summary>
        /// Liste les forfaits de l'élève passé en paramètre
        /// </summary>
        /// <param name="idE"></param>
        /// <returns></returns>
        public static List<Inscrire> listeForfaitsParEleve(int idE)
        {
            // récupère les inscriptions de cet élève passé en paramètre
            Eleve E = Modele.Connexion.MonModel.Eleves.Include(p => p.Inscrires).ThenInclude(p => p.IdforfaitNavigation).First(x => x.Ideleve == idE);

            List<Inscrire> lesI = E.Inscrires.ToList();

            return lesI;
        }

        /// <summary>
        /// Permet d'ajouter une attribution de forfait à un élève
        /// </summary>
        /// <param name="idEeleve"></param>
        /// <param name="idForfait"></param>
        /// <returns></returns>
        public static bool AjoutInscrire(int idEeleve, int idForfait)
        {
            Inscrire uneInscr;
            bool vretour = true;
            try
            {
                // ajout dans la table Inscrire
                uneInscr = new Inscrire();
                uneInscr.Ideleve = idEeleve;
                uneInscr.Idforfait = idForfait;
                // date du jour ajoutée
                uneInscr.Dateinscription = DateOnly.FromDateTime(DateTime.Today.Date);

                Modele.Connexion.MonModel.Inscrires.Add(uneInscr);
                Modele.Connexion.MonModel.SaveChanges();

            }
            catch (Exception ex)
            {
                vretour = false;
               // MessageBox.Show(ex.Message.ToString());
            }
            return vretour;
        }
        public static bool AjouterEleve(string nom, string prenom, string email, DateOnly dateNaissance, string telephone, List<int> idsForfaits)
        {
            try
            {
                // Générer le mot de passe par défaut
                string motDePasseParDefaut = GenererMotDePasseParDefaut(nom, prenom);

                // Ajouter le "pepper" pour compatibilité avec le code PHP
                const string pepper = "umamusume";
                string motDePasseAvecPepper = motDePasseParDefaut + pepper;

                // Créer le nouvel élève
                var nouvelEleve = new Eleve
                {
                    Nomeleve = nom,
                    Prenomeleve = prenom,
                    Emaileleve = email,
                    Motpasseeleve = BCrypt.Net.BCrypt.HashPassword(motDePasseAvecPepper),
                    Datenaissanceeleve = dateNaissance,
                    Teleleve = telephone,
                    FirstConnection = true
                };

                // Ajouter l'élève à la base de données
                Modele.Connexion.MonModel.Eleves.Add(nouvelEleve);
                Modele.Connexion.MonModel.SaveChanges(); // Sauvegarder pour obtenir l'ID de l'élève

                // Ajouter les forfaits dans la table Inscrire
                foreach (int idForfait in idsForfaits)
                {
                    var inscription = new Inscrire
                    {
                        Ideleve = nouvelEleve.Ideleve,
                        Idforfait = idForfait,
                        Dateinscription = DateOnly.FromDateTime(DateTime.Now)
                    };
                    Modele.Connexion.MonModel.Inscrires.Add(inscription);
                }

                // Sauvegarder les inscriptions
                Modele.Connexion.MonModel.SaveChanges();

                // Récupérer les forfaits pour l'email
                var forfaitsSelectionnes = Modele.Connexion.MonModel.Forfaits
                    .Where(f => idsForfaits.Contains(f.Idforfait))
                    .ToList();

                // Envoyer l'email de confirmation
                Controleur.CreationEmailEleve(email, nom, prenom, motDePasseParDefaut, dateNaissance, telephone, forfaitsSelectionnes);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'ajout de l'élève : {ex.Message}");
                MessageBox.Show($"Erreur lors de l'ajout de l'élève : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool ModifierEleve(int idEleve, string nom, string prenom, string email, string telephone, List<int> idsForfaits)
        {
            try
            {
                // Récupérer l'élève à modifier
                var eleve = Modele.Connexion.MonModel.Eleves.FirstOrDefault(e => e.Ideleve == idEleve);

                if (eleve == null)
                {
                    MessageBox.Show("Élève introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Mettre à jour les informations de l'élève
                eleve.Nomeleve = nom;
                eleve.Prenomeleve = prenom;
                eleve.Emaileleve = email;
                eleve.Teleleve = telephone;

                // Supprimer les anciennes inscriptions
                var anciensInscrits = Modele.Connexion.MonModel.Inscrires
                    .Where(i => i.Ideleve == idEleve)
                    .ToList();
                Modele.Connexion.MonModel.Inscrires.RemoveRange(anciensInscrits);

                // Ajouter les nouvelles inscriptions
                foreach (int idForfait in idsForfaits)
                {
                    var nouvelleInscription = new Inscrire
                    {
                        Ideleve = idEleve,
                        Idforfait = idForfait,
                        Dateinscription = DateOnly.FromDateTime(DateTime.Now)
                    };
                    Modele.Connexion.MonModel.Inscrires.Add(nouvelleInscription);
                }

                // Sauvegarder toutes les modifications
                Modele.Connexion.MonModel.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la modification de l'élève : {ex.Message}");
                MessageBox.Show($"Erreur lors de la modification de l'élève : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        // Méthode pour générer un mot de passe par défaut
        private static string GenererMotDePasseParDefaut(string nom, string prenom)
        {
            // Format : Prenom.Nom (exemple: Jean.Dupont)
            return $"{prenom}.{nom}";
        }
        public static List<Eleve> listeElevesAvecHeures()
        {
            using (var context = new Ap3JjjContext())
            {
                return context.Eleves
            .Include(e => e.Inscrires)
                .ThenInclude(i => i.IdforfaitNavigation)
            .Include(e => e.Conduires)
            .ToList();

            }
        }

        public static bool ArchiverEleve(int idEleve)
        {
            try
            {
                // Récupérer l'élève à archiver
                Eleve eleve = Modele.Connexion.MonModel.Eleves.FirstOrDefault(v => v.Ideleve == idEleve);

                if (eleve == null)
                {
                    return false;
                }

                // Sauvegarder les informations avant l'archivage pour l'email
                string email = eleve.Emaileleve;
                string nom = eleve.Nomeleve;
                string prenom = eleve.Prenomeleve;

                // Archiver l'élève
                eleve.IsArchive = true;

                Modele.Connexion.MonModel.SaveChanges();

                // Envoyer l'email de notification d'archivage
                try
                {
                    Controleur.EmailArchivageEleve(email, nom, prenom);
                }
                catch (Exception emailEx)
                {
                    Console.WriteLine($"Erreur lors de l'envoi de l'email d'archivage : {emailEx.Message}");
                    // On continue même si l'email n'a pas pu être envoyé
                }

                return true;
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Erreur lors de l'archivage de l'élève : {ex.Message}");
                MessageBox.Show($"Erreur lors de l'archivage de l'élève : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool DesarchiverEleve(int idEleve)
        {
            try
            {
                // Récupérer l'élève à désarchiver
                Eleve eleve = Modele.Connexion.MonModel.Eleves.FirstOrDefault(v => v.Ideleve == idEleve);

                if (eleve == null)
                {
                    return false;
                }

                // Sauvegarder les informations pour l'email
                string email = eleve.Emaileleve;
                string nom = eleve.Nomeleve;
                string prenom = eleve.Prenomeleve;

                // Désarchiver l'élève
                eleve.IsArchive = false;

                Modele.Connexion.MonModel.SaveChanges();

                // Envoyer l'email de notification de désarchivage
                try
                {
                    Controleur.EmailDesarchivageEleve(email, nom, prenom);
                }
                catch (Exception emailEx)
                {
                    Console.WriteLine($"Erreur lors de l'envoi de l'email de désarchivage : {emailEx.Message}");
                    // On continue même si l'email n'a pas pu être envoyé
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du désarchivage de l'élève : {ex.Message}");
                MessageBox.Show($"Erreur lors du désarchivage de l'élève : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static List<Eleve> listeElevesArchives()
        {
            return Modele.Connexion.MonModel.Eleves
                .Where(e => e.IsArchive)
                .ToList();
        }
    }
}

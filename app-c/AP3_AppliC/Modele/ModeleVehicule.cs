using AP3_AppliC.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AP3_AppliC.Modele
{
    public static class ModelVehicule
    {
        public static List<Vehicule> listeVehicule()
        {
            return Modele.Connexion.MonModel.Vehicules
                .Where(v => !v.Archiver) // Exclut les véhicules archivés
                .ToList();
        }
        public static List<Vehicule> listeVehiculeArchiver()
        {
            return Modele.Connexion.MonModel.Vehicules
                .Where(v => v.Archiver) 
                .ToList();
        }


        /// <summary>
        /// Récupère l'objet VEEHICULE correspondant à l'identifiant passé en paramètre
        /// </summary>
        /// <param name="idVehicule"></param>
        /// <returns></returns>
        public static Vehicule RecupererVehicule(int idVehicule)
        {
            Vehicule unV = new Vehicule();
            try
            {
                unV = Modele.Connexion.MonModel.Vehicules.First(x => x.Idvehicule == idVehicule);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
            return unV;
        }

        /// <summary>
        /// Retourne vrai si l'ajout d'un moniteur a pu avoir lieu
        /// </summary>
        /// <param name="nbPassager"></param>
        /// <param name="Immat"></param>
        /// <param name="Marque"></param>
        /// <param name="Manuel"></param>
        /// <returns></returns>
        public static bool AjoutVehicule(int nbPassager, string Immat, string Marque, bool Manuel, string photoUrl)
        {
            Vehicule unV;
            bool vretour = true;
            try
            {
                // ajout dans la table Moniteur
                unV = new Vehicule();
                unV.Nbpassagers = nbPassager;
                unV.Immatriculation = Immat;
                unV.Designation = Marque;
                unV.Manuel = Manuel;
                unV.PhotoUrl = photoUrl;
                Modele.Connexion.MonModel.Vehicules.Add(unV);
                Modele.Connexion.MonModel.SaveChanges();

            }
            catch (Exception ex)
            {
                vretour = false;
                MessageBox.Show(ex.Message.ToString());
            }
            return vretour;
        }

        /// <summary>
        /// Retourne vrai si la modification d'un moniteur a pu avoir lieu (id passé en paramètre)
        /// </summary>
        /// <param name="idV"></param>
        /// <param name="nbPassager"></param>
        /// <param name="Immat"></param>
        /// <param name="Marque"></param>
        /// <param name="Manuel"></param>
        /// <returns></returns>
        public static bool ModificationVehicule(int idV, int nbPassager, string Immat, string Marque, bool Manuel, string photoUrl)
        {
            Vehicule unV;
            bool vretour = true;
            try
            {
                // récupération de l'hackathon à modifier
                unV = RecupererVehicule(idV);

                // mise à jour des champs de l'hackathon
                unV.Nbpassagers = nbPassager;
                unV.Immatriculation = Immat;
                unV.Designation = Marque;
                unV.Manuel = Manuel;
                unV.PhotoUrl=photoUrl;

                Modele.Connexion.MonModel.SaveChanges();
            }
            catch (Exception ex)
            {
                vretour = false;
                MessageBox.Show(ex.Message.ToString());
            }
            return vretour;
        }
        public static bool ArchiverVehicule(int idVehicule)
        {
            try
            {
                // Récupérer le véhicule à archiver
                Vehicule vehicule = Modele.Connexion.MonModel.Vehicules.FirstOrDefault(v => v.Idvehicule == idVehicule);

                if (vehicule == null)
                {
                    return false; // Véhicule non trouvé
                }

                // Vérifier s'il existe des leçons futures pour ce véhicule
                DateTime dateDemande = DateTime.Now; // Date actuelle comme date de demande de suppression
                bool leconsFuturesExistent = Modele.Connexion.MonModel.Conduires
                    .Any(c => c.Idvehicule == idVehicule && c.Heuredebut >= dateDemande);

                if (leconsFuturesExistent)
                {
                    // Afficher un message indiquant qu'il y a des leçons futures
                    MessageBox.Show("Impossible d'archiver ce véhicule : des leçons futures sont prévues.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Mettre à jour la colonne Archivé
                vehicule.Archiver = true;

                // Sauvegarder les modifications dans la base de données
                Modele.Connexion.MonModel.SaveChanges();

                return true; // Archivage réussi
            }
            catch (Exception ex)
            {
                // Afficher l'erreur dans la console ou un log
                Console.WriteLine($"Erreur lors de l'archivage du véhicule : {ex.Message}");
                MessageBox.Show($"Erreur lors de l'archivage du véhicule : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false; // Retourne false en cas d'erreur
            }
        }

        public static bool DesarchiverVehicule(int idVehicule)
        {
            try
            {
                // Récupérer le véhicule à désarchiver
                Vehicule vehicule = Modele.Connexion.MonModel.Vehicules.FirstOrDefault(v => v.Idvehicule == idVehicule);

                if (vehicule == null)
                {
                    return false; // Véhicule non trouvé
                }

                // Mettre à jour la colonne Archiver
                vehicule.Archiver = false;

                // Sauvegarder les modifications dans la base de données
                Modele.Connexion.MonModel.SaveChanges();

                return true; // Désarchivage réussi
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du désarchivage du véhicule : {ex.Message}");
                MessageBox.Show($"Erreur lors du désarchivage du véhicule : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}

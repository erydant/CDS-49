using AP3_AppliC.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AP3_AppliC.Modele
{
    public static class ModeleFacture
    {
        /// <summary>
        /// Classe représentant une ligne de détail dans le bilan financier
        /// </summary>
        public class LigneFacture
        {
            public string Libelle { get; set; }
            public string Description { get; set; }
            public int Quantite { get; set; }
            public decimal PrixUnitaire { get; set; }
            public decimal? PrixTotalFixe { get; set; }  // Pour les forfaits fixes
            public decimal PrixTotal => PrixTotalFixe ?? (Quantite * PrixUnitaire);
            public DateOnly? DateSouscription { get; set; }
        }

        /// <summary>
        /// Classe représentant le bilan financier complet d'un élève
        /// </summary>
        public class BilanFinancier
        {
            public Eleve Eleve { get; set; }
            public List<LigneFacture> Forfaits { get; set; } = new List<LigneFacture>();
            public List<LigneFacture> HeuresSupplementaires { get; set; } = new List<LigneFacture>();
            public List<LigneFacture> AutresFrais { get; set; } = new List<LigneFacture>();

            public decimal TotalForfaits => Forfaits.Sum(f => f.PrixTotal);
            public decimal TotalHeuresSupplementaires => HeuresSupplementaires.Sum(h => h.PrixTotal);
            public decimal TotalAutresFrais => AutresFrais.Sum(a => a.PrixTotal);
            public decimal MontantTotal => TotalForfaits + TotalHeuresSupplementaires + TotalAutresFrais;

            public int TotalHeuresRealisees { get; set; }
            public int TotalHeuresIncluses { get; set; }
            public bool EstForfaitPerfectionnement { get; set; }
            public int HeuresSupplementairesEffectuees => EstForfaitPerfectionnement ? 0 : Math.Max(0, TotalHeuresRealisees - TotalHeuresIncluses);
        }

        /// <summary>
        /// Calcule le bilan financier complet d'un élève
        /// </summary>
        /// <param name="idEleve">ID de l'élève</param>
        /// <returns>Le bilan financier ou null si l'élève n'existe pas</returns>
        public static BilanFinancier CalculerBilanFinancier(int idEleve)
        {
            try
            {
                using (var context = new Ap3JjjContext())
                {
                    var eleve = context.Eleves
                        .Include(e => e.Inscrires)
                            .ThenInclude(i => i.IdforfaitNavigation)
                        .Include(e => e.Conduires)
                        .Include(e => e.Resultats)
                        .FirstOrDefault(e => e.Ideleve == idEleve);

                    if (eleve == null)
                        return null;

                    var bilan = new BilanFinancier
                    {
                        Eleve = eleve,
                        EstForfaitPerfectionnement = false
                    };

                    // Tri des inscriptions par date
                    var inscriptionsTriees = eleve.Inscrires
                        .OrderBy(i => i.Dateinscription)
                        .ToList();

                    // Tri des heures de conduite par date
                    var heuresConduiteTriees = eleve.Conduires
                        .OrderBy(c => c.Heuredebut)
                        .ToList();

                    bilan.TotalHeuresRealisees = heuresConduiteTriees.Count;

                    // Calculer les forfaits et heures incluses
                    int totalHeuresIncluses = 0;
                    bool aPerfectionnement = false;
                    decimal prixHorairePerfectionnement = 45;

                    foreach (var inscription in inscriptionsTriees)
                    {
                        var forfait = inscription.IdforfaitNavigation;
                        if (forfait == null) continue;

                        // Vérifier si c'est un forfait de perfectionnement (heures illimitées)
                        bool estPerfectionnement = forfait.Libelleforfait.Contains("perfectionnement",
                            StringComparison.OrdinalIgnoreCase) ||
                            forfait.Libelleforfait.Contains("perfectionement",
                            StringComparison.OrdinalIgnoreCase);

                        if (estPerfectionnement)
                        {
                            aPerfectionnement = true;
                            bilan.EstForfaitPerfectionnement = true;
                            prixHorairePerfectionnement = forfait.Prixhoraire ?? 65;

                            // Ajouter une ligne pour le forfait perfectionnement avec les heures réalisées
                            bilan.Forfaits.Add(new LigneFacture
                            {
                                Libelle = forfait.Libelleforfait,
                                Description = $"{forfait.Descriptionforfait} - Heures de conduite facturées",
                                Quantite = bilan.TotalHeuresRealisees,
                                PrixUnitaire = prixHorairePerfectionnement,
                                DateSouscription = inscription.Dateinscription
                            });
                        }
                        else
                        {
                            // Ajouter le forfait normal avec la quantité = nombre d'heures
                            int nbHeures = (int)(forfait.Nbheures ?? 0);
                            decimal prixForfait = forfait.Prixforfait ?? 0;

                            bilan.Forfaits.Add(new LigneFacture
                            {
                                Libelle = forfait.Libelleforfait,
                                Description = forfait.Descriptionforfait,
                                Quantite = nbHeures,     // Nombre d'heures du forfait
                                PrixUnitaire = 0,         // Prix unitaire à 0
                                PrixTotalFixe = prixForfait,  // Prix total du forfait
                                DateSouscription = inscription.Dateinscription
                            });

                            // Compter les heures incluses
                            totalHeuresIncluses += nbHeures;
                        }
                    }

                    bilan.TotalHeuresIncluses = totalHeuresIncluses;

                    // Calculer les heures supplémentaires facturées (uniquement si pas de forfait perfectionnement)
                    if (!aPerfectionnement && bilan.TotalHeuresRealisees > bilan.TotalHeuresIncluses)
                    {
                        int heuresSupplementaires = bilan.TotalHeuresRealisees - bilan.TotalHeuresIncluses;

                        // Trouver le prix horaire du dernier forfait souscrit
                        var dernierForfait = inscriptionsTriees.LastOrDefault()?.IdforfaitNavigation;
                        decimal prixHoraire = dernierForfait?.Prixhoraire ?? 65; // Prix par défaut si pas de forfait

                        bilan.HeuresSupplementaires.Add(new LigneFacture
                        {
                            Libelle = "Heures de conduite supplémentaires",
                            Description = $"Heures effectuées au-delà des forfaits souscrits ({heuresSupplementaires}h × {prixHoraire:F2}€)",
                            Quantite = heuresSupplementaires,
                            PrixUnitaire = prixHoraire
                        });
                    }

                    // Note: Les frais d'examens ne sont pas suivis dans la structure actuelle de la base de données
                    // La table Resultat contient uniquement des scores de tests mais pas d'informations sur les épreuves officielles

                    return bilan;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du calcul du bilan financier : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// Récupère un résumé financier simple pour affichage dans une liste
        /// </summary>
        /// <param name="idEleve">ID de l'élève</param>
        /// <returns>Tuple (Total Payé, Heures Réalisées, Heures Incluses)</returns>
        public static (decimal totalPaye, int heuresRealisees, int heuresIncluses) GetResumé(int idEleve)
        {
            var bilan = CalculerBilanFinancier(idEleve);
            if (bilan == null)
                return (0, 0, 0);

            return (bilan.MontantTotal, bilan.TotalHeuresRealisees, bilan.TotalHeuresIncluses);
        }
    }
}

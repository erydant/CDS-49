<?php

namespace models;

use PDO;
use models\base\SQL;
use models\InscrireModel;
use utils\SessionHelpers;

/**
 * Champs:
 * - ideleve (int, PK)
 * - idvehicule (int, PK)
 * - idmoniteur (int, PK)
 * - heuredebut (datetime)
 * - lieurdv (varchar)
 */
class ConduireModel extends SQL
{
    public function __construct()
    {
        parent::__construct('conduire', 'ideleve');
    }

    /**
     * Retourne les leçons de conduite pour un élève spécifique.
     * Au format: 
     * [
     *  planning => [{start: "2023-10-01 10:00", end: "2023-10-01 11:00", title: "Leçon de conduite"}],
     *  nbLeconsRestantes => 5,
     *  prochainRdv => "2023-10-05 14:00"
     * ]
     */
    public function getLessonsByEleve(): array
    {
        $idEleve = SessionHelpers::getConnected()['ideleve'] ?? null;
        $stmt = $this->getPdo()->prepare("
                SELECT c.*,m.prenommoniteur, m.nommoniteur
                FROM conduire c
                LEFT JOIN moniteur m ON c.idmoniteur = m.idmoniteur
                WHERE c.ideleve = :ideleve
                ORDER BY c.heuredebut DESC
                ");
        $stmt->execute([':ideleve' => $idEleve]);
        $lessons = $stmt->fetchAll(\PDO::FETCH_OBJ);

        $planning = [];
        foreach ($lessons as $lesson)
            {
                $planning[] = [
                    'start' => $lesson->heuredebut,
                    'end' => date('Y-m-d H:i', strtotime($lesson->heuredebut) + 3600),
                    'title' => "Leçon de conduite",
                    'moniteur' => $lesson->prenommoniteur . ' ' . $lesson->nommoniteur,
                    'lieu' => $lesson->lieurdv
                ];
            }

        // Le prochain rendez-vous est le plus proche dans le futur par rapport à la date actuelle
        $prochainRdv = null;
        $stmt = $this->getPdo()->prepare("SELECT heuredebut FROM conduire WHERE ideleve = :ideleve AND heuredebut > NOW() ORDER BY heuredebut ASC LIMIT 1");
        $stmt->execute([':ideleve' => $idEleve]);
        $nextLesson = $stmt->fetch(\PDO::FETCH_OBJ);
        if ($nextLesson) {
            $prochainRdv = $nextLesson->heuredebut;
        }

        // On récupère le forfait de l'élève pour savoir combien de leçons il lui reste
        $inscrireModel = new InscrireModel();
        $forfaitEleve = $inscrireModel->getForfaitEleveConnecte();

        $nbLeconsRestantes = 0;
        $nbHeuresEffectuees = count($lessons);
        if ($forfaitEleve) {
            // On suppose que le forfait contient un nombre de leçons
            $nbLeconsRestantes = $forfaitEleve->nbheures - count($lessons);
        }

        // Créer la structure de retour (planning, nbLeconsRestantes, nbHeuresEffectuees, prochainRdv)
        return [
            'planning' => $planning,
            'nbLeconsRestantes' => $nbLeconsRestantes,
            'nbHeuresEffectuees' => $nbHeuresEffectuees,
            'prochainRdv' => $prochainRdv
        ];
    }

    /**
     * Récupère les 3 prochains cours de conduite d'un élève par son token.
     * @param string $token Le token de l'élève.
     * @return array|null Les 3 prochains cours ou null si le token est invalide.
     */
    public function getNextLessonsByToken(string $token): ?array
    {
        // Récupération de l'ideleve associé au token
        $stmtToken = $this->getPdo()->prepare("SELECT ideleve FROM token WHERE token = :token");
        $stmtToken->bindParam(':token', $token, \PDO::PARAM_STR);
        $stmtToken->execute();

        $ideleve = $stmtToken->fetchColumn(); 

        // Si aucun ideleve n'est trouvé, le token est invalide ou expiré
        if (!$ideleve) {
            return null;
        }

        // Récupération des 3 prochains cours avec les détails du véhicule
        $stmt = $this->getPdo()->prepare("
            SELECT 
                c.heuredebut,
                c.lieurdv,
                v.designation AS voiture,
                v.immatriculation,
                v.manuel,
                m.prenommoniteur,
                m.nommoniteur
            FROM conduire c
            LEFT JOIN vehicule v ON c.idvehicule = v.idvehicule
            LEFT JOIN moniteur m ON c.idmoniteur = m.idmoniteur
            WHERE c.ideleve = :ideleve 
            AND c.heuredebut > NOW()
            ORDER BY c.heuredebut ASC
            LIMIT 3
        ");
        
        $stmt->bindParam(':ideleve', $ideleve, \PDO::PARAM_INT);
        $stmt->execute();
        
        $lessons = $stmt->fetchAll(\PDO::FETCH_ASSOC);

        // Formater les résultats pour l'API
        $formattedLessons = [];
        foreach ($lessons as $lesson) {
            $formattedLessons[] = [
                'heuredebut' => $lesson['heuredebut'],
                'lieurdv' => $lesson['lieurdv'],
                'voiture' => [
                    'designation' => $lesson['voiture'],
                    'immatriculation' => $lesson['immatriculation'],
                    'manuel' => (bool)$lesson['manuel']
                ],
                'moniteur' => [
                    'prenom' => $lesson['prenommoniteur'],
                    'nom' => $lesson['nommoniteur']
                ]
            ];
        }

        return $formattedLessons;
    }
}

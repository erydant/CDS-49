<?php

namespace models;

use models\base\SQL;

/**
 * Champs:
 * - idresultat (int, PK)
 * - ideleve (int)
 * - dateresultat (datetime)
 * - score (bigint)
 * - nbquestions (bigint)
 */
class ResultatModel extends SQL
{
    public function __construct()
    {
        parent::__construct('resultat', 'idresultat');
    }

    /**
     * Sauvegarde le score d'un élève par son ID.
     * @param int $idEleve L'ID de l'élève.
     */
    public function saveScoreById(int $idEleve, int $score, int $nbquestions): bool
    {
        // Préparer la requête pour insérer le score
        $query = "INSERT INTO resultat (ideleve, dateresultat, score, nbquestions) VALUES (:ideleve, NOW(), :score, :nbquestions)";
        $stmt = $this->getPdo()->prepare($query);

        return $stmt->execute([
            ':ideleve' => $idEleve,
            ':score' => $score,
            ':nbquestions' => $nbquestions
        ]);
    }

    /**
     * Sauvegarde du score par un token d'élève.
     */
    public function saveScoreByToken(string $token, int $score, int $nbquestions): bool
    {
        // Récupération de l'élève par son token
        $eleveModel = new EleveModel();
        $eleve = $eleveModel->getByToken($token);

        if (!$eleve) {
            return false; // Si l'élève n'existe pas, retourner false
        }

        // Préparer la requête pour insérer le score
        $query = "INSERT INTO resultat (ideleve, dateresultat, score, nbquestions) VALUES (:ideleve, NOW(), :score, :nbquestions)";
        $stmt = $this->getPdo()->prepare($query);

        return $stmt->execute([
            ':ideleve' => $eleve['ideleve'],
            ':score' => $score,
            ':nbquestions' => $nbquestions
        ]);
    }

    public function getResultsByEleve(int $idEleve, int $page = 1, int $limit = 10): array
    {
        // Calculer l'offset pour la pagination
        $offset = ($page - 1) * $limit;

        // Compter le nombre total de résultats pour cet élève
        $countStmt = $this->getPdo()->prepare("SELECT COUNT(*) as total FROM resultat WHERE ideleve = :ideleve");
        $countStmt->execute([':ideleve' => $idEleve]);
        $total = $countStmt->fetch(\PDO::FETCH_ASSOC)['total'];
        $totalPages = ceil($total / $limit);

        // Récupérer les résultats avec limite et offset
        $stmt = $this->getPdo()->prepare("
            SELECT dateresultat, score, nbquestions 
            FROM resultat 
            WHERE ideleve = :ideleve 
            ORDER BY dateresultat DESC
            LIMIT :limit OFFSET :offset
        ");

        // bindValue avec type PDO pour LIMIT et OFFSET
        $stmt->bindValue(':ideleve', $idEleve, \PDO::PARAM_INT);
        $stmt->bindValue(':limit', $limit, \PDO::PARAM_INT);
        $stmt->bindValue(':offset', $offset, \PDO::PARAM_INT);
        $stmt->execute();

        $results = $stmt->fetchAll(\PDO::FETCH_ASSOC);

        return [
            'results' => $results,
            'totalPages' => $totalPages,
            'currentPage' => $page
        ];
    }

    /**
     * Récupère les résultats d'un élève par son token avec filtres de date [pour le flutter].
     */
    public function getResultsByToken(string $token, int $page, int $limit, string $orderBy, ?string $dateDebut, ?string $dateFin): ?array
    {
        // Récupération de l'ideleve associé au token.
        $stmtToken = $this->getPdo()->prepare("SELECT ideleve FROM token WHERE token = :token");
        $stmtToken->bindParam(':token', $token, \PDO::PARAM_STR);
        $stmtToken->execute();

        $ideleve = $stmtToken->fetchColumn(); 

        // Si 0 ideleve n'est trouvé, le token invalide ou expiré
        if (!$ideleve) {
            return null;
        }
        
        // Pagination
        $offset = ($page - 1) * $limit;

        // Filtres
        $whereClause = "WHERE ideleve = :ideleve";
        $params = [':ideleve' => $ideleve, ':limit' => $limit, ':offset' => $offset];
        
        // Ajout des filtres de date si fournis
        if ($dateDebut && $dateFin) {
            $whereClause .= " AND dateresultat BETWEEN :dateDebut AND :dateFin";
            $params[':dateDebut'] = $dateDebut . ' 00:00:00';
            $params[':dateFin'] = $dateFin . ' 23:59:59';
        }

        // Tri par date ou score
        $orderByColumn = ($orderBy === 'date') ? 'dateresultat' : 'score';
        
        
        // Nb de pages totales
        $stmtCount = $this->getPdo()->prepare("SELECT COUNT(*) FROM resultat {$whereClause}");
        
        // Bind des paramètres nécessaires pour le COUNT
        foreach ($params as $key => $value) {
            if (!in_array($key, [':limit', ':offset'])) {
                $stmtCount->bindValue($key, $value);
            }
        }
        $stmtCount->execute();
        $totalResults = (int)$stmtCount->fetchColumn();


        // 3. Résultats avec pagination
        $sql = "SELECT * FROM resultat 
                {$whereClause} 
                ORDER BY {$orderByColumn} DESC
                LIMIT :limit OFFSET :offset"; 
                
        $stmt = $this->getPdo()->prepare($sql);
        
        // Bind de tous les paramètres
        foreach ($params as $key => $value) {
            if ($key === ':limit' || $key === ':offset') {
                $stmt->bindValue($key, $value, \PDO::PARAM_INT);
            } else {
                $stmt->bindValue($key, $value);
            }
        }

        $stmt->execute();
        $results = $stmt->fetchAll(\PDO::FETCH_ASSOC);

        
        // Réponse finale avec pagination
        $totalPages = ceil($totalResults / $limit);

        return [
            'results' => $results,
            'totalPages' => $totalPages,
            'currentPage' => $page,
            'totalResults' => $totalResults
        ];
    }
}

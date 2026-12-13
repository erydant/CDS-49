<?php

namespace models;

use models\base\SQL;

/**
 * Champs:
 * - idquestion (int, PK)
 * - libellequestion (varchar)
 * - imagequestion (varchar)
 */
class QuestionModel extends SQL
{
    public function __construct()
    {
        parent::__construct('question', 'idquestion');
    }

    /**
     * Retourne N questions aléatoires.
     */
    public function getRandomQuestions(int $count = 10): array
    {
        $stmt = $this->getPdo()->prepare("SELECT * FROM question ORDER BY RAND() LIMIT :count");
        $stmt->bindValue(':count', $count, \PDO::PARAM_INT);
        $stmt->execute();
        return $stmt->fetchAll(\PDO::FETCH_OBJ);
    }

    /**
 * Retourne N questions aléatoires pour une liste de thèmes donnés.
 *
 * @param array<int> $themeIds Tableau des identifiants des thèmes
 * @param int $limit Nombre maximal de questions à retourner
 * @return array
 */
public function getRandomQuestionsByThemes(array $themeIds, int $limit): array
{
    // tableau ID pas vide (juste au cas où)
    if (empty($themeIds)) {
        return [];
    }
    
    // Prep marque substitutive (ex: ?, ?, ?)
    $placeholders = implode(', ', array_fill(0, count($themeIds), '?'));

    $sql = "
        SELECT * FROM question 
        WHERE theme_id IN ($placeholders) 
        ORDER BY RAND() 
        LIMIT ?
    ";

    $stmt = $this->getPdo()->prepare($sql);

    // Binding
    $i = 1;
    foreach ($themeIds as $id) {
        $stmt->bindValue($i, $id, \PDO::PARAM_INT);
        $i++;
    }
    
    // Bind le nb de questions
    $stmt->bindValue($i, $limit, \PDO::PARAM_INT);
    
    // Boom on envoit
    $stmt->execute();
    return $stmt->fetchAll(\PDO::FETCH_OBJ);
}
}

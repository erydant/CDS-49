<?php

namespace models;

use models\base\SQL;

/**
 * ThemeModel - Gère les thèmes/catégories de questions
 * Champs:
 * - idtheme (int, PK)
 * - libelletheme (varchar)
 */
class ThemeModel extends SQL
{
    public function __construct()
    {
        parent::__construct('theme', 'idtheme');
    }

    /**
     * Récupère tous les thèmes disponibles
     * @return array|null
     */
    public function getAllThemes(): array|null
    {
        return $this->getAll();
    }
}

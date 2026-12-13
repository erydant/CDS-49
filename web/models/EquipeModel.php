<?php

namespace models;

use models\base\SQL;
use utils\SessionHelpers;

/**
 * Champs:
 * - idmoniteur (int, PK)
 */
class EquipeModel extends SQL
{
    public function __construct()
    {
        parent::__construct('moniteur', 'idmoniteur');
    }

    public function getmoniteurs(): array
    {
        $stmt = $this->getPdo()->prepare("SELECT idmoniteur, nommoniteur, prenommoniteur, PhotoProfilUrl FROM moniteur");
        $stmt->execute();
        return $stmt->fetchAll(\PDO::FETCH_ASSOC);
    }

    public function getvoitures(): array
    {
        $stmt = $this->getPdo()->prepare("SELECT idvehicule, designation, photoUrl FROM vehicule");
        $stmt->execute();
        return $stmt->fetchAll(\PDO::FETCH_ASSOC);
    }
}
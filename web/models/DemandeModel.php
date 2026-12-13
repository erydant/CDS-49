<?php

namespace models;

use models\base\SQL;

class DemandeModel extends SQL
{
    public function __construct()
    {
        parent::__construct('demande', 'iddemande');
    }

    public function createDemande($idEleve, $commentaire, $idType)
    {
        $sql = "INSERT INTO demander (idtypedemande, ideleve, datecreationdemande, commentaire, etatdemande)
                VALUES (:idtypedemande, :ideleve, NOW(), :commentaire, 0)";

        $stmt = $this->getpdo()->prepare($sql);
        $stmt->execute([
            ':idtypedemande' => $idType,
            ':ideleve' => $idEleve,
            ':commentaire' => $commentaire
        ]);

        return $this->getpdo()->lastInsertId();
    }

}

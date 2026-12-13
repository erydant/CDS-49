<?php

namespace models;

use models\base\SQL;

class TypeDemandeModel extends SQL
{
    public function __construct()
    {
        parent::__construct('typedemande', 'idtypedemande');
    }

    public function getAllTypes()
    {
        $sql = "SELECT * FROM typeDemande ORDER BY nomtypedemande";
        $stmt = $this->getpdo()->query($sql);
        return $stmt->fetchAll();
    }
}

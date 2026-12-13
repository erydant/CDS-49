<?php

namespace models;

use models\base\SQL;
use utils\SessionHelpers;

/**
 * Champs:
 * - idAdmin (int, PK)
 * - login
 * - mdp
 */
class AdminModel extends SQL
{
    public function __construct()
    {
        parent::__construct('admin', 'id_admin');
    }

    /**
     * Récupère les informations de l'élève connecté.
     * Si l'utilisateur n'est pas connecté, retourne null.
     * @return array|null
     */

    public function getByLogin(string $login): ?array
    {
        $query = "SELECT * FROM admin WHERE login = :login LIMIT 1";
        $stmt = $this->getPdo()->prepare($query);
        $stmt->execute([':login' => $login]);
        $admin = $stmt->fetch();

        return $admin ?: null;
    }

    public function connexion(string $login, string $motDePasse, string $token = ""): ?array
    {
        $admin = $this->getByLogin($login);

        if ($admin && password_verify($motDePasse, $admin['mdp']))
        {
            SessionHelpers::login($admin);

            // Gestion éventuelle du token
            if ($token)
            {
                $query = "INSERT INTO token (id_admin, token, date_creation) VALUES (:id_admin, :token, NOW())";
                $stmt = $this->getPdo()->prepare($query);
                $stmt->execute([
                    ':ideleve' => $admin['id_admin'],
                    ':token' => $token
                ]);
            }
            return $admin;
        }
    }
}
?>
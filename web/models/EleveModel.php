<?php

namespace models;

use DateTime;
use models\base\SQL;
use utils\EmailUtils;
use utils\SessionHelpers;

/**
 * Champs:
 * - ideleve (int, PK)
 * - nomeleve (varchar)
 * - prenomeleve (varchar)
 * - emaileleve (varchar)
 * - motpasseeleve (varchar)
 * - datenaissanceeleve (date)
 * - teleleve (varchar)
 */
class EleveModel extends SQL
{
    public function __construct()
    {
        parent::__construct('eleve', 'ideleve');
    }

    /**
     * Récupère les informations de l'élève connecté.
     * Si l'utilisateur n'est pas connecté, retourne null.
     * @return array|null
     */

    public function getByEmail(string $email): ?array
    {
        $query = "SELECT * FROM eleve WHERE emaileleve = :email LIMIT 1";
        $stmt = $this->getPdo()->prepare($query);
        $stmt->execute([':email' => $email]);
        $eleve = $stmt->fetch();

        return $eleve ?: null;
    }

    public function getMe()
    {
        // Récupérer l'élève connecté
        if (!SessionHelpers::isLogin()) {
            return null; // Si l'utilisateur n'est pas connecté, retourner null
        }

        $eleve = SessionHelpers::getConnected();
        $ideleve = $eleve["ideleve"];

        // Préparer la requête pour récupérer les informations de l'élève
        $query = "SELECT * FROM eleve WHERE ideleve = :ideleve LIMIT 1";
        $stmt = $this->getPdo()->prepare($query);
        $stmt->execute([':ideleve' => $ideleve]);

        return $stmt->fetch();
    }

    public function creer_eleve(string $nom, string $prenom, string $email, string $motDePasse, string $dateNaissance, string $telEleve = ''): array|string
    {
        // Re-vérifications
        if (!filter_var($email, FILTER_VALIDATE_EMAIL)) {
            return 'Email invalide';
        }

        if ($this->getByEmail($email)) {
            return 'Cet email est déjà utilisé';
        }
        
        // Hash, mais je pense que ça devrait être en variable d'environnement
        $pepper = "umamusume";
        $Passwordhasher = password_hash($motDePasse . $pepper, PASSWORD_DEFAULT);

        // Preparation SQL
        $pdo = $this->getPdo();

        $query = "INSERT INTO eleve (nomeleve, prenomeleve, emaileleve, motpasseeleve, datenaissanceeleve, teleleve) 
                VALUES (:nom, :prenom, :email, :motDePasse, :dateNaissance, :teleleve)";
        $stmt = $pdo->prepare($query);
        $params = [
            ':nom' => $nom,
            ':prenom' => $prenom,
            ':email' => $email,
            ':motDePasse' => $Passwordhasher,
            ':dateNaissance' => $dateNaissance,
            ":teleleve" => $telEleve
        ];

        // Exécuter la requête
        if ($stmt->execute($params))
        {
            // 4. Récupérer l'utilisateur nouvellement créé
            $eleve = $this->getByEmail($email);

            // Retirer la tentative de SessionHelpers::login ici, car le modèle ne devrait pas gérer la session HTTP.
            // Cela devrait être fait dans le contrôleur ou un service d'authentification.
            
            return $eleve ?? false; // Retourne l'élève ou false si la récupération échoue
        }
        else
        {
            // En cas d'erreur lors de l'insertion BDD
            return false;
        }
    }

    /**
     * Méthode pour vérifier si un élève existe avec l'email et le mot de passe donnés.
     *
     * @param string $email
     * @param string $motDePasse
     * @param string $token (optionnel) Token à générer et sauvegarder dans la base de données (pour utilisattion via mobile)
     * @return array
     */
    public function connexion(string $email, string $motDePasse, string $pepper = "", string $token = ""): ?array
    {
        $eleve = $this->getByEmail($email);

        // Vérifier que l'élève existe, que le mot de passe est correct ET que le compte n'est pas archivé
        if ($eleve && password_verify($motDePasse . $pepper, $eleve['motpasseeleve']))
        {
            // Vérifier si le compte est archivé
            if (!empty($eleve['is_archive']) && $eleve['is_archive'] == 1)
            {
                SessionHelpers::logout();
                return ['error' => 'archived', 'message' => 'Ce compte a été archivé et n\'est plus accessible.'];
            }

            SessionHelpers::login($eleve);

            // Gestion éventuelle du token
            if ($token)
            {
                $query = "INSERT INTO token (ideleve, token, date_creation) VALUES (:ideleve, :token, NOW())";
                $stmt = $this->getPdo()->prepare($query);
                $stmt->execute([
                    ':ideleve' => $eleve['ideleve'],
                    ':token' => $token
                ]);
            }

            return $eleve;
        }

        SessionHelpers::logout();
        return null;
    }

    public function firstconnexion(int $id, bool $first): bool
    {
        $pdo = $this->getPdo();
        $query = "UPDATE eleve SET firstConnection = :first WHERE ideleve=:id";
        $stmt = $pdo->prepare($query);
        $params=([
            ':first'=>(int)$first,
            ':id'=>$id
        ]);
        $stmt->execute($params);
        return true;
    }

    /**
     * Méthode pour mettre à jour les informations d'un élève.
     * @param int $ideleve
     * @param string $nom
     * @param string $prenom
     * @param string $email
     * @param string $motDePasse (optionnel) Mot de passe à mettre à jour, si fourni.
     * @param string $telEleve
     * @return bool
     */
    public function update(string $ideleve, string $nom, string $prenom, string $email, string $datenaissanceeleve, string $telEleve, ?string $motDePasse = null): bool
    {
        $pdo = $this->getPdo();

        // Vérifier si l'email existe déjà pour un autre élève
        $query = "SELECT * FROM eleve WHERE emaileleve = :email AND ideleve != :ideleve LIMIT 1";
        $stmt = $pdo->prepare($query);
        $stmt->execute([':email' => $email, ':ideleve' => $ideleve]);
        $existingEleve = $stmt->fetch();

        if ($existingEleve) {
            // L'email existe déjà pour un autre élève, retourner false
            return false;
        }

        // Préparer la requête de mise à jour
        $query = "UPDATE eleve SET nomeleve = :nom, prenomeleve = :prenom, emaileleve = :email, datenaissanceeleve = :datenaissanceeleve, teleleve = :tel";

        if ($motDePasse !== null) {
            $query .= ", motpasseeleve = :motDePasse"; // Ajouter le mot de passe uniquement s'il est fourni
        }

        $query .= " WHERE ideleve = :ideleve";

        $params = [
            ':nom' => $nom,
            ':prenom' => $prenom,
            ':email' => $email,
            ':datenaissanceeleve' => $datenaissanceeleve,
            ':ideleve' => $ideleve,
            ":tel"=> $telEleve
        ];

        if ($motDePasse !== null) {
            $params[':motDePasse'] = $motDePasse; // Ajouter le mot de passe aux paramètres si fourni
        }

        // Exécuter la requête
        $stmt = $pdo->prepare($query);

        $result = $stmt->execute($params);

        if ($result) {
            // Mettre à jour les informations de l'élève dans la session
            SessionHelpers::login([
                'ideleve' => $ideleve,
                'nomeleve' => $nom,
                'prenomeleve' => $prenom,
                'emaileleve' => $email,
                'datenaissanceeleve' => $datenaissanceeleve,
                'tel' => $telEleve
            ]);

            return true;
        } else {
            // En cas d'erreur lors de la mise à jour, retourner false
            return false;
        }
    }
    public function createToken(string $token, int $id, DateTime $heureCreation)
    {
        $pdo = $this->getPdo();
        $query = "INSERT INTO token (token, ideleve, date_creation) VALUES (:token,:id,:date)";
        $stmt = $pdo->prepare($query);
        $params = 
        [
            ':token' => $token,
            ':id' => $id,
            ':date' => $heureCreation->format('Y-m-d H:i:s') 
        ];
        $stmt->execute($params);
    }

    public function getByToken(string $token)
    {
        // Récupérer l'ID de l'élève à partir du token
        $query = "SELECT token, eleve.ideleve, nomeleve, prenomeleve, emaileleve, datenaissanceeleve, teleleve, date_creation FROM token JOIN eleve ON eleve.ideleve = token.ideleve WHERE token = :token LIMIT 1";
        $stmt = $this->getPdo()->prepare($query);
        $stmt->execute([':token' => $token]);
        $result = $stmt->fetch();

        if (!$result) {
            return null; // Si le token n'est pas valide, retourner null
        }

        // Récupérer les informations de l'élève
        return $result;
    }

    public function updateByToken(string $token, string $motDePasse)
    {
        $query = "UPDATE eleve INNER JOIN token t on t.ideleve = eleve.ideleve SET eleve.motpasseeleve = :mdp WHERE t.token = :token";
        $stmt = $this->getPdo()->prepare($query);
        $stmt->execute([
            ':token' => $token,
            ':mdp' => $motDePasse
        ]);
        $result = $stmt->fetch();
        return $result;
    }
    
    public function deleteToken(string $token)
    {
        $query = "DELETE FROM token WHERE token=:token";
        $stmt = $this->getPdo()->prepare($query);
        $stmt->execute([
            ':token' => $token
        ]);
        $result = $stmt->fetch();
        return $result;

    }
    public function deleteMe(): bool
    {
        $pdo = $this->getPdo();

        if (!SessionHelpers::isLogin()) {
            // Si l'utilisateur n'est pas connecté, retourner false
            return false;
        }

        $eleve = SessionHelpers::getConnected();
        $ideleve = $eleve->ideleve;

        // Préparer la requête de mise à jour pour anonymiser les données
        $query = "UPDATE eleve SET nomeleve = 'Anonyme', prenomeleve = 'Anonyme',
                    emaileleve = NULL, motpasseeleve = NULL, datenaissanceeleve = NULL , teleleve = 'Anonyme'
                    WHERE ideleve = :ideleve";

        $stmt = $pdo->prepare($query);
        $params = [':ideleve' => $ideleve];

        if ($stmt->execute($params)) {
            // Envoi d'un email de confirmation d'anonymisation
            EmailUtils::sendEmail(
                $eleve->emaileleve,
                "Confirmation de la suppression de votre compte",
                "confirmation_anonymisation_compte", // Modèle d'email à utiliser (présent dans views/emails)
                [
                    'nomeleve' => $eleve->nomeleve,
                    'prenomeleve' => $eleve->prenomeleve
                ]
            );

            // Détruire la session après anonymisation
            SessionHelpers::logout();
            return true;
        } else {
            // En cas d'erreur lors de l'anonymisation, retourner false
            return false;
        }
    }
}

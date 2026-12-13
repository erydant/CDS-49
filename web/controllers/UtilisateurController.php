<?php

namespace controllers;

use utils\Template;
use models\EleveModel;
use models\AdminModel;
use models\InscrireModel;
use utils\SessionHelpers;
use controllers\base\WebController;
use DateTime;
use models\ForfaitModel;

class UtilisateurController extends WebController
{
    private EleveModel $eleveModel;
    private AdminModel $adminModel;


    private ForfaitModel $forfaitModel;

    function __construct()
    {
        $this->eleveModel = new EleveModel();
        $this->adminModel = new AdminModel();
        $this->forfaitModel = new ForfaitModel();
    }

    private function validerMotDePasse(string $password): array
    {
        // Minimum 8 caractères
        if (strlen($password) < 8) {
            return [
                'valid' => false,
                'message' => 'Le mot de passe doit contenir au moins 8 caractères.'
            ];
        }

        // Au moins une majuscule
        if (!preg_match('/[A-Z]/', $password)) {
            return [
                'valid' => false,
                'message' => 'Le mot de passe doit contenir au moins une majuscule.'
            ];
        }

        // Au moins un caractère spécial
        if (!preg_match('/[!@#$%^&*(),.?":{}|<>]/', $password)) {
            return [
                'valid' => false,
                'message' => 'Le mot de passe doit contenir au moins un caractère spécial (!@#$%^&*...).'
            ];
        }

        return ['valid' => true, 'message' => ''];
    }

    private function validerDateNaissance(string $dateNaissance): array
    {
        try {
            $date = new DateTime($dateNaissance);
            $aujourdhui = new DateTime();
            
            // Vérifier que la date n'est pas dans le futur
            if ($date > $aujourdhui) {
                return [
                    'valid' => false,
                    'message' => 'La date de naissance ne peut pas être dans le futur.'
                ];
            }
            
            // Calculer l'âge
            $age = $aujourdhui->diff($date)->y;
            
            // Vérifier l'âge minimum (15 ans pour une auto-école par exemple)
            if ($age < 15) {
                return [
                    'valid' => false,
                    'message' => 'Vous devez avoir au moins 15 ans pour créer un compte.'
                ];
            }
            
            // Vérifier l'âge maximum (120 ans, pour éviter les erreurs de saisie)
            if ($age > 120) {
                return [
                    'valid' => false,
                    'message' => 'Date de naissance invalide.'
                ];
            }
            
            return ['valid' => true, 'message' => ''];
            
        } catch (Exception $e) {
            return [
                'valid' => false,
                'message' => 'Format de date invalide.'
            ];
        }
    }

    /**
     * Affiche le formulaire de création de compte et gère la soumission du formulaire.
     *
     * @return string
     */
    public function creerCompte(): string
    {
        // Si l'utilisateur est déjà connecté, redirige vers la page de compte.
        if (SessionHelpers::isLogin()) {
            $this->redirect('/mon-compte/');
        }
        // Si la requête est de type POST, traite la soumission du formulaire.
        if ($this->isPost()) {
            $nom = $_POST['nom'] ?? null;
            $prenom = $_POST['prenom'] ?? null;
            $email = $_POST['email'] ?? null;
            $password = $_POST['password'] ?? null;
            $confirmPassword = $_POST['confirm_password'] ?? null;
            $dateNaissance = $_POST['date_naissance'] ?? null;
            $telEleve = $_POST['tel'] ?? null;
            $pepper='umamusume';
            $passwordCrypted=password_hash($password . $pepper, PASSWORD_DEFAULT);
            if (empty($nom) || empty($prenom) || empty($email) || empty($password) || empty($confirmPassword) || empty($dateNaissance)) {
                SessionHelpers::setFlashMessage('error', 'Tous les champs sont requis.');
                $this->redirect('/creer-compte.html');
            }

            
            $validationDate = $this->validerDateNaissance($dateNaissance);
            if (!$validationDate['valid'])
            {
                SessionHelpers::setFlashMessage('error', $validationDate['message']);
                $this->redirect('/creer-compte.html');
            }

            // Validation de la sécurité du mot de passe
            $validationMdp = $this->validerMotDePasse($password);
            if (!$validationMdp['valid'])
            {
                SessionHelpers::setFlashMessage('error', $validationMdp['message']);
                $this->redirect('/creer-compte.html');
            }

            if ($password !== $confirmPassword) {
                SessionHelpers::setFlashMessage('error', 'Les mots de passe ne correspondent pas.');
            } else 
            {
                // Création de l'élève dans la base de données (en utilisant le modèle EleveModel).
                $success = $this->eleveModel->creer_eleve($nom, $prenom, $email, $passwordCrypted, $dateNaissance, $telEleve);

                if ($success)
                {
                    // Récupérer l'élève créé
                    $eleve = $this->eleveModel->getByEmail($email);

                    // Connecter automatiquement l'élève
                    SessionHelpers::login($eleve);

                    // Ajouter le forfait choisi s'il existe en session
                    if (isset($_SESSION['idforfait']))
                    {
                        $idForfait = $_SESSION['idforfait'];
                        unset($_SESSION['idforfait']); // nettoyer la session
                        $this->forfaitModel->inscrireForfaitPourEleve($eleve['ideleve'], $idForfait);
                    }

                    // Redirection vers le compte
                    $this->redirect('/mon-compte/');
                }
                else {
                    SessionHelpers::setFlashMessage('error', "L'adresse email est déjà utilisée ou une erreur est survenue.");
                }
            }
            $numero = preg_replace('/\D/', '', $telEleve);

            // Vérifie que le numéro fait exactement 10 chiffres et commence par 0
            if (preg_match('/^0[1-9][0-9]{8}$/', $numero))
            {
                echo "Numéro valide"; // Numéro valide
            }
            else
            {
                echo "Numéro invalide"; // Numéro invalide
            }
            // Vérifie que le numéro n'est pas composé d'un même chiffre répété
            if (preg_match('/^(\d)\1{9}$/', $numero))
            {
                return false; // Numéro avec chiffre répété 10 fois (ex: 0000000000)
            }
            else
            {
                echo "Aucun numéro de téléphone fourni.";
            }
            // Rediriger vers la page de création de compte pour afficher le message d'erreur ou si la création a échoué
            $this->redirect('/creer-compte.html');
        }

        return Template::render(
            "views/utilisateur/creer-compte.php",
            [
                'titre' => 'Créer un compte',
                'error' => SessionHelpers::getFlashMessage('error'),
                'success' => SessionHelpers::getFlashMessage('success')
            ]
        );
    }

    /**
     * Affiche le formulaire de connexion.
     *
     * @return string
     */
    public function connexionApi(): string
    {
        // Si l'utilisateur est déjà connecté, redirige vers la page de compte.
        if (SessionHelpers::isLogin()) {
            session_destroy();
            $this->redirect('/connexionApi.html');
        }

        // Si la requête est de type POST, traite la soumission du formulaire.
        if ($this->isPost()) {
            $login = $_POST['login'] ?? null;
            $password = $_POST['password'] ?? null;

                    // Validation de la sécurité du mot de passe
        

            if (empty($login) || empty($password)) {
                SessionHelpers::setFlashMessage('error', 'Tous les champs sont requis.');
                $this->redirect('/connexionApi.html');
            }


            // Vérification des identifiants de l'utilisateur (en utilisant le modèle EleveModel).
            $admin = $this->adminModel->getByLogin($login);

            if ($admin && password_verify($password, $admin['mdp'])) {
                SessionHelpers::login($admin);
                $this->redirect('/documentation-api.html');
            } else {
                SessionHelpers::setFlashMessage('error', 'Identifiants incorrects.');
                $this->redirect('/connexionApi.html');
            }
        }

        return Template::render("views/utilisateur/connexionApi.php", [
            'titre' => 'ConnexionApi',
            'error' => SessionHelpers::getFlashMessage('error'),
            'success' => SessionHelpers::getFlashMessage('success')
        ]);
    }

    public function connexion(): string
    {
       if (session_status() === PHP_SESSION_NONE) session_start();

        if (isset($_GET['idforfait'])) 
        {
            $idForfait = $_GET['idforfait'];

            if (SessionHelpers::isLogin())
            {
                $eleve = $eleve = SessionHelpers::getConnected();
                if ($eleve)
                {
                    $this->forfaitModel->inscrireForfaitPourEleve($eleve['ideleve'], $idForfait);
                }
                $this->redirect('/mon-compte/');
            }       
            else
            {
                $_SESSION['idforfait'] = $idForfait;
            }
}

        // Si l'utilisateur est déjà connecté sans forfait → redirection
        if (SessionHelpers::isLogin()) 
        {
            $this->redirect('/mon-compte/');
        }
        

        if (isset($_GET['idforfait']))
        {
            if (session_status() === PHP_SESSION_NONE) 
            {
                session_start();
            }
            $_SESSION['idforfait'] = $_GET['idforfait'];
        }

        // Si la requête est de type POST, traite la soumission du formulaire.
        if ($this->isPost())
        {
            $email = $_POST['email'] ?? null;
            $password = $_POST['password'] ?? null;
            $rememberMe = isset($_POST['remember_me']);


            if (empty($email) || empty($password))
            {
                SessionHelpers::setFlashMessage('error', 'Tous les champs sont requis.');
                $this->redirect('/connexion.html');
            }

            // Vérification des identifiants de l'utilisateur (en utilisant le modèle EleveModel).
            $pepper = 'umamusume';
            $eleve = $this->eleveModel->getByEmail($email);

            // Vérifier d'abord si le compte est archivé
            if ($eleve && !empty($eleve['is_archive']) && $eleve['is_archive'] == 1)
            {
                SessionHelpers::setFlashMessage('error', 'Ce compte a été archivé et n\'est plus accessible. Veuillez contacter l\'auto-école pour plus d\'informations.');
                $this->redirect('/connexion.html');
            }

            if ($eleve && password_verify($password . $pepper, $eleve['motpasseeleve']) && $eleve['firstConnection'] == 0)
            {
                SessionHelpers::login($eleve);

                // Gestion du cookie "Se souvenir de moi"
                if ($rememberMe) {
                    // Créer un token sécurisé
                    $token = bin2hex(random_bytes(32));
                    // Stocker le token dans un cookie pendant 30 jours
                    setcookie('remember_token', $token, time() + (30 * 24 * 60 * 60), '/', '', true, true);
                    setcookie('remember_user', $eleve['ideleve'], time() + (30 * 24 * 60 * 60), '/', '', true, true);
                }

                 // Si un forfait a été choisi avant la connexion
                if (isset($_SESSION['idforfait']))
                {
                    $idForfait = $_SESSION['idforfait'];
                    unset($_SESSION['idforfait']); // on supprime la session

                    // On enregistre automatiquement le forfait pour l'utilisateur connecté
                    $this->forfaitModel->inscrireForfaitPourEleve($eleve['ideleve'], $idForfait);
                }
                $this->redirect('/mon-compte/');
            }
            else if($eleve && password_verify($password . $pepper, $eleve['motpasseeleve']) && $eleve['firstConnection'] == 1)
            {
                $configs = include('configs.php');
                $token = bin2hex(random_bytes(16));
                $heureCreation = new DateTime();
                $this->eleveModel->createToken($token, $eleve['ideleve'], $heureCreation);

                $resetLink = $configs['URL_BASE'] . "reinitialiser-mot-de-passe.html?token=$token";

                $subject = "Modification de votre mot de passe";
                $message = "Bonjour,\n\nCeci est votre première connexion.\n\nCliquez sur ce lien pour modifier votre mot de passe : $resetLink\n\nCe lien expire dans 1 heure.\n\nCordialement,\nL'équipe CDS 49";

                try {
                    \utils\EmailUtils::sendEmail($email, $subject, $message);
                    SessionHelpers::setFlashMessage('success', 'Un email de modification a été envoyé.');
                }
                catch (\Exception $e)
                {
                    SessionHelpers::setFlashMessage('error', "Erreur lors de l'envoi de l'email: " . $e->getMessage());
                }
                $this->redirect('/connexion.html');
            }
            else
            {
                SessionHelpers::setFlashMessage('error', 'Identifiants incorrects.');
                $this->redirect('/connexion.html');
            }
        }

        return Template::render("views/utilisateur/connexion.php", [
            'titre' => 'Connexion',
            'error' => SessionHelpers::getFlashMessage('error'),
            'success' => SessionHelpers::getFlashMessage('success')
        ]);
    }

    /**
     * Affiche le formulaire de mot de passe oublié.
     *
     * @return string
     */
    public function motDePasseOublie(): string
{
    if ($this->isPost()) {
        $configs = include('configs.php');
        $email = filter_var($_POST['email'] ?? '', FILTER_VALIDATE_EMAIL);

        if (!$email) {
            SessionHelpers::setFlashMessage('error', 'Email invalide.');
            $this->redirect('/mot-de-passe-oublie.html');
        }

        $eleve = $this->eleveModel->getByEmail($email);

        if (!$eleve) {
            SessionHelpers::setFlashMessage('error', "Aucun compte trouvé pour cet email.");
            $this->redirect('/mot-de-passe-oublie.html');
        }

        $token = bin2hex(random_bytes(16));
        $heureCreation = new DateTime();
        $this->eleveModel->createToken($token, $eleve['ideleve'], $heureCreation);

        $resetLink = "http://192.168.106.49:9000/reinitialiser-mot-de-passe.html?token=$token";

        $subject = "Réinitialisation de votre mot de passe";
        $message = "Bonjour,\n\nVous avez demandé la réinitialisation de votre mot de passe.\n\nCliquez sur ce lien pour réinitialiser votre mot de passe : $resetLink\n\nCe lien expire dans 1 heure.\n\nSi vous n'avez pas demandé cette réinitialisation, ignorez cet email.\n\nCordialement,\nL'équipe CDS 49";

        try {
            \utils\EmailUtils::sendEmail($email, $subject, $message);
            SessionHelpers::setFlashMessage('success', 'Un email de réinitialisation a été envoyé.');
        } catch (\Exception $e) {
            SessionHelpers::setFlashMessage('error', "Erreur lors de l'envoi de l'email: " . $e->getMessage());
        }

    }

    return Template::render("views/utilisateur/mot-de-passe-oublie.php", [
        'titre' => 'Mot de passe oublié',
        'error' => SessionHelpers::getFlashMessage('error'),
        'success' => SessionHelpers::getFlashMessage('success')
    ]);

}
public function reinitialiserMotDePasse(): string
{
    $token = $_REQUEST['token'] ?? null;
    if (!$token) {
        die("Token manquant.");
    }

    $reset = $this->eleveModel->getByToken($token);
    $heureActuelle = new DateTime();
    $expiry = new DateTime($reset['date_creation']);
    $expiry->modify('+1 hour');

    if (!$reset || $heureActuelle > $expiry) 
    {
        die("Lien invalide ou expiré.");
    }

    if ($this->isPost()) 
    {
        $password = $_REQUEST['password'] ?? '';
        $passwordConfirm = $_REQUEST['confirm_password'] ?? '';

        if ($password !== $passwordConfirm)
        {
            SessionHelpers::setFlashMessage('error', 'Les mots de passe doivent correspondre');
            $this->redirect("/reinitialiser-mot-de-passe?token=$token");
        }

                // Validation de la sécurité du mot de passe
        $validationMdp = $this->validerMotDePasse($password);
        if (!$validationMdp['valid'])
        {
            SessionHelpers::setFlashMessage('error', $validationMdp['message']);
            $this->redirect("/reinitialiser-mot-de-passe.html?token=$token");
        }

        $pepper = 'umamusume';
        $passwordHash = password_hash($password . $pepper, PASSWORD_DEFAULT);

        $this->eleveModel->updateByToken($token, $passwordHash);

        $this->eleveModel->deleteToken($token);

        SessionHelpers::setFlashMessage('success', 'Mot de passe réinitialisé avec succès. Vous pouvez maintenant vous connecter.');
        $id=$reset['ideleve'];
        $this->eleveModel->firstconnexion($id,0);
        $this->redirect('/connexion.html');
    }

    return Template::render("views/utilisateur/reinitialiser-mot-de-passe.php", [
        'titre' => 'Réinitialiser le mot de passe',
        'error' => SessionHelpers::getFlashMessage('error'),
        'success' => SessionHelpers::getFlashMessage('success'),
        'token' => $token
    ]);
}
    

    /**
     * Code d'activation d'une offre.
     * Cette méthode permet à l'utilisateur d'activer l'offre choisi (passage de paramètre dans l'URL).
     */
    public function activerOffre(): string
    {
        $idForfait = $_GET['idforfait'] ?? null;

        $forfait = $this->forfaitModel->getById($idForfait);

        if (!$forfait) {
            $this->redirect('/forfaits.html');
        }

        return Template::render(
            "views/utilisateur/activer-offre.php",
            [
                'titre' => 'Activer une offre',
                'error' => SessionHelpers::getFlashMessage('error'),
                'success' => SessionHelpers::getFlashMessage('success')
            ]
        );
    }
}

<?php

use routes\base\Router;
use utils\SessionHelpers;

include("autoload.php"); // Pour les classes internes (controllers, utils, routes, etc.)
include("vendor/autoload.php"); // Pour les librairies externes. (PHPMailer, etc.)

// Set le fuseau horaire par défaut
date_default_timezone_set('Europe/Paris');

/*
 * Permet l'utilisation du serveur PHP interne et l'affichage des contenus static.
 */
if (php_sapi_name() == 'cli-server') {
    if (str_starts_with($_SERVER["REQUEST_URI"], '/public/')) {
        return false;
    }
}

class EntryPoint
{
    private Router $router;
    private SessionHelpers $sessionHelpers;

    function __construct()
    {
        $this->sessionHelpers = new SessionHelpers();

        // Vérifier le cookie "Se souvenir de moi"
        $this->checkRememberMeCookie();

        $this->router = new Router();
        $this->router->LoadRequestedPath();
    }

    private function checkRememberMeCookie()
    {
        // Si l'utilisateur n'est pas connecté et qu'un cookie existe
        if (!SessionHelpers::isLogin() && isset($_COOKIE['remember_user']) && isset($_COOKIE['remember_token'])) {
            $userId = $_COOKIE['remember_user'];

            // Récupérer l'utilisateur depuis la base de données
            require_once 'models/EleveModel.php';
            $eleveModel = new models\EleveModel();
            $eleve = $eleveModel->getById($userId);

            if ($eleve) {
                // Reconnecter automatiquement l'utilisateur
                SessionHelpers::login($eleve);
            }
        }
    }
}

new EntryPoint();

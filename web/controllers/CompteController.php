<?php

namespace controllers;

use utils\Template;
use models\EleveModel;
use models\InscrireModel;
use utils\SessionHelpers;
use controllers\base\WebController;
use models\ConduireModel;
use models\ResultatModel;
use models\DemandeModel;
use models\TypeDemandeModel;


class CompteController extends WebController
{
    private EleveModel $eleveModel;
    private InscrireModel $inscrireModel;
    private ConduireModel $conduireModel;
    private ResultatModel $resultatModel;
    private DemandeModel $demandeModel;
    private TypeDemandeModel $typeDemandeModel;

    public function __construct()
    {
        $this->eleveModel = new EleveModel();
        $this->inscrireModel = new InscrireModel();
        $this->conduireModel = new ConduireModel();
        $this->resultatModel = new ResultatModel();
        $this->demandeModel = new DemandeModel();
        $this->typeDemandeModel = new TypeDemandeModel();
    }

    /**
     * Affiche le compte utilisateur.
     *
     * @return string
     */
    public function monCompte(): string
    {
        $this->redirect('/mon-compte/planning.html');
    }

    public function demandeHeures()
{
    $types = $this->typeDemandeModel->getAllTypes();

    if ($this->isPost()) {

        $idType = $_POST['idtypedemande'] ?? null;
        $commentaire = $_POST['comm'] ?? null;

        if (empty($idType) || empty($commentaire)) {
            SessionHelpers::setFlashMessage('error', 'Merci de remplir tous les champs.');
            $this->redirect('/mon-compte/planning.html'); // ← redirection fantôme
        }

        $idEleve = SessionHelpers::getConnected()['ideleve'];

        // Enregistrer la demande
        $this->demandeModel->createDemande($idEleve, $commentaire, $idType);

        // Message flash vert
        SessionHelpers::setFlashMessage('success', 'Votre demande a bien été envoyée.');

        // Redirection vers la page planning (l’utilisateur voit planning, pas demande)
        $this->redirect('/mon-compte/planning.html'); // ← redirection fantôme
    }

    // Affichage du formulaire si ce n’est pas un POST
    return Template::render(
        "views/utilisateur/compte/demandeHeures.php",
        [
            'titre' => 'Demande',
            'types' => $types,
            'error' => SessionHelpers::getFlashMessage('error'),
            'success' => SessionHelpers::getFlashMessage('success'),
        ]
    );
}


    public function mesInformations(): string
    {
        if ($this->isPost()) {
            // Traitement de la mise à jour des informations de l'utilisateur
            $nom = $_POST['nom'] ?? null;
            $prenom = $_POST['prenom'] ?? null;
            $email = $_POST['email'] ?? null;
            $dateNaissance = $_POST['datenaissance'] ?? null;
            $telEleve = $_POST['tel'] ?? null;

            if (empty($nom) || empty($prenom) || empty($email) || empty($dateNaissance)) {
                SessionHelpers::setFlashMessage('error', 'Tous les champs sont requis.');
                $this->redirect('/mon-compte/profil.html');
            }
              $numero = preg_replace('/\D/', '', $telEleve);

            // Vérifie que le numéro fait exactement 10 chiffres et commence par 0
            if ($telEleve !== null)
            {
                if (preg_match('/^0[1-9][0-9]{8}$/', $numero))
                {
                    return true; // Numéro valide
                    echo "Numéro valide";
                }
                else
                {
                    return false; // Numéro invalide
                    echo "Numéro invalide";
                    $this->redirect('/mon-compte/profil.html');
                }
            }
            // Vérifie que le numéro n'est pas composé d'un même chiffre répété
            if (preg_match('/^(\d)\1{9}$/', $numero))
            {
                return false; // Numéro avec chiffre répété 10 fois (ex: 0000000000)
                $this->redirect('/mon-compte/profil.html');
            }
            // Mise à jour des informations de l'utilisateur dans la base de données
            $success = $this->eleveModel->update(
                SessionHelpers::getConnected()['ideleve'],
                $nom,
                $prenom,
                $email,
                $dateNaissance,
                $telEleve
            );

            if ($success) {
                SessionHelpers::setFlashMessage('success', 'Vos informations ont été mises à jour avec succès.');
            } else {
                SessionHelpers::setFlashMessage('error', "Une erreur est survenue lors de la mise à jour de vos informations.");
            }
        }

        return template::render(
            "views/utilisateur/compte/mes-informations.php",
            [
                'titre' => 'Mes informations',
                'error' => SessionHelpers::getFlashMessage('error'),
                'success' => SessionHelpers::getFlashMessage('success'),
            ] + $this->eleveModel->getMe() // Ajoute l'ensemble des informations de l'utilisateur connecté (concatène les données de l'utilisateur connecté + les données de la vue, résultat un tableau associatif)
        );
    }

    public function resultatQuizz()
{
    // Vérifie que l'utilisateur est connecté
    if (!SessionHelpers::isLogin())
    {
        $this->redirect('/connexion.html');
    }

    //  Récupère l'ID de l'élève connecté
    $eleve = SessionHelpers::getConnected();
    $idEleve = $eleve['ideleve'];
    $page = isset($_GET['page']) ? (int)$_GET['page'] : 1;

    // Récupère les résultats du quiz pour cet élève
    $data = $this->resultatModel->getResultsByEleve($idEleve, $page);

    // Affiche la page via le template
    return Template::render("views/utilisateur/compte/resultat-quizz.php", [
        'titre' => 'Mes résultats du quiz',
        'results' => $data['results'],
        'page_active' => 'resultats-quizz',
        'currentPage' => $data['currentPage'],
        'totalPages' => $data['totalPages']
    ]);
}
    /**
     * Affiche le planning de l'utilisateur connecté.
     */
    public function planning(): string
    {
        // Récupération du forfait de l'utilisateur connecté
        $forfait = $this->inscrireModel->getForfaitEleveConnecte();

        // Récupération du planning de l'utilisateur connecté (modèle conduire)
        $planning = $this->conduireModel->getLessonsByEleve();

        return Template::render(
            "views/utilisateur/compte/planning.php",
            [
                'titre' => 'Mon planning',
                'forfait' => $forfait,
                'planning' => $planning,
                'eleve' => SessionHelpers::getConnected(),
                'error' => SessionHelpers::getFlashMessage('error'),
                'success' => SessionHelpers::getFlashMessage('success')
            ]
        );
    }

    /**
     * Déconnecte l'utilisateur.
     *
     * @return void
     */
    public function deconnexion(): void
    {
        SessionHelpers::logout();

        // Supprimer les cookies "Se souvenir de moi"
        if (isset($_COOKIE['remember_token'])) {
            setcookie('remember_token', '', time() - 3600, '/', '', true, true);
        }
        if (isset($_COOKIE['remember_user'])) {
            setcookie('remember_user', '', time() - 3600, '/', '', true, true);
        }

        $this->redirect('/');
    }
}

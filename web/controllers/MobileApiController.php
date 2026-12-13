<?php

namespace controllers;

use controllers\base\ApiController;
use models\EleveModel;
use models\QuestionModel;
use models\ReponseModel;
use models\ResultatModel;
use models\ThemeModel;
use models\ConduireModel;
use utils\SessionHelpers;

class MobileApiController extends ApiController
{    private EleveModel $eleveModel;
    private QuestionModel $questionModel;
    private ReponseModel $reponseModel;
    private ResultatModel $resultatModel;
    private ThemeModel $themeModel;
    private ConduireModel $conduireModel;

    function __construct()
    {
        $this->eleveModel = new EleveModel();
        $this->questionModel = new QuestionModel();
        $this->reponseModel = new ReponseModel();
        $this->resultatModel = new ResultatModel();
        $this->themeModel = new ThemeModel();
        $this->conduireModel = new ConduireModel();
    }

    function index()
    {
        return $this->redirect('/documentation-api.html');
    }

    /**
     * path: /api/login
     * method: POST
     * Méthode pour gérer la connexion des utilisateurs via l'API mobile.
     */
    function login()
    {
        if (!$this->isPost()) {
            return $this->errorResponse('Méthode non autorisée', 405);
        }

        // Lire les données JSON du corps de la requête
        $json = file_get_contents('php://input');
        $data = json_decode($json, true);
        $pepper = "umamusume";
        $email = $data['email'] ?? null;
        $password = $data['password'] ?? null;

        if (empty($email) || empty($password)) {
            return $this->errorResponse('Email et mot de passe requis', 400);
        }
        $token = bin2hex(random_bytes(16));
        $user = $this->eleveModel->connexion($email, $password, $pepper, $token);

        if ($user) {
            // Vérifier si le compte est archivé (l'erreur est retournée par le modèle)
            if (isset($user['error']) && $user['error'] === 'archived') {
                return $this->errorResponse($user['message'], 403);
            }
            return $this->successResponse('Connexion réussie', ['user' => $user, 'token' => $token]);
        } else {
            return $this->errorResponse('Identifiants invalides', 401);
        }
    }

    /**
     * path: /api/profile/get
     * method: GET
     * Méthode pour récupérer les informations de l'utilisateur spécifié par le token.
     */
    function getProfile()
    {
        if ($this->isPost()) {
            return $this->errorResponse('Méthode non autorisée', 405);
        }

        // Récupération depuis l'en-tête (Bearer token), on ne garde que le token
        $token = trim(str_replace('Bearer ', '', $_SERVER['HTTP_AUTHORIZATION'] ?? ''));

        if (empty($token)) {
            return $this->errorResponse('Token requis', 401);
        }

        $user = $this->eleveModel->getByToken($token);

        if ($user) {
            return $this->successResponse('Informations utilisateur récupérées avec succès', ['user' => $user]);
        } else {
            return $this->errorResponse('Utilisateur non trouvé', 404);
        }
    }

    /**
     * path: /api/profile/update
     * method: POST
     * Méthode pour mettre à jour les informations de l'utilisateur.
     */
    function updateProfile()
    {
        if (!$this->isPost()) {
            return $this->errorResponse('Méthode non autorisée', 405);
        }

        // Lire les données JSON du corps de la requête
        $data = $this->getJsonData();

        // Récupération depuis l'en-tête (Bearer token)
        $token = $this->getAuthToken();

        if (empty($token)) {
            return $this->errorResponse('Token requis', 401);
        }

        $nom = $data['nom'] ?? null;
        $prenom = $data['prenom'] ?? null;
        $email = $data['email'] ?? null;
        $datenaissance = $data['datenaissance'] ?? null;
        $motDePasse = $data['motdepasse'] ?? null;

        if (empty($nom) || empty($prenom) || empty($email) || empty($datenaissance)) {
            return $this->errorResponse('Tous les champs sont requis', 400);
        }

        $success = $this->eleveModel->updateByToken($token, $nom, $prenom, $email, $datenaissance, $motDePasse);

        if ($success) {
            return $this->successResponse('Informations mises à jour avec succès');
        } else {
            return $this->errorResponse('Échec de la mise à jour des informations', 500);
        }
    }

    /**
     * path: /api/register
     * method: POST
     * Méthode pour créer un nouvel compte utilisateur via l'API mobile.
     */
    function register()
    {
        // Vérification de la méthode HTTP
        if (!$this->isPost()) {
            return $this->errorResponse('Méthode non autorisée', 405);
        }

        // Lecture JSON
        $data = $this->getJsonData();

        $nom = $data['nom'] ?? null;
        $prenom = $data['prenom'] ?? null;
        $email = $data['email'] ?? null;
        $dateNaissance = $data['date_naissance'] ?? null;
        $password = $data['password'] ?? null;

        // Re-verification des champs.
        if (empty($nom) || empty($prenom) || empty($email) || empty($dateNaissance) || empty($password)) {
            return $this->errorResponse('Tous les champs sont requis', 400);
        }

        // Envoie eleveModel
        try {
            $result = $this->eleveModel->creer_eleve(
                $nom,
                $prenom,
                $email,
                $password,
                $dateNaissance
                // Le téléphone est optionnel mais je compte l'ajouter par logique.
            );

            if (is_array($result)) {
            $user = $result;
            $token = bin2hex(random_bytes(16));
            
            $this->eleveModel->createToken($token, $user['ideleve'], new \DateTime()); 
            
            return $this->successResponse('Compte créé avec succès', [
                'user' => $user,
                'token' => $token
            ], 201);
        }
            
            if (is_string($result)) {
                $statusCode = ($result === 'Cet email est déjà utilisé') ? 409 : 400; // 409 Conflict pour email déjà utilisé
                return $this->errorResponse($result, $statusCode);
            }

            // Erreur d'insertion dans la BDD (Modèle a retourné false)
            return $this->errorResponse('Erreur lors de la création du compte', 500);

        } catch (\Exception $e) {
            // Log l'erreur $e
            return $this->errorResponse('Erreur interne lors de l\'enregistrement', 500);
        }
    }

    /**
     * path: /api/questions/{n}?categorie=1,5,12 ou categorie=random
     * method: GET
     * Retourne N questions du/des thème(s) voulu(s) et leur réponse associée.
     */
    function getQuestions(int $n = 40)
    {
        if ($this->isPost()) {
            return $this->errorResponse('Méthode non autorisée', 405);
        }

        if ($n <= 0) {
            return $this->errorResponse('Le nombre de questions doit être supérieur à zéro', 400);
        }

        $categorie = $_GET['categorie'] ?? null;
        $questions = [];
        $output = [];

        // Si la catégorie est null ou 'random', on récupère des questions aléatoires de tous les thèmes
        if ($categorie == null || $categorie == 'random') {
            $questions = $this->questionModel->getRandomQuestions($n);
        } else {
            // Sinon on va chercher par thème-
            
            // On convertie pour éviter les erreurs
            $categoryIdsString = $categorie;
            $categoryIds = array_map('trim', explode(',', $categoryIdsString));
            
            // Filtre & Verif
            $validCategoryIds = [];
            foreach ($categoryIds as $id) {
                if (is_numeric($id) && (int)$id > 0) {
                    $validCategoryIds[] = (int)$id;
                }
            }

            if (empty($validCategoryIds)) {
                return $this->errorResponse('Les identifiants de catégorie fournis sont invalides ou non trouvés', 400);
            }
            
            // Récupération des questions par thèmes
            $questions = $this->questionModel->getRandomQuestionsByThemes($validCategoryIds, $n);
            
            // Voir si on a réupéré des questions
            if (empty($questions)) {
                return $this->errorResponse('Aucune question trouvée pour les thèmes sélectionnés', 404);
            }
        }

        foreach ($questions as $question) {
            $reponses = $this->reponseModel->getByQuestion($question->idquestion);
            $output[] = [
                'question' => $question,
                'reponses' => $reponses
            ];
        }

        return $this->successResponse('', $output);
    }

    /**
     * path: /api/categories
     * method: GET
     * Retourne toutes les catégories (thèmes) disponibles.
     */
    function getCategories()
    {
        if ($this->isPost()) {
            return $this->errorResponse('Méthode non autorisée', 405);
        }

        try {
            // Récupération de toutes les catégories depuis la base de données
            $categories = $this->themeModel->getAllThemes();
            
            // Vérifier si des catégories existent
            if (empty($categories)) {
                return $this->errorResponse('Aucune catégorie disponible', 404);
            }
            
            return $this->successResponse('Catégories récupérées avec succès', $categories);
            
        } catch (\Exception $e) {
            return $this->errorResponse('Erreur lors de la récupération des catégories', 500);
        }
    }

    /**
     * path: /api/scores
     * method: POST
     * Retourne les résultats (scores) d'un élève avec pagination et filtres
     * Body JSON: { 
     *   "page": 1, 
     *   "limit": 10, 
     *   "orderBy": "score",
     *   "dateDebut": "2025-01-01",
     *   "dateFin": "2025-12-31"
     * }
     * orderBy peut être "score" (par défaut) ou "date"
     * dateDebut et dateFin sont optionnels pour filtrer par période
     */
    function getScores()
    {
        if (!$this->isPost()) {
            return $this->errorResponse('Méthode non autorisée. Utilisez POST', 405);
        }

        // Récupération du token depuis l'en-tête Authorization
        $token = $this->getAuthToken();
        
        if (empty($token)) {
            return $this->errorResponse('Token requis. Vous devez être connecté', 401);
        }

        // Récupération des données JSON envoyées par Flutter
        $data = $this->getJsonData();
        
        $page = isset($data['page']) ? (int)$data['page'] : 1;
        $limit = isset($data['limit']) ? (int)$data['limit'] : 10;
        $orderBy = isset($data['orderBy']) ? $data['orderBy'] : 'score';
        $dateDebut = $data['dateDebut'] ?? null;
        $dateFin = $data['dateFin'] ?? null;

        // Validation
        if ($page <= 0) {
            return $this->errorResponse('Le numéro de page doit être supérieur à zéro', 400);
        }

        if ($limit <= 0 || $limit > 100) {
            return $this->errorResponse('La limite doit être entre 1 et 100', 400);
        }

        if (!in_array($orderBy, ['score', 'date'])) {
            return $this->errorResponse('Le tri doit être "score" ou "date"', 400);
        }

        // Validation des dates si fournies
        if ($dateDebut && $dateFin && $dateDebut > $dateFin) {
            return $this->errorResponse('La date de début doit être antérieure à la date de fin', 400);
        }

        try {
            // Récupération des résultats par token
            $results = $this->resultatModel->getResultsByToken($token, $page, $limit, $orderBy, $dateDebut, $dateFin);
            
            if ($results === null) {
                return $this->errorResponse('Token invalide ou utilisateur introuvable', 401);
            }

            if (empty($results['results'])) {
                return $this->successResponse('Aucun résultat trouvé pour cette période', [
                    'results' => [],
                    'totalPages' => 0,
                    'currentPage' => $page,
                    'totalResults' => 0
                ]);
            }
            
            return $this->successResponse('Résultats récupérés avec succès', $results);
            
        } catch (\Exception $e) {
            return $this->errorResponse('Erreur lors de la récupération des résultats', 500);
        }
    }   

    /**
     * path: /api/savescore
     * method: POST
     * Sauvegarde un score pour l'élève connecté
     * Body JSON: {
     *   "score": 15,
     *   "nbquestions": 20
     * }
     */
    function saveScore()
    {
        if (!$this->isPost()) {
            return $this->errorResponse('Méthode non autorisée. Utilisez POST', 405);
        }

        // Récupération du token depuis l'en-tête Authorization
        $token = $this->getAuthToken();
        
        if (empty($token)) {
            return $this->errorResponse('Token requis. Vous devez être connecté', 401);
        }

        // Récupération des données JSON envoyées
        $data = $this->getJsonData();
        
        $score = isset($data['score']) ? (int)$data['score'] : null;
        $nbquestions = isset($data['nbquestions']) ? (int)$data['nbquestions'] : null;

        // Validation des paramètres
        if ($score === null || $nbquestions === null) {
            return $this->errorResponse('Les champs score et nbquestions sont requis', 400);
        }

        if ($score < 0) {
            return $this->errorResponse('Le score ne peut pas être négatif', 400);
        }

        if ($nbquestions <= 0) {
            return $this->errorResponse('Le nombre de questions doit être supérieur à zéro', 400);
        }

        if ($score > $nbquestions) {
            return $this->errorResponse('Le score ne peut pas être supérieur au nombre de questions', 400);
        }

        try {
            // Sauvegarde du score avec le token
            $success = $this->resultatModel->saveScoreByToken($token, $score, $nbquestions);
            
            if ($success) {
                return $this->successResponse('Score sauvegardé avec succès', [
                    'score' => $score,
                    'nbquestions' => $nbquestions,
                    'pourcentage' => round(($score / $nbquestions) * 100, 2)
                ]);
            } else {
                return $this->errorResponse('Erreur lors de la sauvegarde du score. Token invalide ou utilisateur introuvable', 401);
            }
            
        } catch (\Exception $e) {
            return $this->errorResponse('Erreur interne lors de la sauvegarde du score', 500);
        }
    }

    /**
     * path: /api/cours/prochains
     * method: GET
     * Récupère les 3 prochains cours de conduite de l'élève connecté
     * Headers: Authorization: Bearer {token}
     */
    function getProchainsCours()
    {
        if ($this->isPost()) {
            return $this->errorResponse('Méthode non autorisée. Utilisez GET', 405);
        }

        // Récupération du token depuis l'en-tête Authorization
        $token = $this->getAuthToken();
        
        if (empty($token)) {
            return $this->errorResponse('Token requis. Vous devez être connecté', 401);
        }

        try {
            // Récupération des 3 prochains cours
            $prochainsCours = $this->conduireModel->getNextLessonsByToken($token);
            
            if ($prochainsCours === null) {
                return $this->errorResponse('Token invalide ou utilisateur introuvable', 401);
            }

            if (empty($prochainsCours)) {
                return $this->successResponse('Aucun cours programmé', [
                    'cours' => [],
                    'nombre' => 0
                ]);
            }
            
            return $this->successResponse('Prochains cours récupérés avec succès', [
                'cours' => $prochainsCours,
                'nombre' => count($prochainsCours)
            ]);
            
        } catch (\Exception $e) {
            return $this->errorResponse('Erreur lors de la récupération des cours', 500);
        }
    }
}

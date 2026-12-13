<?php

namespace routes;

use routes\base\Route;
use controllers\MobileApiController;

class Api
{
    function __construct()
    {
        $mobileApiController = new MobileApiController();        Route::Add('/api', [$mobileApiController, 'index']);
        Route::Add('/api/', [$mobileApiController, 'index']);
        Route::Add('/api/test', [$mobileApiController, 'testRoute']);
        Route::Add('/api/login', [$mobileApiController, 'login']);
        Route::Add('/api/profile/get', [$mobileApiController, 'getProfile']);
        Route::Add('/api/profile/update', [$mobileApiController, 'updateProfile']);
        Route::Add('/api/categories', [$mobileApiController, 'getCategories']);
        Route::Add('/api/cours/prochains', [$mobileApiController, 'getProchainsCours']);
        Route::Add('/api/fin-test', [$mobileApiController, 'saveScore']);
        Route::Add('/api/savescore', [$mobileApiController, 'saveScore']);
        Route::Add('/api/scores', [$mobileApiController, 'getScores']);
        Route::Add('/api/register', [$mobileApiController, 'register']);
        Route::Add('/api/questions/{n}', [$mobileApiController, 'getQuestions']);
    }
}

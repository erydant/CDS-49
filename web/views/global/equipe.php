<?php
namespace models;

use models\EquipeModel; 

?>


<main class="container mt-5 pt-5">
    <header class="text-center mb-5">
        <h1 class="display-4 fw-light">Notre équipe !</h1>
        <p class="lead text-muted"></p>
    </header>
    <div class="container my-4">
  <div class="row text-center">
    <div class="row justify-content-center">
        <h2> Nos moniteurs</h2>
    </div>
    <?php
      $equipeModel = new EquipeModel();
      $moniteurs = $equipeModel->getmoniteurs();

      foreach($moniteurs as $moniteur) // CORRECTION: $moniteur au singulier
      { ?>
          <div class="col-md-4 mb-3">
              <img src="<?= htmlspecialchars($moniteur['PhotoProfilUrl']); ?>" 
                  class="img-fluid" style="width: 200px; height: 300px; object-fit: cover;"
                  alt="<?= htmlspecialchars($moniteur['prenommoniteur'] . ' ' . $moniteur['nommoniteur']); ?>"
                  onerror="this.src='public/images/default-avatar.jpg'">
              
              <p class="mt-2">
                  <?= htmlspecialchars($moniteur['prenommoniteur'] . ' ' . $moniteur['nommoniteur']); ?>
              </p>
          </div>
      <?php } ?>
      
  <div class="row text-center">
  <div class="row justify-content-center">
        <h2> Nos véhicules</h2>
        <?php
      $vehicules = $equipeModel->getvoitures();

      foreach($vehicules as $vehicule)
      { ?>
          <div class="col-md-4 mb-3">
              <img src="<?= htmlspecialchars($vehicule['photoUrl']); ?>" 
                  class="img-fluid" style="width: 350px; height: 200px; object-fit: cover;"
                  alt="<?= htmlspecialchars($vehicule['designation']); ?>"
                  onerror="this.src='public/images/default-avatar.jpg'">
              
              <p class="mt-2">
                  <?= htmlspecialchars($vehicule['designation']); ?>
              </p>
          </div>
      <?php } ?>
  </div>
</div>
</main>
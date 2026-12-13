<main class="container mt-5 pt-5 mb-5">
    <section id="reinitialisation-mdp-form" class="py-5">
        <div class="row justify-content-center">
            <div class="col-lg-6">
                <div class="text-center mb-4">
                    <img src="/public/images/cds49_logo.png" alt="Logo CDS 49" style="max-width: 150px;">
                </div>
                <h2 class="display-5 fw-light text-center mb-4">Changement de mot de passe</h2>
                <form method="POST" action="reinitialiser-mot-de-passe.html">
                    <input type="hidden" name="token" value="<?php echo isset($_GET['token']) ? htmlspecialchars($_GET['token']) : ''; ?>">
                    <div class="mb-3">
                        <label for="password" class="form-label">Mot de passe</label>
                        <input type="password" class="form-control" id="password" name="password" required>
                    </div>
                    <div class="mb-3">
                        <label for="confirm-password" class="form-label">Confirmer le mot de passe</label>
                        <input type="password" class="form-control" id="confirm-password" name="confirm_password" required>
                    </div>
                    <div class="d-grid">
                        <button type="submit" class="btn btn-primary btn-lg">Valider</button>
                    </div>
                </form>
            </div>
        </div>
    </section>
</main>
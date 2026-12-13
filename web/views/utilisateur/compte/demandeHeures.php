<main class="container pt-4">
    <section id="espace-connecte">
        <h1 class="text-center my-4">Demande</h1>
            <form method="POST" action="/mon-compte/planning/demande.html">

                <div class="mb-3">
                    <label for="idtypedemande" class="form-label">Type de demande</label>
                    <select class="form-select" name="idtypedemande" id="idtypedemande" required>
                        <option value="">-- Choisissez un type --</option>
                        <?php foreach ($types as $t): ?>
                            <option value="<?= $t['idtypedemande'] ?>">
                                <?= htmlspecialchars($t['nomtypedemande']) ?>
                            </option>
                        <?php endforeach; ?>
                    </select>
                </div>

                <div class="mb-3">
                    <label for="comm" class="form-label">Votre message</label>
                    <textarea class="form-control" id="comm" name="comm" rows="4" required></textarea>
                </div>

                <div class="text-center pt-3">
                    <button type="submit" class="btn btn-primary">Envoyer</button>
                </div>

            </form>

    </section>
</main>
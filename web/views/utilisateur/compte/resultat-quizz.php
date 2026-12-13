


<h1 class="text-center mt-4"><?= htmlspecialchars($titre) ?></h1>

<?php if (!empty($results)) : ?>
    <table class="table">
        <thead>
            <tr>
                <th>Date</th>
                <th>Score</th>
                <th>Nombre de questions</th>
            </tr>
        </thead>
        <tbody>
            <?php foreach ($results as $res) : ?>
                <tr>
                    <td><?= htmlspecialchars($res['dateresultat']) ?></td>
                    <td><?= htmlspecialchars($res['score']) ?></td>
                    <td><?= htmlspecialchars($res['nbquestions']) ?></td>
                </tr>
            <?php endforeach; ?>
        </tbody>
    </table>
    <nav>
        <ul class="pagination justify-content-center">
            <li class="page-item <?= $currentPage <= 1 ? 'disabled' : '' ?>">
                <a class="page-link" href="?page=<?= $currentPage - 1 ?>">Précédent</a>
            </li>
            <li class="page-item disabled">
                <span class="page-link"><?= $currentPage ?> / <?= $totalPages ?></span>
            </li>
            <li class="page-item <?= $currentPage >= $totalPages ? 'disabled' : '' ?>">
                <a class="page-link" href="?page=<?= $currentPage + 1 ?>">Suivant</a>
            </li>
        </ul>
    </nav>
<?php else: ?>
    <div class="text-center my-4">
        <p>Aucun résultat disponible.</p>
    </div>
<?php endif; ?>




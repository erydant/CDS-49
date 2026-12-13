<!-- Toast de notification -->
<div class="position-fixed top-0 end-0 p-3" style="z-index: 1100;">
    <?php if (!empty($success)) { ?>
        <div id="successToast" class="toast align-items-center text-bg-success border-0" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="d-flex">
                <div class="toast-body">
                    <?= htmlspecialchars($success) ?>
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Fermer"></button>
            </div>
        </div>
    <?php } ?>
    <?php if (!empty($error)) { ?>
        <div id="errorToast" class="toast align-items-center text-bg-danger border-0" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="d-flex">
                <div class="toast-body">
                    <?= htmlspecialchars($error) ?>
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Fermer"></button>
            </div>
        </div>
    <?php } ?>
</div>
<main class="container pt-4">
    <section id="espace-connecte">
        <h1 class="mb-4">Mon Espace</h1>

        <?php if (!empty($error)) { ?>
            <div class="alert alert-danger" role="alert">
                <?= htmlspecialchars($error) ?>
            </div>
        <?php } ?>

        <?php if (!empty($success)) { ?>
            <div class="alert alert-success" role="alert">
                <?= htmlspecialchars($success) ?>
            </div>
        <?php } ?>

        <div class="row">
            <?php
            // Inclusion de la sidebar pour l'espace compte utilisateur (menu de navigation)
            $page_active = 'planning';
            include '_sidebar_compte.php';
            ?>
            <!-- Modal pour détails du créneau -->
            <div class="modal fade" id="detailCreneauModal" tabindex="-1" aria-labelledby="detailCreneauModalLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="detailCreneauModalLabel">Détails du créneau</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Fermer"></button>
                </div>
                <div class="modal-body" id="modal-body-creneau">
                    <!-- Les informations seront injectées ici via JS -->
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Fermer</button>
                </div>
                </div>
            </div>
            </div>

            <div class="col-md-9">
                <div class="tab-content">
                    <!-- Section Forfait Actif -->
                    <div class="card mb-4">
                        <div class="card-header fw-bold">
                            Mon Forfait Actif
                        </div>
                        <div class="card-body">
                            <?php if ($forfait) { ?>
                                <!-- Cas 1: Forfait actif -->
                                <div id="forfait-actif-info">
                                    <h5 class="card-title" id="nom-forfait-actif"><?= htmlspecialchars($forfait->libelleforfait) ?></h5>
                                    <?php if ($forfait->idforfait == 3) { ?>
                                        <p class="card-text">Vous avez effectué <strong id="heures-effectuees"><?= $planning['nbHeuresEffectuees'] ?> heures</strong> de conduite.</p>
                                    <?php } else if ($forfait->nbheures != null) { ?>
                                        <p class="card-text">Il vous reste <strong id="heures-restantes"><?= $planning['nbLeconsRestantes'] ?> heures</strong> de conduite.</p>
                                    <?php } ?>

                                    <?php if ($planning['prochainRdv']) { ?>
                                        
                                        <p class="card-text">Prochain RDV pédagogique le : <span id="rdv-pedagogique"><?= date('d/m/Y à H:i', strtotime($planning['prochainRdv'])) ?></span></p>
                                    <?php } ?>
                                </div>
                            <?php } else { ?>
                                <!-- Cas 2: Aucun forfait -->
                                <div id="aucun-forfait-info">
                                    <p class="card-text">Vous n'avez actuellement aucun forfait actif.</p>
                                    <div>
                                        <a href="/forfaits.html" class="btn btn-primary">Choisir un forfait</a>
                                    </div>
                                </div>
                            <?php } ?>
                        </div>
                    </div>
                    <!-- Fin Section Forfait Actif -->

                    <?php if ($forfait) { ?>
                        <div>
                            <h2 class="display-5 mb-3">Planning des passages</h2>
                            <p>Voici vos heures de conduite planifiées :</p>
                            <!-- Conteneur pour FullCalendar -->
                            <div id='calendar'></div>

                        </div>
                    <?php } else { ?>
                        <div class="alert alert-info" role="alert">
                            Vous devez d'abord choisir un forfait pour accéder à votre planning de passages.
                        </div>
                    <?php } ?>
                </div>
            </div>
        </div>
    </section>
</main>
<script src='https://cdn.jsdelivr.net/npm/fullcalendar@6.1.11/index.global.min.js'></script>
<script>
    document.addEventListener('DOMContentLoaded', function() {
        var calendarEl = document.getElementById('calendar');
        var calendar = new FullCalendar.Calendar(calendarEl, 
        {
            height: 850, // Hauteur du calendrier,
            expandRows: true, // Permet d'étendre les lignes pour afficher tous les événements
            initialView: 'timeGridWeek', // Vue agenda hebdomadaire
            slotMinTime: '08:00:00', // Heure de début
            slotMaxTime: '20:00:00', // Heure de fin
            slotDuration: '01:00:00', // Durée des créneaux
            allDaySlot: false, // Masquer le créneau "toute la journée"
            headerToolbar: {
                left: 'prev,next today boutonDemande',
                center: 'title',
                right: 'timeGridWeek'
            },
            events:
            [
                <?php foreach ($planning['planning'] as $lecon) { 
                ?>{
                    title: '<?= htmlspecialchars($lecon['title']) ?>',
                    start: '<?= date('Y-m-d\TH:i:s', strtotime($lecon['start'])) ?>',
                    end: '<?= date('Y-m-d\TH:i:s', strtotime($lecon['end'])) ?>',
                    extendedProps:
                    {
                        moniteur: '<?= htmlspecialchars($lecon['moniteur']) ?>',
                        lieu: '<?= htmlspecialchars($lecon['lieu']) ?>'
                    }
                },
                <?php } ?>
            ],

            eventClick: function(info)
            {
                const eventObj = info.event;
                const modalBody = document.getElementById('modal-body-creneau');

                modalBody.innerHTML = `
                    <p><strong>Intitulé :</strong> ${eventObj.title}</p>
                    <p><strong>Début :</strong> ${eventObj.start.toLocaleString()}</p>
                    <p><strong>Fin :</strong> ${eventObj.end.toLocaleString()}</p>
                    <p><strong>Moniteur :</strong> ${eventObj.extendedProps.moniteur}</p>
                    <p><strong>Lieu :</strong> ${eventObj.extendedProps.lieu}</p>
                `;

                var myModal = new bootstrap.Modal(document.getElementById('detailCreneauModal'));
                myModal.show();
            },

            customButtons: 
            {
                boutonDemande: 
                {
                    text: 'Demander des heures',
                    click: function() 
                    {
                        
                        window.location.href = '/mon-compte/planning/demande.html';
                    }
                }
            },
            locale: 'fr',
            buttonText: 
            {
                today: 'Aujourd\'hui',
                month: 'Mois',
                week: 'Semaine',
                day: 'Jour',
                list: 'Liste'
            }
        });
        calendar.render();

    });
</script>
<script>
document.addEventListener('DOMContentLoaded', function() {
    const toastEl = document.getElementById('successToast');
    if (toastEl) {
        const toast = new bootstrap.Toast(toastEl, { delay: 5000 });
        toast.show();
    }

    const errorEl = document.getElementById('errorToast');
    if (errorEl) {
        const toast = new bootstrap.Toast(errorEl, { delay: 5000 });
        toast.show();
    }
});
</script>
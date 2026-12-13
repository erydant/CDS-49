import 'package:flutter/material.dart';
import 'package:mobil_cds49/main.dart';
import 'package:mobil_cds49/services/api/gestionScore/score_api.dart';

// Ecran affichant le score de l'utilisateur après un QCM

class GestionScore extends StatefulWidget {
  final int nbQuestionsTotal;
  final int scoreRealise;
  const GestionScore({super.key, required this.nbQuestionsTotal, required this.scoreRealise});

  @override
  State<GestionScore> createState() => _GestionScoreState();
}

class _GestionScoreState extends State<GestionScore> {

// Appelle l'API pour envoyer le score et navigue vers la page d'accueil
void _envoyerScoreEtNaviguer() async {
  // Afficher un indicateur de chargement
  showDialog(
    context: context,
    barrierDismissible: false,
    builder: (context) => const Center(
      child: CircularProgressIndicator(),
    ),
  );

  final result = await ScoreApi.envoyerScore(
    widget.scoreRealise,
    widget.nbQuestionsTotal,
  );

  // Vérifie si le widget est monté avant de naviguer
  if (!mounted) return;

  // Fermer l'indicateur de chargement
  Navigator.of(context).pop();

  if (result['success'] == true) {
    // Afficher un message de succès
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(
        content: Text(result['message'] ?? 'Score sauvegardé avec succès'),
        backgroundColor: Colors.green,
      ),
    );

    // Naviguer vers la page d'accueil
    Navigator.of(context).pushReplacement(
      MaterialPageRoute(builder: (_) => const MyHomePage(title: 'CDS 49')),
    );
  } else {
    // Afficher un message d'erreur détaillé
    String errorMessage = result['message'] ?? "Erreur lors de l'envoi du score";
    int statusCode = result['statusCode'] ?? 500;

    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(
        content: Text('Erreur ($statusCode): $errorMessage'),
        backgroundColor: Colors.red,
        duration: const Duration(seconds: 4),
      ),
    );
  }
}

  @override
  Widget build(BuildContext context) {
    return Center(
      child: Column(
        mainAxisSize: MainAxisSize.min,
        children: [
          Text(
            'Votre score est de : ${widget.scoreRealise} / ${widget.nbQuestionsTotal}',
            style: const TextStyle(
              fontSize: 24,
              fontWeight: FontWeight.bold,
            ),
            textAlign: TextAlign.center,
          ),
          const SizedBox(height: 24),
          ElevatedButton(
            onPressed: () {
              // Appelle la méthode pour envoyer le score et naviguer vers l'accueil
              _envoyerScoreEtNaviguer() ;
            },
            child: const Text('Retour à l\'accueil'),
          ),
        ],
      ),
    );
  }
}
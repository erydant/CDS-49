import 'package:flutter/material.dart';
import 'dart:async'; // Nécessaire pour le Timer
import 'package:mobil_cds49/models/questionavecreponse.dart';
import 'package:mobil_cds49/models/reponse.dart';
import 'package:mobil_cds49/screens/screen_qcm/gestionscore.dart';
import 'package:mobil_cds49/screens/screen_qcm/modelaffichagequestion.dart';
import 'package:mobil_cds49/services/api/gestionQuestion/question_api.dart';

//Gestion de l'affichage du QCM

class AffichageQCM extends StatefulWidget {
  final void Function(Widget)? onNavigate;
  final int nbQuestions;
  final String categorieQuestion;
  const AffichageQCM({super.key, required this.nbQuestions, required this.categorieQuestion,this.onNavigate });

  @override
  State<AffichageQCM> createState() => _AffichageQCM();
}

class _AffichageQCM extends State<AffichageQCM> {
  // Déclaration des variables de gestion du QCM
  late Future<List<QuestionAvecReponses>> _futureQuestions;
  List<QuestionAvecReponses> _questions = [];
  int _currentIndex = 0;
  int score = 0;
  
  // Variables de gestion du Timer (Règle 2 et 3: 20 secondes)
  Timer? _timer;
  int _secondsRemaining = 20;
  final int _maxTime = 20;

  // Initialise la liste des questions à partir de l'API
  @override
  void initState() {
    super.initState(); 
    _futureQuestions = QuestionApi().getQuestion(widget.nbQuestions, widget.categorieQuestion); 
    // On lance l'initialisation du timer après le chargement des questions
  }
  
  @override
  void dispose() {
    _timer?.cancel(); // Toujours annuler le timer pour éviter les fuites mémoire
    super.dispose();
  }
  
  // Démarrage et gestion du Timer pour la question actuelle
  void _startTimer() {
    _secondsRemaining = _maxTime;
    _timer?.cancel(); // Annule le timer précédent si existant

    _timer = Timer.periodic(const Duration(seconds: 1), (timer) {
      if (_secondsRemaining > 0) {
        setState(() {
          _secondsRemaining--; // Décrémente le temps restant
        });
      } else {
        // Règle 1: Si le temps est écoulé, le score de la question est égal à zéro.
        _timer?.cancel();
        // Le timer force le passage à la question suivante avec une liste vide de réponses
        _chargerProchaineQuestion([]); 
      }
    });
  }

  // Charge la prochaine question et vérifie les réponses sélectionnées
  void _chargerProchaineQuestion(List<Reponse> reponsesCochees) {
    // Règle 4: Seules les réponses validées sont valides (on assume que cet appel est la validation)
    _timer?.cancel(); // Stoppe le timer immédiatement après validation ou expiration
    
    // Règle 1: Le score est à zéro si le temps est écoulé (géré par reponsesCochees vide)
    if (_secondsRemaining > 0 && reponsesCochees.isNotEmpty) {
        final bonnesReponses = _questions[_currentIndex]
          .reponses
          .where((r) => r.valide == 1)
          .toSet();

        final selectionsUtilisateur = reponsesCochees.toSet();
        // Vérifie si toutes les réponses sélectionnées par l'utilisateur sont correctes
        bool toutesBonnes =
            selectionsUtilisateur.length == bonnesReponses.length &&
            selectionsUtilisateur.containsAll(bonnesReponses);

        // SI toutes les réponses sélectionnées sont correctes, on incrémente le score
        if (toutesBonnes) {
          score++;
        }
    }
      
    // Passe à la question suivante ou affiche le score final si c'est la dernière question 
    if (_currentIndex < _questions.length - 1) {
      setState(() {
        _currentIndex++;
        _startTimer(); // Redémarre le timer pour la nouvelle question (Règle 3)
      });
    } else {
      widget.onNavigate?.call(
          GestionScore(
            key: UniqueKey(),
            nbQuestionsTotal: widget.nbQuestions,
            scoreRealise: score,
          ),
        );
    }
  }

  @override
  Widget build(BuildContext context) {
    // Affiche un indicateur de chargement pendant que les questions sont récupérées
    return FutureBuilder<List<QuestionAvecReponses>>(
        future: _futureQuestions,
        builder: (context, snapshot) {
          if (snapshot.connectionState == ConnectionState.waiting) {
            return const Center(child: CircularProgressIndicator());
          } else if (snapshot.hasError) {
            return Center(child: Text("Erreur : ${snapshot.error}"));
          } else if (!snapshot.hasData || snapshot.data!.isEmpty) {
            return const Center(child: Text("Aucune question disponible"));
          }
          
          // Si les questions sont chargées, on les stocke dans la variable _questions
          _questions = snapshot.data!;
          
          // Démarre le timer une fois que les données sont prêtes
          if (_timer == null) {
            WidgetsBinding.instance.addPostFrameCallback((_) {
              _startTimer(); 
            });
          }
          
          // Affiche la question actuelle avec les réponses possibles
          // On passe le temps restant au QuestionWidget
          return QuestionWidget(
            questionData: _questions[_currentIndex], 
            secondsRemaining: _secondsRemaining, // <-- Nouveau paramètre
            onNext: () => _chargerProchaineQuestion([]), // L'ancien onNext est conservé
            onNextWithReponses: _chargerProchaineQuestion,
          );
        },
      );
  }
}
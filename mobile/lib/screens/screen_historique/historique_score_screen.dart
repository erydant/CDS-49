import 'package:flutter/material.dart';
import 'package:mobil_cds49/models/score_history.dart';
import 'package:mobil_cds49/services/api/gestionScore/score_api.dart';
import 'package:intl/intl.dart';

class HistoriqueScoreScreen extends StatefulWidget {
  const HistoriqueScoreScreen({super.key});

  @override
  State<HistoriqueScoreScreen> createState() => _HistoriqueScoreScreenState();
}

class _HistoriqueScoreScreenState extends State<HistoriqueScoreScreen> {
  late Future<List<ScoreHistory>> _scoresFuture;

  @override
  void initState() {
    super.initState();
    _loadScores();
  }

  void _loadScores() {
    _scoresFuture = ScoreApi.getScoreHistory().then((scores) {
      return scores.map((score) => ScoreHistory.fromJson(score)).toList();
    });
  }

  @override
  Widget build(BuildContext context) {
    return FutureBuilder<List<ScoreHistory>>(
      future: _scoresFuture,
      builder: (context, snapshot) {
        if (snapshot.connectionState == ConnectionState.waiting) {
          return const Center(child: CircularProgressIndicator());
        }

        if (snapshot.hasError) {
          return Center(
            child: Column(
              mainAxisAlignment: MainAxisAlignment.center,
              children: [
                const Text('Erreur lors du chargement des scores',
                  style: TextStyle(fontSize: 16, fontWeight: FontWeight.bold),
                ),
                const SizedBox(height: 8),
                Text(
                  'Code d\'erreur: ${snapshot.error.toString().contains('401') ? '401 - Non autorisé' : 
                    snapshot.error.toString().contains('500') ? '500 - Erreur serveur' : 
                    'Erreur de connexion'}',
                  style: TextStyle(
                    color: Colors.red[700],
                    fontSize: 14,
                  ),
                ),
                const SizedBox(height: 16),
                ElevatedButton(
                  onPressed: () {
                    setState(() {
                      _loadScores();
                    });
                  },
                  child: const Text('Réessayer'),
                ),
              ],
            ),
          );
        }

        final scores = snapshot.data!;
        if (scores.isEmpty) {
          return const Center(
            child: Text('Aucun score disponible'),
          );
        }        return ListView.builder(
          padding: const EdgeInsets.all(8),
          itemCount: scores.length,
          itemBuilder: (context, index) {
            final score = scores[index];
            
            // Déterminer la couleur et le rang (top 3)
            Color? backgroundColor;
            String medal = '';
            Color medalColor = Colors.grey;
            
            if (index == 0) {
              // 1er place - Or
              backgroundColor = Colors.amber[50];
              medal = '👑';
              medalColor = Colors.amber[700]!;
            } else if (index == 1) {
              // 2e place - Argent
              backgroundColor = Colors.grey[100];
              medal = '🥈';
              medalColor = Colors.grey[600]!;
            } else if (index == 2) {
              // 3e place - Bronze
              backgroundColor = Colors.orange[50];
              medal = '🥉';
              medalColor = Colors.orange[700]!;
            }
            
            // Déterminer la couleur du texte basée sur le contexte (mode sombre/clair)
            final isDarkMode = Theme.of(context).brightness == Brightness.dark;
            final textColor = isDarkMode ? Colors.black87 : null;
            
            return Card(
              color: backgroundColor,
              margin: const EdgeInsets.symmetric(vertical: 4, horizontal: 8),
              child: ListTile(
                leading: Container(
                  width: 50,
                  height: 50,
                  decoration: BoxDecoration(
                    shape: BoxShape.circle,
                    color: medalColor.withOpacity(0.2),
                    border: Border.all(color: medalColor, width: 2),
                  ),
                  child: Center(
                    child: index < 3
                        ? Text(
                            medal,
                            style: const TextStyle(fontSize: 24),
                          )
                        : Text(
                            '${score.pourcentage.round()}%',
                            style: TextStyle(
                              fontWeight: FontWeight.bold,
                              color: medalColor,
                            ),
                          ),
                  ),
                ),
                title: Text(
                  'Score: ${score.score}/${score.nbQuestions}',
                  style: TextStyle(
                    fontWeight: FontWeight.bold,
                    color: textColor,
                  ),
                ),
                subtitle: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    if (score.categorie != null)
                      Text(
                        'Catégorie: ${score.categorie}',
                        style: TextStyle(color: textColor),
                      ),
                    Text(
                      'Date: ${DateFormat('dd/MM/yyyy HH:mm').format(score.dateresultat)}',
                      style: TextStyle(color: textColor),
                    ),
                  ],
                ),
                trailing: Icon(
                  index == 0 ? Icons.emoji_events : (
                    score.pourcentage >= 50 
                        ? Icons.check_circle 
                        : Icons.cancel
                  ),
                  color: index == 0 ? Colors.amber[700] : (
                    score.pourcentage >= 50 
                        ? Colors.green 
                        : Colors.red
                  ),
                  size: index == 0 ? 32 : 24,
                ),
              ),
            );
          },
        );
      },
    );
  }
}
class ScoreHistory {
  final int idresultat;
  final int ideleve;
  final int score;
  final int nbQuestions;
  final DateTime dateresultat;
  final String? categorie;

  ScoreHistory({
    required this.idresultat,
    required this.ideleve,
    required this.score,
    required this.nbQuestions,
    required this.dateresultat,
    this.categorie,
  });

  factory ScoreHistory.fromJson(Map<String, dynamic> json) {
    return ScoreHistory(
      idresultat: json['idresultat'] as int,
      ideleve: json['ideleve'] as int,
      score: json['score'] as int,
      nbQuestions: json['nbquestions'] as int,
      dateresultat: DateTime.parse(json['dateresultat'] as String),
      categorie: json['categorie'] as String?,
    );
  }

  double get pourcentage => (score / nbQuestions) * 100;
}
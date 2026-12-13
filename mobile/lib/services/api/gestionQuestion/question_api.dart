import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:mobil_cds49/models/questionavecreponse.dart';
import 'package:mobil_cds49/services/api/config.dart';

class QuestionApi {
  
  /// Permet de récupérer les questions d'un QCM
  Future<List<QuestionAvecReponses>> getQuestion(int nbQuestion, String categorieQuestion) async {
      final url = '${AppConfig.apiBaseUrl}/api/questions/$nbQuestion?categorie=$categorieQuestion';
      final response = await http.get(Uri.parse(url));
      
      print('Questions Request URL: $url');
      print('Questions Response Status: ${response.statusCode}');
      print('Questions Response Body: ${response.body}');
      
      if (response.statusCode == 200) {
        try {
          // Vérifier que la réponse n'est pas du HTML
          if (response.body.startsWith('<')) {
            // Extraire le message d'erreur du HTML
            final errorMatch = RegExp(r'<b>Fatal error</b>:\s*(.+?)(?=<br|$)', dotAll: true).firstMatch(response.body);
            final errorMessage = errorMatch?.group(1)?.replaceAll(RegExp(r'<[^>]+>'), '') ?? 'Erreur serveur inconnue';
            print('Erreur serveur: $errorMessage');
            throw Exception('Erreur serveur: $errorMessage');
          }
          
          final Map<String, dynamic> jsonData = json.decode(response.body);
          print('Parsed Questions JSON: $jsonData');
          
          final List<dynamic> listeQuestions = jsonData['data'] ?? [];
          print('Questions Data Count: ${listeQuestions.length}');
          
          final questions = listeQuestions.map((q) => QuestionAvecReponses.fromJson(q)).toList();
          print('Parsed ${questions.length} questions successfully');
          return questions;
        } catch (e) {
          print('Error parsing questions: $e');
          throw Exception('Erreur lors du décodage des questions: $e');
        }
      } else {
        throw Exception('Erreur lors de la récupération des questions: Statut ${response.statusCode}');
      }
  }

  
}
import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:mobil_cds49/services/api/config.dart';
import 'package:mobil_cds49/services/gestion_token/token.dart';

class ScoreApi {
  // Récupère l'historique des scores de l'utilisateur avec pagination et filtrage
  static Future<List<Map<String, dynamic>>> getScoreHistory({
    int page = 1,
    int limit = 10,
    String orderBy = 'score',
    String? dateDebut,
    String? dateFin,
  }) async {
    final token = await GestionToken.getToken();
    if (token == null || token.isEmpty) {
      throw Exception('Non autorisé: utilisateur non connecté');
    }
    
    final url = Uri.parse('${AppConfig.apiBaseUrl}/api/scores');
    try {
      final body = <String, dynamic>{
        'page': page,
        'limit': limit,
        'orderBy': orderBy,
      };
      
      // Ajoute les dates si elles sont fournies
      if (dateDebut != null) {
        body['dateDebut'] = dateDebut;
      }
      if (dateFin != null) {
        body['dateFin'] = dateFin;
      }

      print('Score History Request URL: $url');
      print('Score History Request Body: ${jsonEncode(body)}');

      final response = await http.post(
        url,
        headers: {
          'Content-Type': 'application/json; charset=UTF-8',
          'accept': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode(body),
      );

      print('Score History Response Status: ${response.statusCode}');
      print('Score History Response Body: ${response.body}');

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        // Accède à data['data']['results'] car l'API retourne la structure: {status, data: {results: [], ...}}
        final results = data['data']['results'] ?? [];
        return List<Map<String, dynamic>>.from(results);
      } else {
        throw Exception('Erreur lors de la récupération de l\'historique: ${response.statusCode}');
      }
    } catch (e) {
      throw Exception('Erreur de connexion: $e');
    }
  }

  // Envoie le score et le nombre de questions à l'API
  static Future<Map<String, dynamic>> envoyerScore(int score, int nbQuestions) async {
    final token = await GestionToken.getToken();
    if (token == null || token.isEmpty) {
      return {
        'success': false,
        'statusCode': 401,
        'message': 'Non autorisé: utilisateur non connecté'
      };
    }

    final url = Uri.parse('${AppConfig.apiBaseUrl}/api/savescore');

    try {
      final body = {
        'score': score,
        'nbquestions': nbQuestions,
      };

      print('Save Score Request URL: $url');
      print('Save Score Request Body: ${jsonEncode(body)}');

      final response = await http.post(
        url,
        headers: {
          'Content-Type': 'application/json; charset=UTF-8',
          'accept': 'application/json',
          'Authorization': 'Bearer $token',
        },
        body: jsonEncode(body),
      );

      print('Save Score Response Status: ${response.statusCode}');
      print('Save Score Response Body: ${response.body}');

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body);
        return {
          'success': true,
          'statusCode': 200,
          'message': data['message'] ?? 'Score sauvegardé avec succès',
          'data': data['data']
        };
      } else if (response.statusCode == 401) {
        return {
          'success': false,
          'statusCode': 401,
          'message': 'Token invalide ou expiré'
        };
      } else if (response.statusCode == 400) {
        final data = jsonDecode(response.body);
        return {
          'success': false,
          'statusCode': 400,
          'message': data['message'] ?? 'Données invalides'
        };
      } else {
        return {
          'success': false,
          'statusCode': response.statusCode,
          'message': 'Erreur lors de la sauvegarde du score'
        };
      }
    } catch (e) {
      print('Exception during score save: $e');
      return {
        'success': false,
        'statusCode': 500,
        'message': 'Erreur de connexion au serveur'
      };
    }
  }
}
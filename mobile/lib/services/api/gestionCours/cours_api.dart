import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:mobil_cds49/services/api/config.dart';
import 'package:mobil_cds49/services/gestion_token/token.dart';

class CoursApi {
  // Permet de récupérer les prochains cours de l'utilisateur
  static Future<Map<String, dynamic>?> getProchainsCours() async {
    try {
      final token = await GestionToken.getToken();
      
      if (token == null || token.isEmpty) {
        print('Token manquant - utilisateur non connecté');
        return null;
      }

      final url = Uri.parse('${AppConfig.apiBaseUrl}/api/cours/prochains');
      
      print('Prochains cours Request URL: $url');
      print('Token: $token');

      final response = await http.get(
        url,
        headers: {
          'Content-Type': 'application/json; charset=UTF-8',
          'accept': 'application/json',
          'Authorization': 'Bearer $token',
        },
      );

      print('Prochains cours Response Status: ${response.statusCode}');
      print('Prochains cours Response Body: ${response.body}');

      if (response.statusCode == 200) {
        final jsonBody = jsonDecode(response.body);
        return jsonBody;
      } else if (response.statusCode == 401) {
        print('Non autorisé - Token expiré');
        return null;
      } else {
        print('Erreur serveur: ${response.statusCode}');
        return null;
      }
    } catch (e) {
      print('Error fetching prochains cours: $e');
      return null;
    }
  }
}

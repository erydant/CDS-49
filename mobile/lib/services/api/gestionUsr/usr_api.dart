import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:mobil_cds49/models/usr.dart';
import 'package:mobil_cds49/services/api/config.dart';
import 'package:mobil_cds49/services/gestion_token/token.dart';

class UsrApi 
{
// Permet de se connecter à l'API et de récupérer les informations de l'utilisateur
Future<Map<String, dynamic>?> loginUser(String mail,String paswd) async {
  final url = '${AppConfig.apiBaseUrl}/api/login';
  final body = jsonEncode(<String, String>{
    'email': mail,      
    'password': paswd,   
  });
  
  // Debug logging
  print('Login Request URL: $url');
  print('Login Request Body: $body');
  
  final response = await http.post(
    Uri.parse(url),
    headers: <String, String>{
      'Content-Type': 'application/json; charset=UTF-8',
    },
    body: body,
  );
  
  // Debug logging
  print('Login Response Status: ${response.statusCode}');
  print('Login Response Body: ${response.body}');
  
  // Vérification du statut de la réponse 
  if (response.statusCode == 200) {
    final data = jsonDecode(response.body);

    if (data['status'] == "success") {
  // Enregistrement du token    
      await GestionToken.saveToken(data['data']['token']); 
      return {"message": data['message'], "user": data['data']['user'], "token": data['data']['token']};
    }
  }

  if (response.statusCode == 400) {
    // Si le statut est 400, Données manquantes. Email et mot de passe sont requis.
    return {
      "message": "Email et mot de passe requis",
      "user": null,
      "token": null
    };
  }

  if (response.statusCode == 401) {
    // Si le statut est 401, l'authentification a échoué
    return {
      "message": "Identifiants incorrects",
      "user": null,
      "token": null
    };
  }

  if (response.statusCode == 405) {
    // Si le statut est 405, la méthode n'est pas autorisée
    return {
      "message": "Méthode non autorisée",
      "user": null,
      "token": null
    };
  }

  return null; // Retourne null si la connexion échoue
  }

// Permet de récupérer les informations de l'utilisateur connecté
  static Future<User?> infoUser() async {
     final token = await GestionToken.getToken(); 
    if (token == null || token.isEmpty) {
      return null; // Non autorisé, utilisateur non connecté ou token manquant (période de session expirée)
    }
    final url = Uri.parse('${AppConfig.apiBaseUrl}/api/profile/get');  
    try {
      final response = await http.get(
        url,
        headers: {
          'Content-Type': 'application/json; charset=UTF-8',
          'accept': 'application/json',
          'Authorization': 'Bearer $token',
        },
    );
      print('User Info Request URL: $url');
      print('User Info Response Status: ${response.statusCode}');
      print('User Info Response Body: ${response.body}');
      
      if (response.statusCode == 200) {
        // Récupération des données utilisateur
        final jsonBody = json.decode(response.body);
        final userJson = jsonBody['data']['user'];
        print('User JSON: $userJson');
        return User.fromJson(userJson);
      }
    } catch (e) {
      print('Error fetching user info: $e');
      return null; // Erreur réponse serveur
    }
    return null; // Non autorisé, utilisateur non connecté ou token manquant (période de session expirée)
  }
  Future<Map<String, dynamic>> registerUser(
    String nom,
    String prenom,
    String email,
    String dateNaissance,
    String password,
  ) async {
    try {
      final url = '${AppConfig.apiBaseUrl}/api/register';
      final body = jsonEncode({
        'nom': nom,
        'prenom': prenom,
        'email': email,
        'date_naissance': dateNaissance,
        'password': password,
      });

      print('Register Request URL: $url');
      print('Register Request Body: $body');

      final response = await http.post(
        Uri.parse(url),
        headers: <String, String>{
          'Content-Type': 'application/json; charset=UTF-8',
        },
        body: body,
      );

      print('Register Response Status: ${response.statusCode}');
      print('Register Response Body: ${response.body}');

      if (response.statusCode == 201) {
        // Inscription réussie
        final data = jsonDecode(response.body);
        // Si un token est retourné, le sauvegarder
        if (data['data'] != null && data['data']['token'] != null) {
          await GestionToken.saveToken(data['data']['token']);
        }
        return {
          'success': true,
          'message': 'Inscription réussie',
          'token': data['data']?['token'],
        };      } else if (response.statusCode == 200) {
        // Certaines APIs retournent 200 au lieu de 201
        final data = jsonDecode(response.body);
        if (data['status'] == 'success' || data['success'] == true) {
          if (data['data'] != null && data['data']['token'] != null) {
            await GestionToken.saveToken(data['data']['token']);
          }
          return {
            'success': true,
            'message': data['message'] ?? 'Inscription réussie',
            'token': data['data']?['token'],
          };
        }
        // Si le statut 200 n'indique pas un succès, traiter comme erreur
        return {
          'success': false,
          'message': data['message'] ?? 'Erreur lors de l\'inscription',
          'error_code': '200'
        };
      } else if (response.statusCode == 409) {
        // Email déjà utilisé
        return {
          'success': false,
          'message': 'Email déjà utilisé',
          'error_code': '409'
        };
      } else if (response.statusCode == 400) {
        // Données invalides
        try {
          final data = jsonDecode(response.body);
          return {
            'success': false,
            'message': data['message'] ?? 'Données invalides',
            'error_code': '400'
          };
        } catch (e) {
          return {
            'success': false,
            'message': 'Données invalides - Vérifiez les champs du formulaire',
            'error_code': '400'
          };
        }
      } else if (response.statusCode == 500) {
        // Erreur serveur - afficher le message du serveur s'il existe
        try {
          final data = jsonDecode(response.body);
          return {
            'success': false,
            'message': data['message'] ?? 'Erreur serveur (500) - Veuillez contacter l\'administrateur',
            'error_code': '500',
            'details': data['details'] ?? data['error']
          };
        } catch (e) {
          return {
            'success': false,
            'message': 'Erreur serveur (500) - Réponse invalide du serveur',
            'error_code': '500'
          };
        }
      } else {
        return {
          'success': false,
          'message': 'Erreur serveur (${response.statusCode})',
          'error_code': '${response.statusCode}'
        };
      }
    } catch (e) {
      print('Exception during register: $e');
      return {
        'success': false,
        'message': 'Erreur de connexion: ${e.toString()}',
        'error_code': '500'
      };
    }
  }
}
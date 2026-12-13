import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:mobil_cds49/services/api/config.dart';

class Category {
  final int idtheme;
  final String nomtheme;
  
  Category({required this.idtheme, required this.nomtheme});

  factory Category.fromJson(Map<String, dynamic> json) {
    return Category(
      // Assurez-vous que les clés correspondent exactement à celles de votre réponse JSON de l'API
      idtheme: json['idtheme'] is String ? int.parse(json['idtheme']) : json['idtheme'] as int,
      nomtheme: json['libelletheme'] as String,
    );
  }
}

class CategoryApi {
  
  /// Permet de récupérer la liste de toutes les catégories (thèmes).
  Future<List<Category>> getCategories() async {
    final url = '${AppConfig.apiBaseUrl}/api/categories';
    final response = await http.get(Uri.parse(url));
    
    print('Categories Request URL: $url');
    print('Categories Response Status: ${response.statusCode}');
    print('Categories Response Body: ${response.body}');
    
    if (response.statusCode == 200) {
      try {
        // Vérifier que la réponse n'est pas du HTML
        if (response.body.startsWith('<')) {
          throw Exception('Réponse HTML reçue au lieu de JSON: ${response.body.substring(0, 100)}');
        }
        
        final Map<String, dynamic> jsonData = json.decode(response.body);
        print('Parsed JSON: $jsonData');
        
        // Vérifier que 'status' est 'success'
        if (jsonData['status'] != 'success') {
          throw Exception('API retourne un statut non-succès: ${jsonData['status']}');
        }
        
        // Récupère la liste des catégories depuis la clé 'data'
        final List<dynamic> categoriesData = jsonData['data'] ?? []; 
        print('Categories Data Count: ${categoriesData.length}');
        
        final categories = categoriesData.map((data) => Category.fromJson(data)).toList();
        print('Parsed ${categories.length} categories successfully');
        return categories;
      } catch (e) {
        print('Error parsing categories: $e');
        throw Exception('Erreur lors du décodage des catégories: $e');
      }
    } else {
      throw Exception('Erreur lors de la récupération des catégories: Statut ${response.statusCode}');
    }
  }
}
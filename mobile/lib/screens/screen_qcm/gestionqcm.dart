import 'package:flutter/material.dart';
import 'package:font_awesome_flutter/font_awesome_flutter.dart';
import 'package:mobil_cds49/screens/screen_qcm/affichageqcm.dart';
import 'package:mobil_cds49/services/api/gestionQuestion/categorie_api.dart'; 

// Ecran permettant de sélectionner le nombre de questions et la catégorie pour un QCM
class CodeQCM extends StatefulWidget {
  final void Function(Widget)? onNavigate;
  const CodeQCM({super.key, this.onNavigate});

  @override
  State<CodeQCM> createState() => _CodeQCMState();
}

class _CodeQCMState extends State<CodeQCM> {
  // --- Variables d'état ---
  int selectedNumber = 40;
  bool randomQuestion = true;
  
  // Instance du service API
  final CategoryApi _categoryApi = CategoryApi();

  // Liste de toutes les catégories récupérées de l'API
  List<Category> allCategories = [];
  // Set des identifiants des catégories sélectionnées par l'utilisateur
  Set<int> selectedCategoryIds = {};

  // Liste des valeurs pour la dropdown de sélection du nombre de questions
  final dropdownValues = [0, 10, 20, 30, 40];
  late final List<DropdownMenuItem<int>> dropdownItems;

// --- Fonctions d'initialisation et de récupération des données ---

  @override
  void initState() {
    super.initState();
    dropdownItems = dropdownValues
        .map((value) => DropdownMenuItem<int>(
              value: value,
              child: Text('$value'),
            ))
        .toList();
    // Lancement de la récupération des catégories au démarrage de l'écran
    fetchCategories();
  }

  // Fonction pour récupérer les catégories depuis l'API, en utilisant le service dédié
  Future<void> fetchCategories() async {
    try {
      final fetchedCategories = await _categoryApi.getCategories();
      setState(() {
        allCategories = fetchedCategories;
      });
    } catch (e) {
      // Afficher l'erreur de chargement (pour le debug)
      print('Erreur de chargement des catégories: $e');
    }
  }

// --- Fonctions de logique métier ---

  // Retourne la catégorie/liste de catégories sélectionnée(s) pour l'appel API des questions
  String selectCategorie() {
    if (randomQuestion || selectedCategoryIds.isEmpty) {
      return 'random'; 
    } else {
      // Renvoie la liste des IDs sélectionnés séparés par des virgules (ex: "1,5,12")
      return selectedCategoryIds.join(',');
    }
  }

  // Change l'état de la variable randomQuestion
  void toggleRandomCategory() {
    setState(() {
      randomQuestion = !randomQuestion;
      // Désélectionner tous les thèmes si on passe en mode aléatoire
      if (randomQuestion) {
        selectedCategoryIds.clear();
      }
    });
  }
  
  // Fonction pour gérer l'état des cases à cocher (FilterChip)
  void onCategorySelected(bool? isSelected, int id) {
    setState(() {
      if (isSelected == true) {
        selectedCategoryIds.add(id);
      } else {
        selectedCategoryIds.remove(id);
      }
      // Dès qu'un thème est sélectionné manuellement, on désactive le mode aléatoire
      randomQuestion = false;
    });
  }

// --- Construction de l'interface utilisateur (UI) ---

  @override
  Widget build(BuildContext context) {
    return SingleChildScrollView( 
      child: Center(
        child: Padding(
          padding: const EdgeInsets.symmetric(horizontal: 16.0), // Ajout de Padding pour éviter les overflows
          child: Column(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              // Titre de l'application
              Padding(
                padding: const EdgeInsets.only(top: 20, bottom: 20),
                child: Text(
                  'Chevrollier Drivins School',
                  style: TextStyle(
                    fontSize: 22,
                  ),
                ),
              ),
              
              // Gestion du nombre de questions
              Card(
                margin: EdgeInsets.all(0),
                child: Padding(
                  padding: EdgeInsets.all(16),
                  child: Column(
                    children: [
                      Text(
                        'Nombre de questions',
                        style: TextStyle(
                          fontSize: 18,
                        ),
                      ),
                      DropdownButton<int>(
                        value: selectedNumber,
                        items: dropdownItems,
                        onChanged: (value) {
                          setState(() {
                            selectedNumber = value!;
                          });
                        },
                        isExpanded: true,
                      ),
                    ],
                  ),
                ),
              ),
              
              // Séparateur
              SizedBox(height: 32),
              
              // Titre de la section
              Text(
                'Sélection des Thèmes',
                style: TextStyle(fontSize: 20, fontWeight: FontWeight.bold),
              ),
              
              // Bouton "Questions aléatoires"
              InkWell(
                onTap: toggleRandomCategory,
                borderRadius: BorderRadius.circular(12),
                child: AnimatedContainer(
                  duration: Duration(milliseconds: 200),
                  curve: Curves.easeInOut,
                  margin: EdgeInsets.symmetric(vertical: 8),
                  decoration: BoxDecoration(
                    borderRadius: BorderRadius.circular(12),
                    border: Border.all(
                      color: randomQuestion ? Theme.of(context).colorScheme.primary : Colors.transparent, 
                      width: 2,
                    ),
                    color: Theme.of(context).cardColor,
                    boxShadow: [
                      BoxShadow(
                        blurRadius: randomQuestion ? 8 : 2,
                        offset: Offset(0, randomQuestion ? 4 : 1),
                      ),
                    ],
                  ),
                  child: Padding(
                    padding: EdgeInsets.symmetric(vertical: 20, horizontal: 20),
                    child: Row(
                      // Correction de l'overflow: Text dans Expanded
                      children: [
                        Icon(FontAwesomeIcons.shuffle, size: 24),
                        SizedBox(width: 10),
                        Expanded( // <-- Assure que le texte ne déborde pas
                          child: Text(
                            'Questions Aléatoires (Tous les thèmes)',
                            style: TextStyle(
                              fontSize: 16,
                              fontWeight: FontWeight.bold,
                            ),
                            overflow: TextOverflow.ellipsis, // Sécurité supplémentaire
                          ),
                        ),
                        // Le Checkbox reste à droite
                        Checkbox(
                          value: randomQuestion,
                          onChanged: (val) => toggleRandomCategory(),
                        ),
                      ],
                    ),
                  ),
                ),
              ),
              
              // Liste des Thèmes (s'affiche seulement si le mode aléatoire est désactivé)
              if (!randomQuestion) 
                Padding(
                  padding: const EdgeInsets.only(top: 8.0),
                  child: allCategories.isEmpty
                      ? Center(child: CircularProgressIndicator()) 
                      : Wrap(
                          spacing: 8.0, 
                          runSpacing: 8.0, 
                          children: allCategories.map((category) {
                            final isChecked = selectedCategoryIds.contains(category.idtheme);
                            return FilterChip(
                              label: Text(category.nomtheme),
                              selected: isChecked,
                              onSelected: (bool selected) {
                                onCategorySelected(selected, category.idtheme);
                              },
                              selectedColor: Theme.of(context).colorScheme.primary.withOpacity(0.2),
                              checkmarkColor: Theme.of(context).colorScheme.primary,
                            );
                          }).toList(),
                        ),
                ),
              
              SizedBox(height: 24),
              
              // Bouton pour valider la sélection
              ElevatedButton(
                onPressed: () {
                  if (selectedNumber > 0 && (randomQuestion || selectedCategoryIds.isNotEmpty)) {
                      widget.onNavigate?.call(
                        AffichageQCM(
                          key: UniqueKey(),
                          nbQuestions: selectedNumber,
                          categorieQuestion: selectCategorie(), 
                          onNavigate: widget.onNavigate,
                        ),
                      );
                  } else {
                      ScaffoldMessenger.of(context).showSnackBar(
                        SnackBar(content: Text('Veuillez sélectionner le nombre de questions et au moins un thème, ou le mode aléatoire.')),
                      );
                  }
                },
                child: Text('Valider'),
              ),
              SizedBox(height: 24),
            ],
          ),
        ),
      ),
    );
  }
}
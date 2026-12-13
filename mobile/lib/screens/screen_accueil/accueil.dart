import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:mobil_cds49/services/gestion_token/token.dart';
import 'package:mobil_cds49/services/api/gestionCours/cours_api.dart';
import 'package:mobil_cds49/models/cours.dart';

// Ecran d'accueil de l'application
class Accueil extends StatefulWidget {
  final void Function(Widget)? onNavigate;
  const Accueil({super.key, this.onNavigate});

  @override
  State<Accueil> createState() => _AccueilState();
}

class _AccueilState extends State<Accueil> {  
  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.all(16.0),
      child: ListView(
        children: [
          const Text(
            'CDS 49 - Chevrollier Driving School',
            style: TextStyle(fontSize: 24, fontWeight: FontWeight.bold),
            textAlign: TextAlign.center,
          ),
          
          const SizedBox(height: 20),
          
          // Vérifier si l'utilisateur est connecté
          FutureBuilder<bool>(
            future: GestionToken.isLogged(),
            builder: (context, snapshot) {
              if (snapshot.connectionState == ConnectionState.waiting) {
                return const Center(child: CircularProgressIndicator());
              }

              // Utilisateur connecté - afficher les prochains cours
              if (snapshot.data == true) {
                return FutureBuilder<Map<String, dynamic>?>(
                  future: CoursApi.getProchainsCours(),
                  builder: (context, coursSnapshot) {
                    if (coursSnapshot.connectionState == ConnectionState.waiting) {
                      return const Center(child: CircularProgressIndicator());
                    }

                    if (coursSnapshot.hasError) {
                      return Center(
                        child: Column(
                          children: [
                            const Text('Erreur lors du chargement des cours'),
                            const SizedBox(height: 16),
                            ElevatedButton(
                              onPressed: () {
                                setState(() {});
                              },
                              child: const Text('Réessayer'),
                            ),
                          ],
                        ),
                      );
                    }

                    final data = coursSnapshot.data;
                    if (data == null || data['data'] == null) {
                      return const Center(
                        child: Text('Aucun cours à venir'),
                      );
                    }

                    try {
                      final coursList = (data['data']['cours'] as List?)
                          ?.map((cours) => Cours.fromJson(cours as Map<String, dynamic>))
                          .toList() ?? [];

                      if (coursList.isEmpty) {
                        return const Center(
                          child: Text('Aucun cours à venir'),
                        );
                      }

                      return Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          const Text(
                            'Vos prochains cours',
                            style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
                          ),
                          const SizedBox(height: 16),
                          ...coursList.map((cours) => _buildCoursCard(cours)).toList(),
                        ],
                      );
                    } catch (e) {
                      print('Erreur parsing cours: $e');
                      return Center(
                        child: Column(
                          children: [
                            const Text('Erreur lors du traitement des données'),
                            const SizedBox(height: 16),
                            ElevatedButton(
                              onPressed: () {
                                setState(() {});
                              },
                              child: const Text('Réessayer'),
                            ),
                          ],
                        ),
                      );
                    }
                  },
                );
              }

              // Utilisateur non connecté - afficher l'image
              return Image.asset(
                'assets/images/header.png',
                width: 600,
                height: 550,
              );
            },
          ),
        ],
      ),
    );
  }

  // Widget pour afficher une carte de cours
  Widget _buildCoursCard(Cours cours) {
    final formatter = DateFormat('dd/MM/yyyy à HH:mm');
    final dateFormatted = formatter.format(cours.heureDebut);

    return Card(
      margin: const EdgeInsets.only(bottom: 16),
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              mainAxisAlignment: MainAxisAlignment.spaceBetween,
              children: [
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(
                        'Cours de conduite',
                        style: Theme.of(context).textTheme.titleLarge,
                      ),
                      const SizedBox(height: 8),
                      Row(
                        children: [
                          const Icon(Icons.schedule, size: 16),
                          const SizedBox(width: 8),
                          Text(dateFormatted),
                        ],
                      ),
                    ],
                  ),
                ),
              ],
            ),
            const SizedBox(height: 16),
            const Divider(),
            const SizedBox(height: 16),
            // Lieu du rendez-vous
            Row(
              children: [
                const Icon(Icons.location_on, size: 20),
                const SizedBox(width: 12),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      const Text(
                        'Lieu du rendez-vous',
                        style: TextStyle(fontSize: 12, color: Colors.grey),
                      ),
                      Text(
                        cours.lieuRdv,
                        style: const TextStyle(fontWeight: FontWeight.bold),
                      ),
                    ],
                  ),
                ),
              ],
            ),
            const SizedBox(height: 16),
            // Moniteur
            Row(
              children: [
                const Icon(Icons.person, size: 20),
                const SizedBox(width: 12),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      const Text(
                        'Moniteur',
                        style: TextStyle(fontSize: 12, color: Colors.grey),
                      ),
                      Text(
                        '${cours.moniteur.prenom} ${cours.moniteur.nom}',
                        style: const TextStyle(fontWeight: FontWeight.bold),
                      ),
                    ],
                  ),
                ),
              ],
            ),
            const SizedBox(height: 16),
            // Véhicule
            Row(
              children: [
                const Icon(Icons.directions_car, size: 20),
                const SizedBox(width: 12),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      const Text(
                        'Véhicule',
                        style: TextStyle(fontSize: 12, color: Colors.grey),
                      ),
                      Text(
                        cours.voiture.designation,
                        style: const TextStyle(fontWeight: FontWeight.bold),
                      ),
                      Text(
                        cours.voiture.immatriculation,
                        style: const TextStyle(fontSize: 12),
                      ),
                      Text(
                        cours.voiture.manuel ? 'Boîte manuelle' : 'Boîte automatique',
                        style: const TextStyle(fontSize: 12, color: Colors.grey),
                      ),
                    ],
                  ),
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }
}
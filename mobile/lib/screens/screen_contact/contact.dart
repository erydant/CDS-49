import 'package:flutter/material.dart';
import 'package:url_launcher/url_launcher.dart';
import 'package:flutter_map/flutter_map.dart';
import 'package:latlong2/latlong.dart';

class Contact extends StatefulWidget {
  const Contact({super.key});

  @override
  _ContactState createState() => _ContactState();
}

class _ContactState extends State<Contact> {
  final LatLng _ecoleCoords = LatLng(47.454931496381924, -0.5596516554373889); // Coordonnées approximatives d’Angers
  final MapController _mapController = MapController();

  Future<void> _launchPhone() async {
    final Uri phoneUri = Uri(scheme: 'tel', path: '+330601656565');
    if (await canLaunchUrl(phoneUri)) {
      await launchUrl(phoneUri);
    } else {
      throw 'Impossible d’ouvrir le dialer.';
    }
  }

  void _centerMap() {
    _mapController.move(_ecoleCoords, 16); // Zoom précis
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: Text('Entrons en contact !'),
      ),
      body: SingleChildScrollView(
        child: Padding(
          padding: const EdgeInsets.all(16.0),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              SizedBox(height: 20),
              Row(
                children: [
                  Icon(Icons.info),
                  SizedBox(width: 10),
                  Expanded(
                    child: Text(
                      "L'auto-école Chevrollier Driving School 49 (CDS 49) vous accompagne dans l'apprentissage de la conduite. Nous mettons à votre disposition des moniteurs expérimentés et une pédagogie adaptée à chacun pour vous mener vers la réussite de votre permis de conduire. "
                      "Que vous soyez débutant ou que vous souhaitiez perfectionner votre conduite, nous avons la formule qu'il vous faut. Rejoignez-nous et prenez la route en toute confiance !",
                    ),
                  )
                ],
              ),
              SizedBox(height: 24),
              Text(
                'Nos liens :',
                style: TextStyle(fontSize: 24, fontWeight: FontWeight.bold),
              ),
              SizedBox(height: 20),
              Row(
                children: [
                  Icon(Icons.location_on),
                  SizedBox(width: 10),
                  Expanded(
                    child: Text('2 Rue Adrien Recouvreur, 49000 Angers, France'),
                  ),
                  IconButton(
                    icon: Icon(Icons.chevron_right),
                    onPressed: _centerMap,
                  ),
                ],
              ),
              SizedBox(height: 16),
              Row(
                children: [
                  Icon(Icons.phone),
                  SizedBox(width: 10),
                  GestureDetector(
                    onTap: _launchPhone,
                    child: Text(
                      '+330601656565',
                      style: TextStyle(color: Colors.blue, decoration: TextDecoration.underline),
                    ),
                  ),
                ],
              ),
              SizedBox(height: 16),
              Row(
                children: [
                  Icon(Icons.email),
                  SizedBox(width: 10),
                  Text('cds49@DUIs.com'),
                ],
              ),
              SizedBox(height: 16),
              Text("Nos horaires d'ouvertures"),
              Card(
                child: Column(
                  children: [
                    Text(
                      "Lundi : 8h-12h - 14h-20h"
                    ),
                    Text(
                      "Mardi : 8h-12h - 14h-19h"
                    ),
                    Text(
                      "Mercredi : 8h-12h - 14h-18h"
                    ),
                    Text(
                      "Jeudi : 8h-12h - 14h-17h"
                    ),
                    Text(
                      "vendredi : 8h-12h - 14h-21h"
                    ),
                    Text(
                      "Samedi : 8h-12h"
                    ),
                  ],
                  )
                ),
              SizedBox(height: 24),
              Text(
                'Localisation de l\'auto-école :',
                style: TextStyle(fontSize: 20, fontWeight: FontWeight.bold),
              ),
              SizedBox(height: 12),
              Container(
                height: 250,
                decoration: BoxDecoration(
                  borderRadius: BorderRadius.circular(12),
                  border: Border.all(color: Colors.grey.shade400),
                ),
                child: ClipRRect(
                  borderRadius: BorderRadius.circular(12),
                  child: FlutterMap(
                    mapController: _mapController,
                    options: MapOptions(
                      initialCenter: _ecoleCoords,
                      initialZoom: 13,
                    ),
                    children: [
                      TileLayer(
                        urlTemplate: "https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png",
                        subdomains: ['a', 'b', 'c'],
                      ),
                      MarkerLayer(
                        markers: [
                          Marker(
                            point: _ecoleCoords,
                            child: Icon(Icons.location_pin, color: Colors.red, size: 40),
                          ),
                        ],
                      ),
                    ],
                  ),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

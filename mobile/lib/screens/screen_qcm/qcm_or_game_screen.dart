import 'package:flutter/material.dart';
import 'package:mobil_cds49/JEUWARIOWARE.dart';
import 'package:mobil_cds49/screens/screen_qcm/gestionqcm.dart';
import 'package:mobil_cds49/services/game_settings/game_settings_service.dart';
import 'package:flame/game.dart';

class QCMOrGameScreen extends StatefulWidget {
  final void Function(Widget)? onNavigate;
  
  const QCMOrGameScreen({super.key, this.onNavigate});

  @override
  State<QCMOrGameScreen> createState() => _QCMOrGameScreenState();
}

class _QCMOrGameScreenState extends State<QCMOrGameScreen> {
  late Future<bool> _gameEnabledFuture;

  @override
  void initState() {
    super.initState();
    _gameEnabledFuture = GameSettingsService.isGameEnabled();
  }

  @override
  Widget build(BuildContext context) {
    return FutureBuilder<bool>(
      future: _gameEnabledFuture,
      builder: (context, snapshot) {
        if (snapshot.connectionState == ConnectionState.waiting) {
          return const Center(child: CircularProgressIndicator());
        }

        if (snapshot.hasError) {
          return Center(
            child: Text('Erreur: ${snapshot.error}'),
          );
        }

        final isGameEnabled = snapshot.data ?? false;

        // Afficher le jeu si activé, sinon le QCM
        if (isGameEnabled) {
          return GameWidget(game: MicroGameQuiz());
        } else {
          return CodeQCM(onNavigate: widget.onNavigate);
        }
      },
    );
  }
}

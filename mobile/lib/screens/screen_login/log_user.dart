import 'package:flutter/material.dart';
import 'package:mobil_cds49/main.dart';
import 'package:mobil_cds49/services/api/gestionUsr/usr_api.dart';
import 'package:mobil_cds49/screens/screen_register/register_user.dart';

// Ecran de connexion pour les utilisateurs
class LoginUtilisateur extends StatefulWidget {
  const LoginUtilisateur({super.key});
  @override
  State<LoginUtilisateur> createState() => _LoginUtilisateurState();
}

class _LoginUtilisateurState extends State<LoginUtilisateur> {
  final TextEditingController emailController = TextEditingController();
  final TextEditingController passwordController = TextEditingController();
  bool isPasswordVisible = false;

  String? _errorCode;

  // Méthode pour gérer la connexion de l'utilisateur
  void _login() async {
    String email = emailController.text;
    String password = passwordController.text;

    setState(() {
      _errorCode = null;
    });

    if (email.isNotEmpty && password.isNotEmpty) {
      try {
        final result = await UsrApi().loginUser(email, password);
        // Vérifie que le widget est toujours actif avant d'utiliser context
        if (!mounted) return;

        if (result != null && result['user'] != null) {
          ScaffoldMessenger.of(context).showSnackBar(
            SnackBar(
              content: Text(
                'Connexion réussie ! Bienvenue ${result['user']['nomeleve']}',
              ),
              backgroundColor: Colors.green,
            ),
          );
          Navigator.pushReplacement(
            context,
            MaterialPageRoute(builder: (context) => MyHomePage(title: 'CDS 49')),
          );
        } else {
          setState(() {
            _errorCode = '401';
          });
          ScaffoldMessenger.of(context).showSnackBar(
            const SnackBar(
              content: Text('Échec de connexion: Identifiants invalides'),
              backgroundColor: Colors.red,
            )
          );
        }
      } catch (e) {
        setState(() {
          _errorCode = e.toString().contains('400') ? '400' : '500';
        });
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            content: Text('Erreur: ${_errorCode == '400' ? 'Requête invalide' : 'Erreur serveur'}'),
            backgroundColor: Colors.red,
          )
        );
      }
    } else {
      setState(() {
        _errorCode = '400';
      });
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('Veuillez remplir tous les champs'),
          backgroundColor: Colors.orange,
        )
      );
    }
  }
  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Connexion'),
        leading: IconButton(
          icon: const Icon(Icons.arrow_back),
          onPressed: () {
            Navigator.pushReplacement(
              context,
              MaterialPageRoute(builder: (context) => const MyHomePage(title: 'CDS 49')),
            );
          },
        ),
      ),
      body: Padding(
        padding: const EdgeInsets.all(16.0),
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            // Boutons de navigation Login/Register
            Row(
              children: [
                Expanded(
                  child: ElevatedButton(
                    style: ElevatedButton.styleFrom(
                      backgroundColor: Color(0xFFD62828),
                      padding: const EdgeInsets.symmetric(vertical: 12),
                    ),
                    onPressed: () {}, // Déjà sur la page de login
                    child: const Text(
                      'Connexion',
                      style: TextStyle(color: Colors.white, fontWeight: FontWeight.bold),
                    ),
                  ),
                ),
                const SizedBox(width: 10),
                Expanded(
                  child: OutlinedButton(
                    style: OutlinedButton.styleFrom(
                      padding: const EdgeInsets.symmetric(vertical: 12),
                      side: const BorderSide(color: Color(0xFFD62828)),
                    ),                    onPressed: () {
                      Navigator.pushReplacement(
                        context,
                        MaterialPageRoute(
                          builder: (context) => const RegistrationUtilisateur(),
                        ),
                      );
                    },
                    child: const Text(
                      'Inscription',
                      style: TextStyle(color: Color(0xFFD62828)),
                    ),
                  ),
                ),
              ],
            ),
            const SizedBox(height: 30),
            if (_errorCode != null)
              Container(
                margin: const EdgeInsets.only(bottom: 16),
                padding: const EdgeInsets.all(8),
                decoration: BoxDecoration(
                  color: Colors.red[50],
                  borderRadius: BorderRadius.circular(8),
                  border: Border.all(color: Colors.red[200]!),
                ),
                child: Row(
                  children: [
                    Icon(Icons.error_outline, color: Colors.red[700]),
                    const SizedBox(width: 8),
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(
                            'Code d\'erreur: $_errorCode',
                            style: TextStyle(
                              color: Colors.red[700],
                              fontWeight: FontWeight.bold,
                            ),
                          ),
                          Text(
                            _errorCode == '400' ? 'Requête invalide - Vérifiez vos entrées'
                            : _errorCode == '401' ? 'Non autorisé - Identifiants incorrects'
                            : 'Erreur serveur - Réessayez plus tard',
                            style: TextStyle(color: Colors.red[700]),
                          ),
                        ],
                      ),
                    ),
                  ],
                ),
              ),
            // Champ de saisie pour l'email
            TextField(
              controller: emailController,
              decoration: InputDecoration(
                labelText: 'Email',
                prefixIcon: Icon(Icons.email),
                border: OutlineInputBorder(),
              ),
              keyboardType: TextInputType.emailAddress,
            ),
            SizedBox(height: 20),
            // Champ de saisie pour le mot de passe + icone pour afficher/masquer le mot de passe
            TextField(
              controller: passwordController,
              obscureText: !isPasswordVisible,
              decoration: InputDecoration(
                labelText: 'Mot de passe',
                prefixIcon: Icon(Icons.lock),
                border: OutlineInputBorder(),
                suffixIcon: IconButton(
                  icon: Icon(
                    isPasswordVisible ? Icons.visibility : Icons.visibility_off,
                  ),
                  onPressed: () {
                    setState(() {
                      isPasswordVisible = !isPasswordVisible;
                    });
                  },
                ),
              ),
            ),
            SizedBox(height: 20),
            ElevatedButton(onPressed: _login, child: Text('Se connecter')),
          ],
        ),
      ),
    );
  }
}

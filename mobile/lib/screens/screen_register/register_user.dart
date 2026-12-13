import 'package:flutter/material.dart';
import 'package:mobil_cds49/main.dart';
import 'package:mobil_cds49/services/api/gestionUsr/usr_api.dart';
import 'package:mobil_cds49/screens/screen_login/log_user.dart'; // For navigation to login

// Ecran d'inscription pour les nouveaux utilisateurs
class RegistrationUtilisateur extends StatefulWidget {
  const RegistrationUtilisateur({super.key});
  @override
  State<RegistrationUtilisateur> createState() => _RegistrationUtilisateurState();
}

class _RegistrationUtilisateurState extends State<RegistrationUtilisateur> {
  final TextEditingController nomController = TextEditingController();
  final TextEditingController prenomController = TextEditingController();
  final TextEditingController emailController = TextEditingController();
  final TextEditingController dateNaissanceController = TextEditingController();
  final TextEditingController passwordController = TextEditingController();
  final TextEditingController confirmPasswordController = TextEditingController();
  bool isPasswordVisible = false;
  bool isConfirmPasswordVisible = false;

  String? _errorCode;
  String? _errorMessage;

  // Méthode pour sélectionner la date de naissance
  Future<void> _selectDate(BuildContext context) async {
    final DateTime? picked = await showDatePicker(
      context: context,
      initialDate: DateTime(2000),
      firstDate: DateTime(1900),
      lastDate: DateTime.now(),
    );
    if (picked != null) {
      setState(() {
        dateNaissanceController.text = "${picked.year}-${picked.month.toString().padLeft(2, '0')}-${picked.day.toString().padLeft(2, '0')}";
      });
    }
  }

  // Méthode pour gérer l'inscription de l'utilisateur
  void _register() async {
    String nom = nomController.text.trim();
    String prenom = prenomController.text.trim();
    String email = emailController.text.trim();
    String dateNaissance = dateNaissanceController.text;
    String password = passwordController.text;
    String confirmPassword = confirmPasswordController.text;

    setState(() {
      _errorCode = null;
      _errorMessage = null;
    });

    // Validation des champs
    if (nom.isEmpty || prenom.isEmpty || email.isEmpty || dateNaissance.isEmpty || password.isEmpty || confirmPassword.isEmpty) {
      setState(() {
        _errorCode = '400';
        _errorMessage = 'Veuillez remplir tous les champs';
      });
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('Veuillez remplir tous les champs'),
          backgroundColor: Color(0xFFD62828),
        )
      );
      return;
    }

    // Vérification de la correspondance des mots de passe
    if (password != confirmPassword) {
      setState(() {
        _errorCode = '400';
        _errorMessage = 'Les mots de passe ne correspondent pas';
      });
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('Les mots de passe ne correspondent pas'),
          backgroundColor: Color(0xFFD62828),
        )
      );
      return;
    }

    // Validation de la longueur du mot de passe
    if (password.length < 6) {
      setState(() {
        _errorCode = '400';
        _errorMessage = 'Le mot de passe doit contenir au moins 6 caractères';
      });
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('Le mot de passe doit contenir au moins 6 caractères'),
          backgroundColor: Color(0xFFD62828),
        )
      );
      return;
    }

    try {
      final result = await UsrApi().registerUser(nom, prenom, email, dateNaissance, password);
      
      // Vérifie que le widget est toujours actif avant d'utiliser context
      if (!mounted) return;

      if (result['success'] == true) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            content: Text(result['message'] ?? 'Inscription réussie !'),
            backgroundColor: Colors.green,
          ),
        );
        // Redirection vers la page de connexion ou l'accueil
        Navigator.pushReplacement(
          context,
          MaterialPageRoute(builder: (context) => MyHomePage(title: 'CDS 49')),
        );
      } else {
        setState(() {
          _errorCode = result['error_code'];
          _errorMessage = result['message'];
        });
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            content: Text(result['message'] ?? 'Échec de l\'inscription'),
            backgroundColor: Colors.red,
          )
        );
      }
    } catch (e) {
      setState(() {
        _errorCode = '500';
        _errorMessage = 'Erreur de connexion au serveur';
      });
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('Erreur de connexion au serveur'),
          backgroundColor: Colors.red,
        )
      );
    }
  }
  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Inscription'),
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
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(16.0),
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            // Boutons de navigation Login/Register
            Row(
              children: [
                Expanded(
                  child: OutlinedButton(
                    style: OutlinedButton.styleFrom(
                      padding: const EdgeInsets.symmetric(vertical: 12),
                      side: const BorderSide(color: Color(0xFFD62828)),
                    ),                    onPressed: () {
                      Navigator.pushReplacement(
                        context,
                        MaterialPageRoute(
                          builder: (context) => const LoginUtilisateur(),
                        ),
                      );
                    },
                    child: const Text(
                      'Connexion',
                      style: TextStyle(color: Color(0xFFD62828)),
                    ),
                  ),
                ),
                const SizedBox(width: 10),
                Expanded(
                  child: ElevatedButton(
                    style: ElevatedButton.styleFrom(
                      backgroundColor: Color(0xFFD62828),
                      padding: const EdgeInsets.symmetric(vertical: 12),
                    ),
                    onPressed: () {}, // Déjà sur la page d'inscription
                    child: const Text(
                      'Inscription',
                      style: TextStyle(color: Colors.white, fontWeight: FontWeight.bold),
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
                            _errorMessage ?? 'Une erreur est survenue',
                            style: TextStyle(color: Colors.red[700]),
                          ),
                        ],
                      ),
                    ),
                  ],
                ),
              ),
            // Champ de saisie pour le nom
            TextField(
              controller: nomController,
              decoration: const InputDecoration(
                labelText: 'Nom',
                prefixIcon: Icon(Icons.person),
                border: OutlineInputBorder(),
              ),
              textCapitalization: TextCapitalization.words,
            ),
            const SizedBox(height: 20),
            // Champ de saisie pour le prénom
            TextField(
              controller: prenomController,
              decoration: const InputDecoration(
                labelText: 'Prénom',
                prefixIcon: Icon(Icons.person_outline),
                border: OutlineInputBorder(),
              ),
              textCapitalization: TextCapitalization.words,
            ),
            const SizedBox(height: 20),
            // Champ de saisie pour l'email
            TextField(
              controller: emailController,
              decoration: const InputDecoration(
                labelText: 'Email',
                prefixIcon: Icon(Icons.email),
                border: OutlineInputBorder(),
              ),
              keyboardType: TextInputType.emailAddress,
            ),
            const SizedBox(height: 20),
            // Champ de saisie pour la date de naissance
            TextField(
              controller: dateNaissanceController,
              decoration: const InputDecoration(
                labelText: 'Date de naissance',
                prefixIcon: Icon(Icons.calendar_today),
                border: OutlineInputBorder(),
                hintText: 'AAAA-MM-JJ',
              ),
              readOnly: true,
              onTap: () => _selectDate(context),
            ),
            const SizedBox(height: 20),
            // Champ de saisie pour le mot de passe
            TextField(
              controller: passwordController,
              obscureText: !isPasswordVisible,
              decoration: InputDecoration(
                labelText: 'Mot de passe',
                prefixIcon: const Icon(Icons.lock),
                border: const OutlineInputBorder(),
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
            const SizedBox(height: 20),
            // Champ de saisie pour la confirmation du mot de passe
            TextField(
              controller: confirmPasswordController,
              obscureText: !isConfirmPasswordVisible,
              decoration: InputDecoration(
                labelText: 'Confirmer le mot de passe',
                prefixIcon: const Icon(Icons.lock_outline),
                border: const OutlineInputBorder(),
                suffixIcon: IconButton(
                  icon: Icon(
                    isConfirmPasswordVisible ? Icons.visibility : Icons.visibility_off,
                  ),
                  onPressed: () {
                    setState(() {
                      isConfirmPasswordVisible = !isConfirmPasswordVisible;
                    });
                  },
                ),
              ),
            ),
            const SizedBox(height: 30),
            ElevatedButton(
              onPressed: _register,
              style: ElevatedButton.styleFrom(
                minimumSize: const Size(double.infinity, 50),
              ),
              child: const Text('S\'inscrire'),
            ),
            const SizedBox(height: 10),
            TextButton(
              onPressed: () {
                Navigator.pop(context);
              },
              child: const Text('Déjà un compte ? Se connecter'),
            ),
          ],
        ),
      ),
    );
  }

  @override
  void dispose() {
    nomController.dispose();
    prenomController.dispose();
    emailController.dispose();
    dateNaissanceController.dispose();
    passwordController.dispose();
    confirmPasswordController.dispose();
    super.dispose();
  }
}
# Debug Erreur 500 - Inscription

## Problèmes corrigés ✅

1. **L'inscription n'appelait pas l'API** - Maintenant elle appelle `UsrApi.registerUser()`
2. **Pas de logging** - Ajout de `print()` pour tracer les requêtes/réponses
3. **Pas de gestion du token** - Le token retourné par l'API est maintenant sauvegardé automatiquement

## Comment déboguer l'erreur 500

### Étape 1: Vérifier les logs Flutter
Lors du test de l'inscription, regardez la console Dart:

```
Register Request URL: http://[votre-api]:9000/api/register
Register Request Body: {"nom":"...", "prenom":"...", ...}
Register Response Status: 500
Register Response Body: {...}
```

**Le `Register Response Body` contient le message d'erreur du serveur.**

### Étape 2: Causes possibles de l'erreur 500

#### 2.1 Format des données attendu par l'API
Vérifiez si votre backend attend:
- `date_naissance` (avec underscore) ou `dateNaissance` (camelCase)
- Le format de la date: `YYYY-MM-DD`? `DD-MM-YYYY`?

**Fix possible:** Dans `usr_api.dart`, modifier les clés si nécessaire:
```dart
{
  'nom': nom,
  'prenom': prenom,
  'email': email,
  'date_naissance': dateNaissance,  // ← Changer si votre API utilise autre format
  'password': password,
}
```

#### 2.2 Validation des données côté backend
Le serveur peut rejeter si:
- Prénom/Nom vides ou invalides
- Email invalide
- Date de naissance invalide (format ou âge)
- Mot de passe ne répond pas aux critères

**Fix possible:** Ajouter plus de validation côté client dans `inscription.dart`:
```dart
// Ajouter à la validation de _dateController
validator: (value) {
  if (value == null || value.isEmpty) return 'Date requise';
  // Vérifier que l'utilisateur a au moins 13 ans
  if (selectedDate != null) {
    final age = DateTime.now().difference(selectedDate!).inDays ~/ 365;
    if (age < 13) return 'Vous devez avoir au moins 13 ans';
  }
  return null;
}
```

#### 2.3 Conflits de base de données
- Vérifier si l'email existe déjà
- Contraintes d'unicité ou de clés étrangères

**Le code gère déjà le 409 (Conflict), mais le serveur envoie peut-être 500 au lieu de 409.**

#### 2.4 Erreur lors de la génération du token
L'utilisateur est créé en BD, mais la création du token échoue.

**Fix possible:** Vérifier la configuration JWT/token du backend

### Étape 3: Tester avec Postman

Testez l'API directement:

```
POST http://[votre-api]:9000/api/register
Content-Type: application/json

{
  "nom": "Dupont",
  "prenom": "Jean",
  "email": "jean.dupont@example.com",
  "date_naissance": "2000-01-15",
  "password": "TestPassword123"
}
```

Cela vous montrera exactement ce que le serveur retourne.

### Étape 4: Ajouter des logs côté backend

Si vous avez accès au serveur, ajoutez des logs:

```javascript
// Express.js exemple
app.post('/api/register', (req, res) => {
  console.log('Register request:', req.body);
  // ... votre logique ...
  try {
    // ... création utilisateur ...
    console.log('User created successfully');
  } catch (error) {
    console.error('Registration error:', error);
    return res.status(500).json({ message: error.message });
  }
});
```

## Prochaines étapes

1. **Lancez l'app** et essayez l'inscription
2. **Copiez les logs** de la console Dart (surtout le `Register Response Body`)
3. **Identifiez** si le problème vient du format, validation ou génération de token
4. **Adaptez** le code selon le message d'erreur exact

## Fichiers modifiés

- `lib/screens/screen_inscription/inscription.dart` - Appel à l'API + gestion des erreurs
- `lib/services/api/gestionUsr/usr_api.dart` - Meilleur logging + gestion du token

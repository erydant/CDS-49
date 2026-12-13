class Cours {
  final DateTime heureDebut;
  final String lieuRdv;
  final Voiture voiture;
  final Moniteur moniteur;

  Cours({
    required this.heureDebut,
    required this.lieuRdv,
    required this.voiture,
    required this.moniteur,
  });

  factory Cours.fromJson(Map<String, dynamic> json) {
    return Cours(
      heureDebut: DateTime.parse(json['heuredebut'] as String),
      lieuRdv: json['lieurdv'] as String,
      voiture: Voiture.fromJson(json['voiture'] as Map<String, dynamic>),
      moniteur: Moniteur.fromJson(json['moniteur'] as Map<String, dynamic>),
    );
  }
}

class Voiture {
  final String designation;
  final String immatriculation;
  final bool manuel;

  Voiture({
    required this.designation,
    required this.immatriculation,
    required this.manuel,
  });

  factory Voiture.fromJson(Map<String, dynamic> json) {
    return Voiture(
      designation: json['designation'] as String,
      immatriculation: json['immatriculation'] as String,
      manuel: json['manuel'] as bool,
    );
  }
}

class Moniteur {
  final String prenom;
  final String nom;

  Moniteur({
    required this.prenom,
    required this.nom,
  });

  factory Moniteur.fromJson(Map<String, dynamic> json) {
    return Moniteur(
      prenom: json['prenom'] as String,
      nom: json['nom'] as String,
    );
  }
}

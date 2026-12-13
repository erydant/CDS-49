class User {
  final int ideleve;
  final String? nomeleve;
  final String? prenomeleve;
  final String? datedenaissanceleve;
  final String? emaileleve;

  User({
    required this.ideleve,
    required this.nomeleve,
    required this.prenomeleve, 
    required this.datedenaissanceleve,
    required this.emaileleve  
  });

  factory User.fromJson(Map<String, dynamic> json) {
    return User(
      ideleve: json['ideleve'],
      nomeleve: json['nomeleve'],
      prenomeleve: json['prenomeleve'],
      datedenaissanceleve: json['datenaissanceeleve'],
      emaileleve: json['emaileleve'],      
    );
  }
}
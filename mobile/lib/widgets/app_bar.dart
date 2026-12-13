import 'package:flutter/material.dart';

class AppBarPrincipal extends AppBar {
  /// Custom AppBar avec logo CDS49
  AppBarPrincipal({
    super.key,
    List<Widget> actions = const [],  }) : super(
    backgroundColor: null, // Utilisera le thème
    title: Image.asset(
      'assets/images/logocds49.png',
      width: 50,
      height: 50,
      fit: BoxFit.cover,
    ),
    actions: actions,
  );
}
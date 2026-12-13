import 'package:shared_preferences/shared_preferences.dart';

class GameSettingsService {
  static const String _gameToggleKey = 'enable_micro_game';

  // Get the game toggle preference
  static Future<bool> isGameEnabled() async {
    final prefs = await SharedPreferences.getInstance();
    return prefs.getBool(_gameToggleKey) ?? false; // Default: disabled
  }

  // Set the game toggle preference
  static Future<void> setGameEnabled(bool enabled) async {
    final prefs = await SharedPreferences.getInstance();
    await prefs.setBool(_gameToggleKey, enabled);
  }

  // Toggle the game preference
  static Future<bool> toggleGame() async {
    final prefs = await SharedPreferences.getInstance();
    final currentValue = prefs.getBool(_gameToggleKey) ?? false;
    await prefs.setBool(_gameToggleKey, !currentValue);
    return !currentValue;
  }
}

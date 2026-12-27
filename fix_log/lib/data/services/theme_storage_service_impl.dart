import 'package:shared_preferences/shared_preferences.dart';

import 'theme_storage_service.dart';

class ThemeStorageServiceImpl implements ThemeStorageService {
  static const _themeModeKey = 'theme_mode';

  @override
  Future<String?> readThemeModeCode() async {
    final preferences = await SharedPreferences.getInstance();
    return preferences.getString(_themeModeKey);
  }

  @override
  Future<void> writeThemeModeCode(String themeModeCode) async {
    final preferences = await SharedPreferences.getInstance();
    await preferences.setString(_themeModeKey, themeModeCode);
  }
}

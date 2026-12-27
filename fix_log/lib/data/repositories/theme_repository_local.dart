import '../../domain/models/app_theme_mode.dart';
import '../../domain/repositories/theme_repository.dart';
import '../services/theme_storage_service.dart';

class ThemeRepositoryLocal implements ThemeRepository {
  ThemeRepositoryLocal(this._themeStorageService);

  final ThemeStorageService _themeStorageService;

  @override
  Future<AppThemeMode> getThemeMode() async {
    final savedCode = await _themeStorageService.readThemeModeCode();
    return AppThemeMode.values.firstWhere(
      (themeMode) => themeMode.code == savedCode,
      orElse: () => AppThemeMode.system,
    );
  }

  @override
  Future<void> saveThemeMode(AppThemeMode themeMode) {
    return _themeStorageService.writeThemeModeCode(themeMode.code);
  }
}

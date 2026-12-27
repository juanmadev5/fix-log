abstract class ThemeStorageService {
  Future<String?> readThemeModeCode();
  Future<void> writeThemeModeCode(String themeModeCode);
}

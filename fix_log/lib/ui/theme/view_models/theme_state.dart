import '../../../domain/models/app_theme_mode.dart';

sealed class ThemeState {
  const ThemeState(this.themeMode);

  final AppThemeMode themeMode;

  bool get isDark => themeMode == AppThemeMode.dark;
}

final class ThemeLoading extends ThemeState {
  const ThemeLoading() : super(AppThemeMode.system);
}

final class ThemeSelected extends ThemeState {
  const ThemeSelected(super.themeMode);
}

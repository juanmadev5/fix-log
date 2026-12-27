import 'package:flutter_bloc/flutter_bloc.dart';

import '../../../domain/models/app_theme_mode.dart';
import '../../../domain/repositories/theme_repository.dart';
import 'theme_state.dart';

class ThemeCubit extends Cubit<ThemeState> {
  ThemeCubit(this._themeRepository) : super(const ThemeLoading());

  final ThemeRepository _themeRepository;

  Future<void> load() async {
    final savedThemeMode = await _themeRepository.getThemeMode();
    // A choice made while loading wins over the saved one.
    if (isClosed || state is ThemeSelected) return;

    emit(ThemeSelected(savedThemeMode));
  }

  Future<void> toggle() async {
    final nextThemeMode = state.isDark ? AppThemeMode.light : AppThemeMode.dark;
    emit(ThemeSelected(nextThemeMode));
    await _themeRepository.saveThemeMode(nextThemeMode);
  }
}

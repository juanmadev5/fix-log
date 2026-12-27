import 'package:google_fonts/google_fonts.dart';
import 'package:material_ui/material_ui.dart';

import 'app_dimensions.dart';

abstract final class AppTheme {
  static const _seed = Color(0xFF00B4DB);

  static ThemeData get light => _build(Brightness.light);
  static ThemeData get dark => _build(Brightness.dark);

  static ThemeData _build(Brightness brightness) {
    final isDark = brightness == Brightness.dark;
    final colorScheme = ColorScheme.fromSeed(
      seedColor: _seed,
      brightness: brightness,
    );

    const radius = BorderRadius.all(
      Radius.circular(AppDimensions.radiusControl),
    );

    OutlineInputBorder border(
      Color color, {
      double width = AppDimensions.strokeDefault,
    }) => OutlineInputBorder(
      borderRadius: radius,
      borderSide: BorderSide(color: color, width: width),
    );

    return ThemeData(
      useMaterial3: true,
      brightness: brightness,
      colorScheme: colorScheme,
      fontFamily: GoogleFonts.inter().fontFamily,
      navigationBarTheme: NavigationBarThemeData(
        height: AppDimensions.navigationBarHeight,
        labelTextStyle: WidgetStateProperty.resolveWith((states) {
          return GoogleFonts.inter(
            fontSize: AppDimensions.fontChip,
            fontWeight: states.contains(WidgetState.selected)
                ? FontWeight.w600
                : FontWeight.w400,
          );
        }),
      ),
      elevatedButtonTheme: ElevatedButtonThemeData(
        style: ElevatedButton.styleFrom(
          padding: const EdgeInsets.symmetric(
            horizontal: AppDimensions.spacing2xl,
            vertical: AppDimensions.cardPadding,
          ),
          shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(AppDimensions.radiusControl),
          ),
          textStyle: GoogleFonts.inter(
            fontSize: AppDimensions.fontBody,
            fontWeight: FontWeight.w600,
          ),
        ),
      ),
      inputDecorationTheme: InputDecorationTheme(
        filled: true,
        contentPadding: const EdgeInsets.symmetric(
          horizontal: AppDimensions.spacingXl,
          vertical: AppDimensions.cardPadding,
        ),
        border: border(colorScheme.primary),
        enabledBorder: border(colorScheme.primary),
        focusedBorder: border(
          colorScheme.primary,
          width: AppDimensions.strokeStrong,
        ),
        errorBorder: border(colorScheme.error),
        focusedErrorBorder: border(
          colorScheme.error,
          width: AppDimensions.strokeStrong,
        ),
        floatingLabelBehavior: FloatingLabelBehavior.auto,
      ),
      cardTheme: CardThemeData(
        elevation: AppDimensions.elevationNone,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(AppDimensions.radiusCard),
        ),
        margin: const EdgeInsets.symmetric(vertical: AppDimensions.spacingXs),
      ),
      snackBarTheme: SnackBarThemeData(
        behavior: SnackBarBehavior.floating,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(AppDimensions.radiusControl),
        ),
      ),
      popupMenuTheme: PopupMenuThemeData(
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(AppDimensions.radiusControl),
        ),
        elevation: AppDimensions.elevationMenu,
        textStyle: GoogleFonts.inter(fontSize: AppDimensions.fontBody),
      ),
      appBarTheme: AppBarTheme(
        elevation: AppDimensions.elevationNone,
        scrolledUnderElevation: AppDimensions.elevationScrolled,
        titleTextStyle: GoogleFonts.inter(
          fontSize: AppDimensions.fontAppBar,
          fontWeight: FontWeight.w600,
          color: isDark ? Colors.white : Colors.black87,
        ),
      ),
    );
  }
}

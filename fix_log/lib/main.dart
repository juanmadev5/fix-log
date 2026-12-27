import 'package:flutter/foundation.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:material_ui/material_ui.dart';
import 'package:window_manager/window_manager.dart';

import 'config/dependencies.dart';
import 'domain/models/app_theme_mode.dart';
import 'routing/app_router.dart';
import 'ui/core/strings.dart';
import 'ui/core/theme/app_theme.dart';
import 'ui/theme/view_models/theme_cubit.dart';
import 'ui/theme/view_models/theme_state.dart';
import 'utils/error_boundary.dart';

const _minWindowSize = Size(380, 640);
const _maxWindowSize = Size(1280, 900);

Future<void> main() async {
  WidgetsFlutterBinding.ensureInitialized();
  setupErrorBoundary();
  await _setupDesktopWindow();
  setupDependencies();

  runApp(FixLogApp(router: buildAppRouter()));
}

Future<void> _setupDesktopWindow() async {
  final isDesktop =
      defaultTargetPlatform == TargetPlatform.windows ||
      defaultTargetPlatform == TargetPlatform.linux;
  if (kIsWeb || !isDesktop) return;

  await windowManager.ensureInitialized();
  await windowManager.setMinimumSize(_minWindowSize);
  await windowManager.setMaximumSize(_maxWindowSize);
  await windowManager.setMaximizable(true);
}

class FixLogApp extends StatelessWidget {
  const FixLogApp({super.key, required this.router});

  final RouterConfig<Object> router;

  @override
  Widget build(BuildContext context) {
    return BlocProvider(
      create: (_) => getIt<ThemeCubit>()..load(),
      child: BlocBuilder<ThemeCubit, ThemeState>(
        builder: (_, state) => MaterialApp.router(
          debugShowCheckedModeBanner: false,
          title: AppStrings.appTitle,
          theme: AppTheme.light,
          darkTheme: AppTheme.dark,
          themeMode: switch (state.themeMode) {
            AppThemeMode.system => ThemeMode.system,
            AppThemeMode.light => ThemeMode.light,
            AppThemeMode.dark => ThemeMode.dark,
          },
          routerConfig: router,
        ),
      ),
    );
  }
}

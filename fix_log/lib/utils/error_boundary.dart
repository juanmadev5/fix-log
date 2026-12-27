import 'package:flutter/foundation.dart';
import 'package:flutter/widgets.dart';

import '../ui/core/widgets/fallback_error_view.dart';
import 'app_logger.dart';

/// Wires Flutter's global error hooks so the app never shows a blank/frozen
/// screen or crashes silently.
void setupErrorBoundary() {
  FlutterError.onError = (details) {
    appLogger.e(
      'Unhandled Flutter error',
      error: details.exception,
      stackTrace: details.stack,
    );
    FlutterError.presentError(details);
  };

  PlatformDispatcher.instance.onError = (error, stackTrace) {
    appLogger.e('Unhandled async error', error: error, stackTrace: stackTrace);
    return true;
  };

  if (kReleaseMode) {
    ErrorWidget.builder = (_) => const FallbackErrorView();
  }
}

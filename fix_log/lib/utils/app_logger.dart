import 'package:flutter/foundation.dart';
import 'package:logger/logger.dart';

final appLogger = Logger(
  // The default filter discards every level in release builds, errors included.
  filter: ProductionFilter(),
  printer: SimplePrinter(colors: false),
  level: kReleaseMode ? Level.warning : Level.debug,
);

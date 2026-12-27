import 'package:get_it/get_it.dart';

import 'api_client_module.dart';
import 'auth_module.dart';
import 'customers_module.dart';
import 'expenses_module.dart';
import 'home_module.dart';
import 'reports_module.dart';
import 'theme_module.dart';

final getIt = GetIt.instance;

void setupDependencies() {
  registerApiClientModule(getIt);
  registerThemeModule(getIt);
  registerAuthModule(getIt);
  registerHomeModule(getIt);
  registerCustomersModule(getIt);
  registerExpensesModule(getIt);
  registerReportsModule(getIt);
}

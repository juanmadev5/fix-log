import 'package:get_it/get_it.dart';

import '../domain/repositories/auth_repository.dart';
import '../ui/home/view_models/home_cubit.dart';

void registerHomeModule(GetIt getIt) {
  getIt.registerFactory(() => HomeCubit(getIt<AuthRepository>()));
}

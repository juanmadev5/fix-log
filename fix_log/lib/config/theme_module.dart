import 'package:get_it/get_it.dart';

import '../data/repositories/theme_repository_local.dart';
import '../data/services/theme_storage_service.dart';
import '../data/services/theme_storage_service_impl.dart';
import '../domain/repositories/theme_repository.dart';
import '../ui/theme/view_models/theme_cubit.dart';

void registerThemeModule(GetIt getIt) {
  getIt
    ..registerLazySingleton<ThemeStorageService>(ThemeStorageServiceImpl.new)
    ..registerLazySingleton<ThemeRepository>(
      () => ThemeRepositoryLocal(getIt<ThemeStorageService>()),
    )
    ..registerFactory(() => ThemeCubit(getIt<ThemeRepository>()));
}

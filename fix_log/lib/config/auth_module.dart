import 'package:dio/dio.dart';
import 'package:get_it/get_it.dart';

import '../data/repositories/auth_repository_remote.dart';
import '../data/services/auth_api_service.dart';
import '../data/services/auth_api_service_impl.dart';
import '../domain/repositories/auth_repository.dart';
import '../ui/auth/view_models/login_cubit.dart';
import '../ui/auth/view_models/register_cubit.dart';

void registerAuthModule(GetIt getIt) {
  getIt
    ..registerLazySingleton<AuthApiService>(
      () => AuthApiServiceImpl(getIt<Dio>()),
    )
    ..registerLazySingleton<AuthRepository>(
      () => AuthRepositoryRemote(getIt<AuthApiService>()),
    )
    ..registerFactory(() => LoginCubit(getIt<AuthRepository>()))
    ..registerFactory(() => RegisterCubit(getIt<AuthRepository>()));
}

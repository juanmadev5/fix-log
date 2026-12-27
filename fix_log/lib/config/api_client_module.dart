import 'package:dio/dio.dart';
import 'package:get_it/get_it.dart';

import '../data/services/api_client.dart';
import '../domain/repositories/auth_repository.dart';

void registerApiClientModule(GetIt getIt) {
  getIt.registerLazySingleton<Dio>(
    () => createApiClient(
      readAccessToken: () => getIt<AuthRepository>().session?.accessToken,
      onSessionRejected: () => getIt<AuthRepository>().logout(),
    ),
  );
}

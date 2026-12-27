import 'package:dio/dio.dart';
import 'package:get_it/get_it.dart';

import '../data/repositories/customer_repository_remote.dart';
import '../data/services/customers_api_service.dart';
import '../data/services/customers_api_service_impl.dart';
import '../domain/repositories/customer_repository.dart';
import '../ui/customers/view_models/customer_form_cubit.dart';
import '../ui/customers/view_models/customers_cubit.dart';

void registerCustomersModule(GetIt getIt) {
  getIt
    ..registerLazySingleton<CustomersApiService>(
      () => CustomersApiServiceImpl(getIt<Dio>()),
    )
    ..registerLazySingleton<CustomerRepository>(
      () => CustomerRepositoryRemote(getIt<CustomersApiService>()),
    )
    ..registerFactory(() => CustomersCubit(getIt<CustomerRepository>()))
    ..registerFactory(() => CustomerFormCubit(getIt<CustomerRepository>()));
}

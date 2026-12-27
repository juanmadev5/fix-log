import 'package:dio/dio.dart';
import 'package:get_it/get_it.dart';

import '../data/repositories/report_repository_remote.dart';
import '../data/services/reports_api_service.dart';
import '../data/services/reports_api_service_impl.dart';
import '../domain/repositories/customer_repository.dart';
import '../domain/repositories/report_repository.dart';
import '../ui/reports/view_models/report_form_cubit.dart';
import '../ui/reports/view_models/reports_cubit.dart';

void registerReportsModule(GetIt getIt) {
  getIt
    ..registerLazySingleton<ReportsApiService>(
      () => ReportsApiServiceImpl(getIt<Dio>()),
    )
    ..registerLazySingleton<ReportRepository>(
      () => ReportRepositoryRemote(getIt<ReportsApiService>()),
    )
    ..registerFactory(() => ReportsCubit(getIt<ReportRepository>()))
    ..registerFactory(
      () => ReportFormCubit(
        getIt<ReportRepository>(),
        getIt<CustomerRepository>(),
      ),
    );
}

import 'package:dio/dio.dart';
import 'package:get_it/get_it.dart';

import '../data/repositories/expense_repository_remote.dart';
import '../data/services/expenses_api_service.dart';
import '../data/services/expenses_api_service_impl.dart';
import '../domain/repositories/expense_repository.dart';
import '../ui/expenses/view_models/expense_form_cubit.dart';
import '../ui/expenses/view_models/expenses_cubit.dart';

void registerExpensesModule(GetIt getIt) {
  getIt
    ..registerLazySingleton<ExpensesApiService>(
      () => ExpensesApiServiceImpl(getIt<Dio>()),
    )
    ..registerLazySingleton<ExpenseRepository>(
      () => ExpenseRepositoryRemote(getIt<ExpensesApiService>()),
    )
    ..registerFactory(() => ExpensesCubit(getIt<ExpenseRepository>()))
    ..registerFactory(() => ExpenseFormCubit(getIt<ExpenseRepository>()));
}

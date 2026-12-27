import 'dart:async';

import 'package:flutter/foundation.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';

import '../config/dependencies.dart';
import '../domain/models/customer.dart';
import '../domain/models/expense.dart';
import '../domain/models/report.dart';
import '../domain/repositories/auth_repository.dart';
import '../ui/auth/view_models/login_cubit.dart';
import '../ui/auth/view_models/register_cubit.dart';
import '../ui/auth/widgets/login_screen.dart';
import '../ui/auth/widgets/register_screen.dart';
import '../ui/customers/view_models/customer_form_cubit.dart';
import '../ui/customers/view_models/customers_cubit.dart';
import '../ui/customers/widgets/customer_form_screen.dart';
import '../ui/expenses/view_models/expense_form_cubit.dart';
import '../ui/expenses/view_models/expenses_cubit.dart';
import '../ui/expenses/widgets/expense_form_screen.dart';
import '../ui/home/view_models/home_cubit.dart';
import '../ui/home/widgets/home_screen.dart';
import '../ui/reports/view_models/report_form_cubit.dart';
import '../ui/reports/view_models/reports_cubit.dart';
import '../ui/reports/widgets/report_form_screen.dart';
import 'route_paths.dart';

/// Makes GoRouter re-evaluate `redirect` on every event of a stream.
class _StreamListenable extends ChangeNotifier {
  _StreamListenable(Stream<dynamic> stream) {
    _subscription = stream.listen((_) => notifyListeners());
  }

  late final StreamSubscription<dynamic> _subscription;

  @override
  void dispose() {
    _subscription.cancel();
    super.dispose();
  }
}

GoRouter buildAppRouter() {
  final authRepository = getIt<AuthRepository>();

  return GoRouter(
    initialLocation: RoutePaths.login,
    refreshListenable: _StreamListenable(authRepository.sessionChanges),
    redirect: (_, state) {
      final isLoggedIn = authRepository.session != null;
      final isOnAuthScreen =
          state.matchedLocation == RoutePaths.login ||
          state.matchedLocation == RoutePaths.register;

      if (!isLoggedIn && !isOnAuthScreen) return RoutePaths.login;
      if (isLoggedIn && isOnAuthScreen) return RoutePaths.home;
      return null;
    },
    routes: [
      GoRoute(
        path: RoutePaths.login,
        builder: (_, _) => BlocProvider(
          create: (_) => getIt<LoginCubit>(),
          child: const LoginScreen(),
        ),
      ),
      GoRoute(
        path: RoutePaths.register,
        builder: (_, _) => BlocProvider(
          create: (_) => getIt<RegisterCubit>(),
          child: const RegisterScreen(),
        ),
      ),
      GoRoute(
        path: RoutePaths.home,
        builder: (_, _) => MultiBlocProvider(
          providers: [
            BlocProvider(create: (_) => getIt<HomeCubit>()),
            BlocProvider(
              create: (_) => getIt<CustomersCubit>()..load(),
              lazy: false,
            ),
            BlocProvider(
              create: (_) => getIt<ExpensesCubit>()..load(),
              lazy: false,
            ),
            BlocProvider(
              create: (_) => getIt<ReportsCubit>()..load(),
              lazy: false,
            ),
          ],
          child: const HomeScreen(),
        ),
      ),
      for (final path in [RoutePaths.customerNew, RoutePaths.customerEdit])
        GoRoute(
          path: path,
          builder: (_, state) => BlocProvider(
            create: (_) => getIt<CustomerFormCubit>(),
            child: CustomerFormScreen(customer: state.extra as Customer?),
          ),
        ),
      for (final path in [RoutePaths.expenseNew, RoutePaths.expenseEdit])
        GoRoute(
          path: path,
          builder: (_, state) => BlocProvider(
            create: (_) => getIt<ExpenseFormCubit>(),
            child: ExpenseFormScreen(expense: state.extra as Expense?),
          ),
        ),
      for (final path in [RoutePaths.reportNew, RoutePaths.reportEdit])
        GoRoute(
          path: path,
          builder: (_, state) => BlocProvider(
            create: (_) => getIt<ReportFormCubit>()..loadCustomers(),
            child: ReportFormScreen(report: state.extra as Report?),
          ),
        ),
    ],
  );
}

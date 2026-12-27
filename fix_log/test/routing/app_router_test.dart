import 'dart:async';

import 'package:fix_log/config/dependencies.dart';
import 'package:fix_log/domain/models/app_theme_mode.dart';
import 'package:fix_log/domain/models/customer.dart';
import 'package:fix_log/domain/models/user_session.dart';
import 'package:fix_log/domain/repositories/auth_repository.dart';
import 'package:fix_log/domain/repositories/customer_repository.dart';
import 'package:fix_log/domain/repositories/expense_repository.dart';
import 'package:fix_log/domain/repositories/report_repository.dart';
import 'package:fix_log/domain/repositories/theme_repository.dart';
import 'package:fix_log/main.dart';
import 'package:fix_log/routing/app_router.dart';
import 'package:fix_log/ui/core/strings.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:mocktail/mocktail.dart';

class _MockAuthRepository extends Mock implements AuthRepository {}

class _MockThemeRepository extends Mock implements ThemeRepository {}

class _MockCustomerRepository extends Mock implements CustomerRepository {}

class _MockExpenseRepository extends Mock implements ExpenseRepository {}

class _MockReportRepository extends Mock implements ReportRepository {}

Customer _customerNamed(String name) {
  return Customer(id: 1, name: name, email: 'c@test.com', phoneNumber: '123');
}

void main() {
  late StreamController<UserSession?> sessionChanges;
  late _MockAuthRepository authRepository;
  late _MockCustomerRepository customerRepository;

  void changeSession(UserSession? session) {
    when(() => authRepository.session).thenReturn(session);
    sessionChanges.add(session);
  }

  setUp(() {
    sessionChanges = StreamController.broadcast();
    authRepository = _MockAuthRepository();
    customerRepository = _MockCustomerRepository();
    final themeRepository = _MockThemeRepository();
    final expenseRepository = _MockExpenseRepository();
    final reportRepository = _MockReportRepository();
    when(() => authRepository.sessionChanges)
        .thenAnswer((_) => sessionChanges.stream);
    when(() => authRepository.session).thenReturn(null);
    when(themeRepository.getThemeMode)
        .thenAnswer((_) async => AppThemeMode.light);
    when(expenseRepository.fetchExpenses).thenAnswer((_) async => []);
    when(reportRepository.fetchReports).thenAnswer((_) async => []);

    setupDependencies();
    getIt
      ..allowReassignment = true
      ..registerSingleton<AuthRepository>(authRepository)
      ..registerSingleton<ThemeRepository>(themeRepository)
      ..registerSingleton<CustomerRepository>(customerRepository)
      ..registerSingleton<ExpenseRepository>(expenseRepository)
      ..registerSingleton<ReportRepository>(reportRepository);
  });

  tearDown(() async {
    await getIt.reset();
    await sessionChanges.close();
  });

  group('given a logged-in user', () {
    group('when the session ends', () {
      testWidgets('then returns to the login screen', (tester) async {
        // Given
        when(customerRepository.fetchCustomers)
            .thenAnswer((_) async => [_customerNamed('Ana')]);
        await tester.pumpWidget(FixLogApp(router: buildAppRouter()));
        changeSession(const UserSession(accessToken: 'a', email: 'a@test.com'));
        await tester.pumpAndSettle();
        expect(find.text('Ana'), findsOneWidget);

        // When
        changeSession(null);
        await tester.pumpAndSettle();

        // Then
        expect(find.text(AppStrings.welcome), findsOneWidget);
        expect(find.text('Ana'), findsNothing);
      });
    });

    group('when another user logs in afterwards', () {
      testWidgets('then shows only the data of the new user', (tester) async {
        // Given
        when(customerRepository.fetchCustomers)
            .thenAnswer((_) async => [_customerNamed('Ana')]);
        await tester.pumpWidget(FixLogApp(router: buildAppRouter()));
        changeSession(const UserSession(accessToken: 'a', email: 'a@test.com'));
        await tester.pumpAndSettle();
        changeSession(null);
        await tester.pumpAndSettle();
        when(customerRepository.fetchCustomers)
            .thenAnswer((_) async => [_customerNamed('Beto')]);

        // When
        changeSession(const UserSession(accessToken: 'b', email: 'b@test.com'));
        await tester.pumpAndSettle();

        // Then
        expect(find.text('Beto'), findsOneWidget);
        expect(find.text('Ana'), findsNothing);
      });
    });
  });
}

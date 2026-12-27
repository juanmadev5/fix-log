import 'package:fix_log/config/dependencies.dart';
import 'package:fix_log/domain/models/app_exceptions.dart';
import 'package:fix_log/domain/models/customer.dart';
import 'package:fix_log/domain/models/expense.dart';
import 'package:fix_log/domain/models/report.dart';
import 'package:fix_log/domain/repositories/auth_repository.dart';
import 'package:fix_log/domain/repositories/customer_repository.dart';
import 'package:fix_log/domain/repositories/expense_repository.dart';
import 'package:fix_log/domain/repositories/report_repository.dart';
import 'package:flutter_test/flutter_test.dart';

const _password = 'Password123!';
const _skipReason = 'The API is not running. Start it: docker compose up -d';

/// Exercises the real data layer against the API that Compose starts.
void main() {
  late AuthRepository authRepository;
  late CustomerRepository customerRepository;
  late ExpenseRepository expenseRepository;
  late ReportRepository reportRepository;
  late String email;
  late bool isApiRunning;

  setUpAll(() async {
    setupDependencies();
    authRepository = getIt<AuthRepository>();
    customerRepository = getIt<CustomerRepository>();
    expenseRepository = getIt<ExpenseRepository>();
    reportRepository = getIt<ReportRepository>();
    email = 'test${DateTime.now().microsecondsSinceEpoch}@example.test';
    try {
      await authRepository.register(email, _password);
      isApiRunning = true;
    } on NetworkUnavailableException {
      isApiRunning = false;
    }
  });

  tearDownAll(getIt.reset);

  void testAgainstApi(String description, Future<void> Function() body) {
    test(description, () async {
      if (!isApiRunning) {
        markTestSkipped(_skipReason);
        return;
      }
      await body();
    });
  }

  group('given a registered user', () {
    group('when logging out and in again', () {
      testAgainstApi('then opens a new session', () async {
        // Given
        expect(authRepository.session?.email, email);

        // When
        authRepository.logout();
        await authRepository.login(email, _password);

        // Then
        expect(authRepository.session?.accessToken, isNotEmpty);
      });
    });

    group('when creating, updating, and deleting a customer', () {
      testAgainstApi('then the API keeps each change', () async {
        // Given
        final customer = await customerRepository.createCustomer(
          'Ana',
          email,
          '12345',
        );

        // When
        await customerRepository.updateCustomer(
          Customer(
            id: customer.id,
            name: 'Updated',
            email: email,
            phoneNumber: '67890',
          ),
        );
        final savedCustomers = await customerRepository.fetchCustomers();
        await customerRepository.deleteCustomer(customer.id);

        // Then
        expect(savedCustomers.single.name, 'Updated');
        expect(savedCustomers.single.phoneNumber, '67890');
        expect(await customerRepository.fetchCustomers(), isEmpty);
      });
    });

    group('when creating, updating, and deleting a report', () {
      testAgainstApi('then the API keeps each change', () async {
        // Given
        final date = DateTime(2026, 12, 11);
        final customer = await customerRepository.createCustomer(
          'Ana',
          email,
          '12345',
        );
        final report = await reportRepository.createReport(
          customer.id,
          date,
          'Repair',
          false,
          false,
          10,
        );

        // When
        await reportRepository.updateReport(
          Report(
            id: report.id,
            customerId: customer.id,
            date: date,
            details: 'Ready',
            isCompleted: true,
            isPaid: true,
            cost: 12.5,
          ),
        );
        final savedReports = await reportRepository.fetchReports();
        await reportRepository.deleteReport(report.id);
        await customerRepository.deleteCustomer(customer.id);

        // Then
        expect(savedReports.single.id, report.id);
        expect(savedReports.single.customerId, customer.id);
        expect(savedReports.single.date, date);
        expect(savedReports.single.details, 'Ready');
        expect(savedReports.single.isCompleted, isTrue);
        expect(savedReports.single.isPaid, isTrue);
        expect(savedReports.single.cost, 12.5);
        expect(await reportRepository.fetchReports(), isEmpty);
      });
    });

    group('when creating, updating, and deleting an expense', () {
      testAgainstApi('then the API keeps each change', () async {
        // Given
        final expense = await expenseRepository.createExpense(
          'Part',
          'Cable',
          2.5,
          2,
        );

        // When
        await expenseRepository.updateExpense(
          Expense(
            id: expense.id,
            title: 'Parts',
            details: 'Cable',
            price: 3.5,
            quantity: 3,
          ),
        );
        final savedExpenses = await expenseRepository.fetchExpenses();
        await expenseRepository.deleteExpense(expense.id);

        // Then
        expect(savedExpenses.single.total, 10.5);
        expect(await expenseRepository.fetchExpenses(), isEmpty);
      });
    });

    group('when creating a customer without a phone number', () {
      testAgainstApi('then reports the invalid field', () async {
        // Given
        const missingPhoneNumber = '';

        // When
        final creation = customerRepository.createCustomer(
          'Ana',
          email,
          missingPhoneNumber,
        );

        // Then
        await expectLater(
          creation,
          throwsA(
            isA<ValidationException>().having(
              (exception) => exception.fieldErrorCodes,
              'fieldErrorCodes',
              {'phoneNumber': 'REQUIRED'},
            ),
          ),
        );
      });
    });
  });

  group('given nobody is logged in', () {
    group('when listing customers', () {
      testAgainstApi('then throws SessionExpiredException', () async {
        // Given
        authRepository.logout();

        // When
        final listing = customerRepository.fetchCustomers();

        // Then
        await expectLater(listing, throwsA(isA<SessionExpiredException>()));
      });
    });
  });
}

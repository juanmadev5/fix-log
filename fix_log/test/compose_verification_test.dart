import 'package:flutter_test/flutter_test.dart';
import 'package:fix_log/data/network/api_client.dart';
import 'package:fix_log/data/repositories/auth_repository_impl.dart';
import 'package:fix_log/data/services/auth_remote_data_source_http.dart';
import 'package:fix_log/data/services/customer_remote_data_source_http.dart';
import 'package:fix_log/data/services/expense_remote_data_source_http.dart';
import 'package:fix_log/data/services/report_remote_data_source_http.dart';
import 'package:fix_log/domain/exceptions/app_exception.dart';
import 'package:fix_log/domain/models/customer.dart';
import 'package:fix_log/domain/models/expense.dart';
import 'package:fix_log/domain/models/report.dart';

void main() {
  test('Flutter data layer round-trips through the Compose API', () async {
    final client = ApiClient();
    final auth = AuthRepositoryImpl(AuthRemoteDataSourceHttp(client), client);
    final customers = CustomerRemoteDataSourceHttp(client);
    final expenses = ExpenseRemoteDataSourceHttp(client);
    final reports = ReportRemoteDataSourceHttp(client);
    final email = 'test${DateTime.now().microsecondsSinceEpoch}@example.test';
    expect((await auth.register(email, 'Password123!')).email, email);
    auth.logout();
    expect((await auth.login(email, 'Password123!')).token, isNotEmpty);
    final customer = await customers.createCustomer('Ana', email, '12345');
    await customers.updateCustomer(
      Customer(
        id: customer.id,
        name: 'Updated',
        email: email,
        phoneNumber: '67890',
      ),
    );
    final date = DateTime.utc(2026, 12, 11);
    final report = await reports.createReport(
      customer.id,
      date,
      'Repair',
      false,
      false,
      10,
    );
    await reports.updateReport(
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
    final saved = (await customers.fetchCustomers()).single;
    expect(saved.name, 'Updated');
    expect(saved.phoneNumber, '67890');
    expect(saved.reports.single.id, report.id);
    expect(saved.reports.single.cost, 12.5);
    expect(saved.reports.single.isPaid, isTrue);
    expect((await reports.fetchReports()).single.details, 'Ready');
    final expense = await expenses.createExpense('Part', 'Cable', 2.5, 2);
    await expenses.updateExpense(
      Expense(
        id: expense.id,
        title: 'Parts',
        details: 'Cable',
        price: 3.5,
        quantity: 3,
      ),
    );
    expect((await expenses.fetchExpenses()).single.total, 10.5);
    await expectLater(
      customers.createCustomer('Ana', email, ''),
      throwsA(
        isA<AppException>()
            .having((e) => e.statusCode, 'status', 422)
            .having((e) => e.fieldErrors.single.field, 'field', 'phone_number'),
      ),
    );
    await reports.deleteReport(report.id);
    await expenses.deleteExpense(expense.id);
    await customers.deleteCustomer(customer.id);
    expect(await reports.fetchReports(), isEmpty);
    expect(await expenses.fetchExpenses(), isEmpty);
    expect(await customers.fetchCustomers(), isEmpty);
    auth.logout();
    await expectLater(
      customers.fetchCustomers(),
      throwsA(isA<AppException>().having((e) => e.statusCode, 'status', 401)),
    );
  });
}

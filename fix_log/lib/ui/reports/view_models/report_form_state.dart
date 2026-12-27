import '../../../domain/models/app_exceptions.dart';
import '../../../domain/models/customer.dart';
import '../../../domain/models/report.dart';

sealed class ReportFormState {
  const ReportFormState(this.customers);

  /// Customers the report can be assigned to.
  final List<Customer> customers;
}

final class ReportFormLoadingCustomers extends ReportFormState {
  const ReportFormLoadingCustomers() : super(const []);
}

final class ReportFormCustomersFailed extends ReportFormState {
  const ReportFormCustomersFailed(this.exception) : super(const []);

  final AppException exception;
}

final class ReportFormEditing extends ReportFormState {
  const ReportFormEditing(super.customers);
}

final class ReportFormSaving extends ReportFormState {
  const ReportFormSaving(super.customers);
}

final class ReportFormSaved extends ReportFormState {
  const ReportFormSaved(super.customers, this.report);

  final Report report;
}

final class ReportFormSaveFailed extends ReportFormState {
  const ReportFormSaveFailed(super.customers, this.exception);

  final AppException exception;
}

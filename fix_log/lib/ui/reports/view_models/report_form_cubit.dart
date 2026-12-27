import 'package:flutter_bloc/flutter_bloc.dart';

import '../../../domain/models/app_exceptions.dart';
import '../../../domain/models/report.dart';
import '../../../domain/repositories/customer_repository.dart';
import '../../../domain/repositories/report_repository.dart';
import 'report_form_state.dart';

class ReportFormCubit extends Cubit<ReportFormState> {
  ReportFormCubit(this._reportRepository, this._customerRepository)
    : super(const ReportFormLoadingCustomers());

  final ReportRepository _reportRepository;
  final CustomerRepository _customerRepository;

  Future<void> loadCustomers() async {
    emit(const ReportFormLoadingCustomers());
    try {
      _emitIfOpen(
        ReportFormEditing(await _customerRepository.fetchCustomers()),
      );
    } on AppException catch (appException) {
      _emitIfOpen(ReportFormCustomersFailed(appException));
    }
  }

  Future<void> createReport(
    int customerId,
    DateTime date,
    String details,
    bool isCompleted,
    bool isPaid,
    double cost,
  ) {
    return _save(
      () => _reportRepository.createReport(
        customerId,
        date,
        details,
        isCompleted,
        isPaid,
        cost,
      ),
    );
  }

  Future<void> updateReport(Report report) {
    return _save(() => _reportRepository.updateReport(report));
  }

  Future<void> _save(Future<Report> Function() saveRequest) async {
    final customers = state.customers;
    emit(ReportFormSaving(customers));
    try {
      _emitIfOpen(ReportFormSaved(customers, await saveRequest()));
    } on AppException catch (appException) {
      _emitIfOpen(ReportFormSaveFailed(customers, appException));
    }
  }

  // The user may leave the form before the request answers.
  void _emitIfOpen(ReportFormState nextState) {
    if (isClosed) return;
    emit(nextState);
  }
}

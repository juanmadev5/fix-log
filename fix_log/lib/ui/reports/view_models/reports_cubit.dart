import 'package:flutter_bloc/flutter_bloc.dart';

import '../../../domain/models/app_exceptions.dart';
import '../../../domain/models/report.dart';
import '../../../domain/repositories/report_repository.dart';
import 'reports_state.dart';

class ReportsCubit extends Cubit<ReportsState> {
  ReportsCubit(this._reportRepository) : super(const ReportsLoading([]));

  final ReportRepository _reportRepository;

  Future<void> load() async {
    emit(ReportsLoading(state.reports));
    try {
      _emitIfOpen(ReportsLoaded(await _reportRepository.fetchReports()));
    } on AppException catch (appException) {
      _emitIfOpen(ReportsFailed(const [], appException));
    }
  }

  Future<void> delete(Report report) async {
    emit(ReportsLoading(state.reports));
    try {
      await _reportRepository.deleteReport(report.id);
      final remainingReports = state.reports
          .where((existingReport) => existingReport.id != report.id)
          .toList();
      _emitIfOpen(ReportsLoaded(remainingReports));
    } on AppException catch (appException) {
      _emitIfOpen(ReportsFailed(state.reports, appException));
    }
  }

  /// Shows a report saved in its form, replacing its previous version if any.
  void showSaved(Report savedReport) {
    final isNew = state.reports.every(
      (existingReport) => existingReport.id != savedReport.id,
    );
    emit(
      ReportsLoaded([
        for (final existingReport in state.reports)
          if (existingReport.id == savedReport.id)
            savedReport
          else
            existingReport,
        if (isNew) savedReport,
      ]),
    );
  }

  // The session may end, closing this screen, before a request answers.
  void _emitIfOpen(ReportsState nextState) {
    if (isClosed) return;
    emit(nextState);
  }
}

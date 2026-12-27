import '../../domain/models/app_exceptions.dart';
import '../../domain/models/customer_exceptions.dart';
import '../../domain/models/report.dart';
import '../../domain/models/report_exceptions.dart';
import '../../domain/repositories/report_repository.dart';
import '../../utils/api_error_mapper.dart';
import '../models/report_api_model.dart';
import '../models/report_request_api_model.dart';
import '../services/reports_api_service.dart';

class ReportRepositoryRemote implements ReportRepository {
  ReportRepositoryRemote(this._reportsApiService);

  static const _knownErrors = <String, AppException>{
    ReportNotFoundException.errorCode: ReportNotFoundException(),
    CustomerNotFoundException.errorCode: CustomerNotFoundException(),
  };

  final ReportsApiService _reportsApiService;

  @override
  Future<List<Report>> fetchReports() {
    return guardApiCall(() async {
      final reportApiModels = await _reportsApiService.fetchReports();
      return reportApiModels.map(_toReport).toList();
    });
  }

  @override
  Future<Report> createReport(
    int customerId,
    DateTime date,
    String details,
    bool isCompleted,
    bool isPaid,
    double cost,
  ) {
    return guardApiCall(() async {
      final request = ReportRequestApiModel(
        customerId: customerId,
        date: date,
        details: details,
        isCompleted: isCompleted,
        isPaid: isPaid,
        cost: cost,
      );
      return _toReport(await _reportsApiService.createReport(request));
    }, knownErrors: _knownErrors);
  }

  @override
  Future<Report> updateReport(Report report) {
    return guardApiCall(() async {
      final request = ReportRequestApiModel(
        customerId: report.customerId,
        date: report.date,
        details: report.details,
        isCompleted: report.isCompleted,
        isPaid: report.isPaid,
        cost: report.cost,
      );
      return _toReport(
        await _reportsApiService.updateReport(report.id, request),
      );
    }, knownErrors: _knownErrors);
  }

  @override
  Future<void> deleteReport(int id) {
    return guardApiCall(
      () => _reportsApiService.deleteReport(id),
      knownErrors: _knownErrors,
    );
  }

  Report _toReport(ReportApiModel reportApiModel) {
    return Report(
      id: reportApiModel.id,
      customerId: reportApiModel.customerId,
      date: reportApiModel.date.toLocal(),
      details: reportApiModel.details,
      isCompleted: reportApiModel.isCompleted,
      isPaid: reportApiModel.isPaid,
      cost: reportApiModel.cost,
    );
  }
}

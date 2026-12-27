import '../models/report_api_model.dart';
import '../models/report_request_api_model.dart';

abstract class ReportsApiService {
  Future<List<ReportApiModel>> fetchReports();
  Future<ReportApiModel> createReport(ReportRequestApiModel request);
  Future<ReportApiModel> updateReport(int id, ReportRequestApiModel request);
  Future<void> deleteReport(int id);
}

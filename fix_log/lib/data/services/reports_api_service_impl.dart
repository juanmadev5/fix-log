import 'package:dio/dio.dart';

import '../models/report_api_model.dart';
import '../models/report_request_api_model.dart';
import 'api_client.dart';
import 'reports_api_service.dart';

class ReportsApiServiceImpl implements ReportsApiService {
  ReportsApiServiceImpl(this._apiClient);

  static const _reportsPath = '/reports';

  final Dio _apiClient;

  @override
  Future<List<ReportApiModel>> fetchReports() async {
    final reportsJson = await _apiClient.getAllPages(_reportsPath);
    return reportsJson.map(ReportApiModel.fromJson).toList();
  }

  @override
  Future<ReportApiModel> createReport(ReportRequestApiModel request) async {
    final response = await _apiClient.post<Map<String, dynamic>>(
      _reportsPath,
      data: request.toJson(),
    );
    return ReportApiModel.fromJson(response.data!);
  }

  @override
  Future<ReportApiModel> updateReport(
    int id,
    ReportRequestApiModel request,
  ) async {
    final response = await _apiClient.put<Map<String, dynamic>>(
      '$_reportsPath/$id',
      data: request.toJson(),
    );
    return ReportApiModel.fromJson(response.data!);
  }

  @override
  Future<void> deleteReport(int id) async {
    await _apiClient.delete<void>('$_reportsPath/$id');
  }
}

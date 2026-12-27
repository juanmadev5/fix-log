import '../../../domain/models/app_exceptions.dart';
import '../../../domain/models/report.dart';

sealed class ReportsState {
  const ReportsState(this.reports);

  final List<Report> reports;
}

final class ReportsLoading extends ReportsState {
  const ReportsLoading(super.reports);
}

final class ReportsLoaded extends ReportsState {
  const ReportsLoaded(super.reports);
}

final class ReportsFailed extends ReportsState {
  const ReportsFailed(super.reports, this.exception);

  final AppException exception;
}

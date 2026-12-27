import 'app_exceptions.dart';

final class ReportNotFoundException extends AppException {
  const ReportNotFoundException() : super(errorCode);

  static const errorCode = 'REPORT_NOT_FOUND';
}

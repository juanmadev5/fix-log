/// Base of every failure the data layer reports, identified by a stable code.
abstract class AppException implements Exception {
  const AppException(this.code);

  final String code;

  @override
  String toString() => '$runtimeType($code)';
}

final class NetworkUnavailableException extends AppException {
  const NetworkUnavailableException() : super('NETWORK_UNAVAILABLE');
}

final class RequestTimeoutException extends AppException {
  const RequestTimeoutException() : super('REQUEST_TIMEOUT');
}

final class SessionExpiredException extends AppException {
  const SessionExpiredException() : super(errorCode);

  static const errorCode = 'AUTHENTICATION_REQUIRED';
}

final class ValidationException extends AppException {
  const ValidationException(this.fieldErrorCodes) : super(errorCode);

  static const errorCode = 'VALIDATION_FAILED';

  /// Code of the rule each invalid field broke, by field name.
  final Map<String, String> fieldErrorCodes;
}

/// The API rejected the request for a reason no other exception describes.
final class RequestRejectedException extends AppException {
  const RequestRejectedException(super.code);

  static const unknownErrorCode = 'UNKNOWN_ERROR';
}

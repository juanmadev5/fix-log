import 'app_exceptions.dart';

final class InvalidCredentialsException extends AppException {
  const InvalidCredentialsException() : super(errorCode);

  static const errorCode = 'INVALID_CREDENTIALS';
}

final class EmailAlreadyRegisteredException extends AppException {
  const EmailAlreadyRegisteredException() : super(errorCode);

  static const errorCode = 'EMAIL_ALREADY_REGISTERED';
}

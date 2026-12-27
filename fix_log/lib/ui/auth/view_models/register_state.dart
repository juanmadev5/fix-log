import '../../../domain/models/app_exceptions.dart';

sealed class RegisterState {
  const RegisterState();
}

final class RegisterIdle extends RegisterState {
  const RegisterIdle();
}

final class RegisterSubmitting extends RegisterState {
  const RegisterSubmitting();
}

final class RegisterSucceeded extends RegisterState {
  const RegisterSucceeded();
}

final class RegisterFailed extends RegisterState {
  const RegisterFailed(this.exception);

  final AppException exception;
}

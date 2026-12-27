import '../../../domain/models/app_exceptions.dart';

sealed class LoginState {
  const LoginState();
}

final class LoginIdle extends LoginState {
  const LoginIdle();
}

final class LoginSubmitting extends LoginState {
  const LoginSubmitting();
}

final class LoginSucceeded extends LoginState {
  const LoginSucceeded();
}

final class LoginFailed extends LoginState {
  const LoginFailed(this.exception);

  final AppException exception;
}

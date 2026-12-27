import 'package:flutter_bloc/flutter_bloc.dart';

import '../../../domain/models/app_exceptions.dart';
import '../../../domain/repositories/auth_repository.dart';
import 'login_state.dart';

class LoginCubit extends Cubit<LoginState> {
  LoginCubit(this._authRepository) : super(const LoginIdle());

  final AuthRepository _authRepository;

  Future<void> login(String email, String password) async {
    emit(const LoginSubmitting());
    try {
      await _authRepository.login(email, password);
      _emitIfOpen(const LoginSucceeded());
    } on AppException catch (appException) {
      _emitIfOpen(LoginFailed(appException));
    }
  }

  // The router replaces this screen as soon as the session starts.
  void _emitIfOpen(LoginState nextState) {
    if (isClosed) return;
    emit(nextState);
  }
}

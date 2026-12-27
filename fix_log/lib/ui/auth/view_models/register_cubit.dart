import 'package:flutter_bloc/flutter_bloc.dart';

import '../../../domain/models/app_exceptions.dart';
import '../../../domain/repositories/auth_repository.dart';
import 'register_state.dart';

class RegisterCubit extends Cubit<RegisterState> {
  RegisterCubit(this._authRepository) : super(const RegisterIdle());

  final AuthRepository _authRepository;

  Future<void> register(String email, String password) async {
    emit(const RegisterSubmitting());
    try {
      await _authRepository.register(email, password);
      _emitIfOpen(const RegisterSucceeded());
    } on AppException catch (appException) {
      _emitIfOpen(RegisterFailed(appException));
    }
  }

  // The router replaces this screen as soon as the session starts.
  void _emitIfOpen(RegisterState nextState) {
    if (isClosed) return;
    emit(nextState);
  }
}

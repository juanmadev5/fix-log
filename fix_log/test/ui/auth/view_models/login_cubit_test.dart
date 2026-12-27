import 'package:bloc_test/bloc_test.dart';
import 'package:fix_log/domain/models/user_session_exceptions.dart';
import 'package:fix_log/domain/repositories/auth_repository.dart';
import 'package:fix_log/ui/auth/view_models/login_cubit.dart';
import 'package:fix_log/ui/auth/view_models/login_state.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:mocktail/mocktail.dart';

class _MockAuthRepository extends Mock implements AuthRepository {}

void main() {
  late _MockAuthRepository authRepository;

  setUp(() => authRepository = _MockAuthRepository());

  group('given valid credentials', () {
    blocTest<LoginCubit, LoginState>(
      'when logging in, then emits submitting and succeeded',
      setUp: () =>
          when(() => authRepository.login('ana@test.com', 'password123'))
              .thenAnswer((_) async {}),
      build: () => LoginCubit(authRepository),
      act: (cubit) => cubit.login('ana@test.com', 'password123'),
      expect: () => [isA<LoginSubmitting>(), isA<LoginSucceeded>()],
    );
  });

  group('given a wrong password', () {
    blocTest<LoginCubit, LoginState>(
      'when logging in, then emits submitting and the failure',
      setUp: () =>
          when(() => authRepository.login('ana@test.com', 'wrong'))
              .thenThrow(const InvalidCredentialsException()),
      build: () => LoginCubit(authRepository),
      act: (cubit) => cubit.login('ana@test.com', 'wrong'),
      expect: () => [
        isA<LoginSubmitting>(),
        isA<LoginFailed>().having(
          (state) => state.exception,
          'exception',
          isA<InvalidCredentialsException>(),
        ),
      ],
    );
  });
}

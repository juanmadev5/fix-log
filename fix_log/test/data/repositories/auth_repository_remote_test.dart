import 'package:dio/dio.dart';
import 'package:fix_log/data/models/access_token_api_model.dart';
import 'package:fix_log/data/models/credentials_api_model.dart';
import 'package:fix_log/data/repositories/auth_repository_remote.dart';
import 'package:fix_log/data/services/auth_api_service.dart';
import 'package:fix_log/domain/models/user_session.dart';
import 'package:fix_log/domain/models/user_session_exceptions.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:mocktail/mocktail.dart';

class _MockAuthApiService extends Mock implements AuthApiService {}

const _email = 'ana@test.com';
const _password = 'password123';

DioException _rejectionWith(String code) {
  final requestOptions = RequestOptions();
  return DioException.badResponse(
    statusCode: 400,
    requestOptions: requestOptions,
    response: Response(requestOptions: requestOptions, data: {'code': code}),
  );
}

void main() {
  late _MockAuthApiService authApiService;
  late AuthRepositoryRemote authRepository;

  setUpAll(() {
    registerFallbackValue(
      const CredentialsApiModel(email: _email, password: _password),
    );
  });

  setUp(() {
    authApiService = _MockAuthApiService();
    authRepository = AuthRepositoryRemote(authApiService);
    when(() => authApiService.createUser(any())).thenAnswer((_) async {});
    when(() => authApiService.createAccessToken(any())).thenAnswer(
      (_) async => const AccessTokenApiModel(token: 'token123', email: _email),
    );
  });

  group('given valid credentials', () {
    group('when logging in', () {
      test('then opens and announces the session', () async {
        // Given
        final announcedSession = authRepository.sessionChanges.first;

        // When
        await authRepository.login(_email, _password);

        // Then
        expect(authRepository.session?.accessToken, 'token123');
        expect(authRepository.session?.email, _email);
        expect(await announcedSession, same(authRepository.session));
      });
    });

    group('when registering', () {
      test('then creates the user before opening the session', () async {
        // Given
        expect(authRepository.session, isNull);

        // When
        await authRepository.register(_email, _password);

        // Then
        verifyInOrder([
          () => authApiService.createUser(any()),
          () => authApiService.createAccessToken(any()),
        ]);
        expect(authRepository.session?.accessToken, 'token123');
      });
    });
  });

  group('given a wrong password', () {
    group('when logging in', () {
      test('then throws InvalidCredentialsException', () async {
        // Given
        when(() => authApiService.createAccessToken(any()))
            .thenThrow(_rejectionWith('INVALID_CREDENTIALS'));

        // When
        final login = authRepository.login(_email, _password);

        // Then
        await expectLater(login, throwsA(isA<InvalidCredentialsException>()));
        expect(authRepository.session, isNull);
      });
    });
  });

  group('given an email that already has an account', () {
    group('when registering', () {
      test('then throws EmailAlreadyRegisteredException', () async {
        // Given
        when(() => authApiService.createUser(any()))
            .thenThrow(_rejectionWith('EMAIL_ALREADY_REGISTERED'));

        // When
        final registration = authRepository.register(_email, _password);

        // Then
        await expectLater(
          registration,
          throwsA(isA<EmailAlreadyRegisteredException>()),
        );
        verifyNever(() => authApiService.createAccessToken(any()));
      });
    });
  });

  group('given an open session', () {
    group('when logging out', () {
      test('then clears and announces it', () async {
        // Given
        await authRepository.login(_email, _password);
        final announcedSessions = <UserSession?>[];
        authRepository.sessionChanges.listen(announcedSessions.add);

        // When
        authRepository.logout();
        await pumpEventQueue();

        // Then
        expect(authRepository.session, isNull);
        expect(announcedSessions, [null]);
      });
    });
  });
}

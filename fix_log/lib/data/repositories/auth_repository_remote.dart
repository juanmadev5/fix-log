import 'dart:async';

import '../../domain/models/user_session.dart';
import '../../domain/models/user_session_exceptions.dart';
import '../../domain/repositories/auth_repository.dart';
import '../../utils/api_error_mapper.dart';
import '../models/credentials_api_model.dart';
import '../services/api_client.dart';
import '../services/auth_api_service.dart';

/// Keeps the session only in memory, so the token is never written to disk.
class AuthRepositoryRemote implements AuthRepository {
  AuthRepositoryRemote(this._authApiService);

  final AuthApiService _authApiService;
  final _sessionChanges = StreamController<UserSession?>.broadcast();
  UserSession? _session;

  @override
  UserSession? get session => _session;

  @override
  Stream<UserSession?> get sessionChanges => _sessionChanges.stream;

  @override
  Future<void> login(String email, String password) {
    return guardApiCall(
      () => _openSession(CredentialsApiModel(email: email, password: password)),
      knownErrors: const {
        InvalidCredentialsException.errorCode: InvalidCredentialsException(),
      },
    );
  }

  @override
  Future<void> register(String email, String password) {
    final credentials = CredentialsApiModel(email: email, password: password);
    return guardApiCall(
      () => runAsOneOperation(() async {
        await _authApiService.createUser(credentials);
        await _openSession(credentials);
      }),
      knownErrors: const {
        EmailAlreadyRegisteredException.errorCode:
            EmailAlreadyRegisteredException(),
      },
    );
  }

  @override
  void logout() => _changeSession(null);

  Future<void> _openSession(CredentialsApiModel credentials) async {
    final accessToken = await _authApiService.createAccessToken(credentials);
    _changeSession(
      UserSession(accessToken: accessToken.token, email: accessToken.email),
    );
  }

  void _changeSession(UserSession? session) {
    _session = session;
    _sessionChanges.add(session);
  }
}

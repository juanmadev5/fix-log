import 'package:dio/dio.dart';

import '../models/access_token_api_model.dart';
import '../models/credentials_api_model.dart';
import 'auth_api_service.dart';

class AuthApiServiceImpl implements AuthApiService {
  AuthApiServiceImpl(this._apiClient);

  static const _usersPath = '/users';
  static const _accessTokensPath = '/access-tokens';

  final Dio _apiClient;

  @override
  Future<void> createUser(CredentialsApiModel credentials) async {
    await _apiClient.post<void>(_usersPath, data: credentials.toJson());
  }

  @override
  Future<AccessTokenApiModel> createAccessToken(
    CredentialsApiModel credentials,
  ) async {
    final response = await _apiClient.post<Map<String, dynamic>>(
      _accessTokensPath,
      data: credentials.toJson(),
    );
    return AccessTokenApiModel.fromJson(response.data!);
  }
}

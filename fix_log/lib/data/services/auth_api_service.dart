import '../models/access_token_api_model.dart';
import '../models/credentials_api_model.dart';

abstract class AuthApiService {
  Future<void> createUser(CredentialsApiModel credentials);
  Future<AccessTokenApiModel> createAccessToken(
    CredentialsApiModel credentials,
  );
}

import '../models/user_session.dart';

abstract class AuthRepository {
  /// Session of the logged-in user, or `null` when nobody is logged in.
  UserSession? get session;

  Stream<UserSession?> get sessionChanges;

  Future<void> login(String email, String password);

  /// Creates the account and logs into it.
  Future<void> register(String email, String password);

  void logout();
}

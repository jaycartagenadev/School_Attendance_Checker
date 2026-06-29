import '../entities/auth_token.dart';

abstract class AuthRepository {
  Future<AuthToken> login({required String email, required String password});
  Future<AuthToken> refreshToken(String token);
  Future<void> logout(String refreshToken);
}

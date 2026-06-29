import '../entities/auth_token.dart';
import '../repositories/auth_repository.dart';

class RefreshTokenUseCase {
  const RefreshTokenUseCase(this._repository);

  final AuthRepository _repository;

  Future<AuthToken> call(String refreshToken) =>
      _repository.refreshToken(refreshToken);
}

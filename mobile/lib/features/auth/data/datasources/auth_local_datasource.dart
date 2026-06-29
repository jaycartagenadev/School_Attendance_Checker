import '../../../../core/storage/secure_storage_service.dart';

class AuthLocalDataSource {
  const AuthLocalDataSource(this._storageService);

  final SecureStorageService _storageService;

  Future<void> saveTokens({
    required String accessToken,
    required String refreshToken,
  }) {
    return _storageService.saveTokens(
      accessToken: accessToken,
      refreshToken: refreshToken,
    );
  }

  Future<String?> getAccessToken() => _storageService.getAccessToken();

  Future<String?> getRefreshToken() => _storageService.getRefreshToken();

  Future<void> clearTokens() => _storageService.clearTokens();
}

import 'package:dio/dio.dart';

import '../../errors/app_exception.dart';
import '../../storage/secure_storage_service.dart';
import '../../utils/logger.dart';

class AuthInterceptor extends Interceptor {
  AuthInterceptor(this._storageService, this._dio);

  final SecureStorageService _storageService;
  final Dio _dio;
  Future<String?>? _refreshingToken;

  @override
  Future<void> onRequest(
    RequestOptions options,
    RequestInterceptorHandler handler,
  ) async {
    if (options.extra['skipAuth'] == true) {
      handler.next(options);
      return;
    }

    final token = await _storageService.getAccessToken();
    if (token != null && token.isNotEmpty) {
      options.headers['Authorization'] = 'Bearer $token';
    }
    handler.next(options);
  }

  @override
  Future<void> onError(
    DioException err,
    ErrorInterceptorHandler handler,
  ) async {
    final isUnauthorized = err.response?.statusCode == 401;
    final alreadyRetried = err.requestOptions.extra['retried'] == true;
    final skipAuth = err.requestOptions.extra['skipAuth'] == true;

    if (!isUnauthorized || alreadyRetried || skipAuth) {
      handler.next(err);
      return;
    }

    try {
      final accessToken = await (_refreshingToken ??= _refreshAccessToken());
      _refreshingToken = null;

      if (accessToken == null) {
        await _storageService.clearTokens();
        handler.reject(err);
        return;
      }

      final requestOptions = err.requestOptions;
      requestOptions.headers['Authorization'] = 'Bearer $accessToken';
      requestOptions.extra['retried'] = true;

      final retryResponse = await _dio.fetch<dynamic>(requestOptions);
      handler.resolve(retryResponse);
    } catch (error, stackTrace) {
      _refreshingToken = null;
      appLogger.e(
        'Token refresh failed',
        error: error,
        stackTrace: stackTrace,
      );
      await _storageService.clearTokens();
      handler.reject(
        DioException(
          requestOptions: err.requestOptions,
          error: const UnauthorizedException(),
          type: err.type,
          response: err.response,
        ),
      );
    }
  }

  Future<String?> _refreshAccessToken() async {
    final refreshToken = await _storageService.getRefreshToken();
    if (refreshToken == null || refreshToken.isEmpty) {
      return null;
    }

    final response = await _dio.post<Map<String, dynamic>>(
      '/auth/refresh',
      data: <String, dynamic>{'refreshToken': refreshToken},
      options: Options(
        headers: <String, dynamic>{'Authorization': null},
        extra: <String, dynamic>{'skipAuth': true},
      ),
    );

    final payload = response.data?['data'] as Map<String, dynamic>?;
    final accessToken = payload?['accessToken'] as String?;
    final nextRefreshToken = payload?['refreshToken'] as String?;

    if (accessToken == null || nextRefreshToken == null) {
      return null;
    }

    await _storageService.saveTokens(
      accessToken: accessToken,
      refreshToken: nextRefreshToken,
    );

    return accessToken;
  }
}

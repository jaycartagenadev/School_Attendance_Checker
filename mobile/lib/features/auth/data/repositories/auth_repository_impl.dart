import 'package:dio/dio.dart';

import '../../../../core/errors/app_exception.dart';
import '../../domain/entities/auth_token.dart';
import '../../domain/repositories/auth_repository.dart';
import '../models/auth_token_model.dart';

class AuthRepositoryImpl implements AuthRepository {
  const AuthRepositoryImpl(this._dio);

  final Dio _dio;

  @override
  Future<AuthToken> login({
    required String email,
    required String password,
  }) async {
    try {
      final response = await _dio.post<Map<String, dynamic>>(
        '/auth/login',
        data: <String, dynamic>{
          'email': email,
          'password': password,
        },
      );
      final data = response.data?['data'] as Map<String, dynamic>;
      return AuthTokenModel.fromJson(data).toDomain();
    } on DioException catch (e) {
      _mapDioError(e);
    }
  }

  @override
  Future<AuthToken> refreshToken(String token) async {
    try {
      final response = await _dio.post<Map<String, dynamic>>(
        '/auth/refresh',
        data: <String, dynamic>{'refreshToken': token},
      );
      final data = response.data?['data'] as Map<String, dynamic>;
      return AuthTokenModel.fromJson(data).toDomain();
    } on DioException catch (e) {
      _mapDioError(e);
    }
  }

  @override
  Future<void> logout(String refreshToken) async {
    try {
      await _dio.post<void>(
        '/auth/logout',
        data: <String, dynamic>{'refreshToken': refreshToken},
      );
    } on DioException catch (e) {
      _mapDioError(e);
    }
  }

  Never _mapDioError(DioException e) {
    switch (e.response?.statusCode) {
      case 400:
        final errors = (e.response?.data is Map<String, dynamic>)
            ? ((e.response?.data as Map<String, dynamic>)['errors']
                        as List<dynamic>?)
                    ?.map((dynamic error) => error.toString())
                    .toList() ??
                const <String>[]
            : const <String>[];
        final message = (e.response?.data is Map<String, dynamic>)
            ? ((e.response?.data as Map<String, dynamic>)['message']
                    as String? ??
                'Validation error')
            : 'Validation error';
        throw ValidationException(message, errors: errors);
      case 401:
        throw const UnauthorizedException();
      case 403:
        throw const ForbiddenException();
      case 404:
        throw const NotFoundException();
      case 409:
        throw const ConflictException();
      case null:
        throw const NetworkException();
      default:
        final message = (e.response?.data is Map<String, dynamic>)
            ? ((e.response?.data as Map<String, dynamic>)['message']
                    as String? ??
                'Server error')
            : 'Server error';
        throw ServerException(message);
    }
  }
}

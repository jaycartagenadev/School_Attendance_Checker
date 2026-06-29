import 'package:dio/dio.dart';

import '../models/auth_token_model.dart';
import '../models/login_request_model.dart';

class AuthRemoteDataSource {
  const AuthRemoteDataSource(this._dio);

  final Dio _dio;

  Future<AuthTokenModel> login(LoginRequestModel request) async {
    final response = await _dio.post<Map<String, dynamic>>(
      '/auth/login',
      data: request.toJson(),
    );
    final data = response.data?['data'] as Map<String, dynamic>;
    return AuthTokenModel.fromJson(data);
  }

  Future<AuthTokenModel> refreshToken(String refreshToken) async {
    final response = await _dio.post<Map<String, dynamic>>(
      '/auth/refresh',
      data: <String, dynamic>{'refreshToken': refreshToken},
    );
    final data = response.data?['data'] as Map<String, dynamic>;
    return AuthTokenModel.fromJson(data);
  }

  Future<void> logout(String refreshToken) {
    return _dio.post<void>(
      '/auth/logout',
      data: <String, dynamic>{'refreshToken': refreshToken},
    );
  }
}

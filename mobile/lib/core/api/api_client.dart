import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:riverpod_annotation/riverpod_annotation.dart';

import '../config/app_config.dart';
import '../storage/secure_storage_service.dart';
import 'interceptors/auth_interceptor.dart';
import 'interceptors/logging_interceptor.dart';
import 'interceptors/retry_interceptor.dart';

part 'api_client.g.dart';

@riverpod
Dio apiClient(Ref ref) {
  final storage = ref.watch(secureStorageServiceProvider);
  final dio = Dio(
    BaseOptions(
      baseUrl: AppConfig.baseUrl,
      connectTimeout: AppConfig.connectTimeout,
      receiveTimeout: AppConfig.receiveTimeout,
      sendTimeout: AppConfig.sendTimeout,
      headers: <String, dynamic>{'Content-Type': 'application/json'},
    ),
  );

  dio.interceptors.addAll([
    LoggingInterceptor(),
    RetryInterceptor(dio),
    AuthInterceptor(storage, dio),
  ]);

  return dio;
}

@riverpod
SecureStorageService secureStorageService(Ref ref) => SecureStorageService();

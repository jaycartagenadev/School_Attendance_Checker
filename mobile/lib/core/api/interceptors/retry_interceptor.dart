import 'package:dio/dio.dart';

import '../../config/app_config.dart';

class RetryInterceptor extends Interceptor {
  RetryInterceptor(this._dio);

  final Dio _dio;

  @override
  Future<void> onError(DioException err, ErrorInterceptorHandler handler) async {
    if (!_shouldRetry(err)) {
      handler.next(err);
      return;
    }

    final attempt = (err.requestOptions.extra['retry_attempt'] as int?) ?? 0;
    if (attempt >= AppConfig.maxRetries) {
      handler.next(err);
      return;
    }

    final retryOptions = err.requestOptions;
    retryOptions.extra['retry_attempt'] = attempt + 1;

    await Future<void>.delayed(
      Duration(milliseconds: 300 * (attempt + 1) * (attempt + 1)),
    );

    try {
      final response = await _dio.fetch<dynamic>(retryOptions);
      handler.resolve(response);
    } on DioException catch (retryError) {
      handler.next(retryError);
    }
  }

  bool _shouldRetry(DioException err) {
    if (err.requestOptions.extra['skipRetry'] == true) {
      return false;
    }

    return err.type == DioExceptionType.connectionError ||
        err.type == DioExceptionType.connectionTimeout ||
        err.type == DioExceptionType.receiveTimeout ||
        err.type == DioExceptionType.sendTimeout;
  }
}

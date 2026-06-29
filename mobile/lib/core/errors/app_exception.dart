sealed class AppException implements Exception {
  const AppException(this.message);

  final String message;

  @override
  String toString() => message;
}

final class UnauthorizedException extends AppException {
  const UnauthorizedException([super.message = 'Unauthorized']);
}

final class ForbiddenException extends AppException {
  const ForbiddenException([super.message = 'Forbidden']);
}

final class NotFoundException extends AppException {
  const NotFoundException([super.message = 'Not found']);
}

final class ConflictException extends AppException {
  const ConflictException([super.message = 'Conflict']);
}

final class NetworkException extends AppException {
  const NetworkException([super.message = 'Network error']);
}

final class ServerException extends AppException {
  const ServerException([super.message = 'Server error']);
}

final class ValidationException extends AppException {
  const ValidationException(super.message, {this.errors = const []});

  final List<String> errors;
}

final class CacheException extends AppException {
  const CacheException([super.message = 'Cache error']);
}

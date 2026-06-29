sealed class Failure {
  const Failure({required this.message, this.code});

  final String message;
  final String? code;
}

final class NetworkFailure extends Failure {
  const NetworkFailure({super.message = 'Network error', super.code});
}

final class ServerFailure extends Failure {
  const ServerFailure({super.message = 'Server error', super.code});
}

final class ValidationFailure extends Failure {
  const ValidationFailure({required super.message, this.errors = const [], super.code});

  final List<String> errors;
}

final class CacheFailure extends Failure {
  const CacheFailure({super.message = 'Cache error', super.code});
}

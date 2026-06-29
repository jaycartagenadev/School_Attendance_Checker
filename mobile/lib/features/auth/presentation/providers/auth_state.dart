import 'package:freezed_annotation/freezed_annotation.dart';

part 'auth_state.freezed.dart';

@freezed
class AuthState with _$AuthState {
  const AuthState._();

  const factory AuthState.unauthenticated() = _Unauthenticated;
  const factory AuthState.authenticated({
    required String userId,
    required String email,
    required String role,
    required String fullName,
  }) = _Authenticated;

  bool get isAuthenticated => this is _Authenticated;
}

// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'attendance_provider.dart';

// **************************************************************************
// RiverpodGenerator
// **************************************************************************

String _$attendanceRepositoryHash() =>
    r'2ebaf07b5c34d037206c23f3825984206ade3590';

/// See also [attendanceRepository].
@ProviderFor(attendanceRepository)
final attendanceRepositoryProvider =
    AutoDisposeProvider<AttendanceRepository>.internal(
      attendanceRepository,
      name: r'attendanceRepositoryProvider',
      debugGetCreateSourceHash:
          const bool.fromEnvironment('dart.vm.product')
              ? null
              : _$attendanceRepositoryHash,
      dependencies: null,
      allTransitiveDependencies: null,
    );

@Deprecated('Will be removed in 3.0. Use Ref instead')
// ignore: unused_element
typedef AttendanceRepositoryRef = AutoDisposeProviderRef<AttendanceRepository>;
String _$attendanceNotifierHash() =>
    r'6cdb972d5684c9b489ec84cbb90c3f4d1f4587d8';

/// See also [AttendanceNotifier].
@ProviderFor(AttendanceNotifier)
final attendanceNotifierProvider =
    AutoDisposeNotifierProvider<AttendanceNotifier, AttendanceState>.internal(
      AttendanceNotifier.new,
      name: r'attendanceNotifierProvider',
      debugGetCreateSourceHash:
          const bool.fromEnvironment('dart.vm.product')
              ? null
              : _$attendanceNotifierHash,
      dependencies: null,
      allTransitiveDependencies: null,
    );

typedef _$AttendanceNotifier = AutoDisposeNotifier<AttendanceState>;
// ignore_for_file: type=lint
// ignore_for_file: subtype_of_sealed_class, invalid_use_of_internal_member, invalid_use_of_visible_for_testing_member, deprecated_member_use_from_same_package

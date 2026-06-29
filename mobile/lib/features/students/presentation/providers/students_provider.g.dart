// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'students_provider.dart';

// **************************************************************************
// RiverpodGenerator
// **************************************************************************

String _$studentsRepositoryHash() =>
    r'd477e4e1f05fd49e2f210aa24ee81ffaab59988a';

/// See also [studentsRepository].
@ProviderFor(studentsRepository)
final studentsRepositoryProvider =
    AutoDisposeProvider<StudentsRepository>.internal(
      studentsRepository,
      name: r'studentsRepositoryProvider',
      debugGetCreateSourceHash:
          const bool.fromEnvironment('dart.vm.product')
              ? null
              : _$studentsRepositoryHash,
      dependencies: null,
      allTransitiveDependencies: null,
    );

@Deprecated('Will be removed in 3.0. Use Ref instead')
// ignore: unused_element
typedef StudentsRepositoryRef = AutoDisposeProviderRef<StudentsRepository>;
String _$studentsNotifierHash() => r'45d40b585c458ec6c90583b1a2dce8b194f568f7';

/// See also [StudentsNotifier].
@ProviderFor(StudentsNotifier)
final studentsNotifierProvider =
    AutoDisposeNotifierProvider<StudentsNotifier, StudentsState>.internal(
      StudentsNotifier.new,
      name: r'studentsNotifierProvider',
      debugGetCreateSourceHash:
          const bool.fromEnvironment('dart.vm.product')
              ? null
              : _$studentsNotifierHash,
      dependencies: null,
      allTransitiveDependencies: null,
    );

typedef _$StudentsNotifier = AutoDisposeNotifier<StudentsState>;
// ignore_for_file: type=lint
// ignore_for_file: subtype_of_sealed_class, invalid_use_of_internal_member, invalid_use_of_visible_for_testing_member, deprecated_member_use_from_same_package

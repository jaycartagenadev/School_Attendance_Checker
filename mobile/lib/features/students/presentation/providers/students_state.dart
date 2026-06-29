import 'package:freezed_annotation/freezed_annotation.dart';

import '../../domain/entities/student.dart';

part 'students_state.freezed.dart';

@freezed
class StudentsState with _$StudentsState {
  const factory StudentsState({
    @Default(<Student>[]) List<Student> students,
    @Default(false) bool isLoading,
    String? error,
    @Default(1) int currentPage,
    @Default(false) bool hasMore,
    String? searchQuery,
  }) = _StudentsState;
}

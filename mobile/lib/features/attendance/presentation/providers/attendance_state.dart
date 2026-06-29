import 'package:freezed_annotation/freezed_annotation.dart';

import '../../domain/entities/attendance.dart';

part 'attendance_state.freezed.dart';

@freezed
class AttendanceState with _$AttendanceState {
  const factory AttendanceState({
    @Default(<Attendance>[]) List<Attendance> items,
    @Default(false) bool isLoading,
    String? error,
  }) = _AttendanceState;
}

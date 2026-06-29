import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:riverpod_annotation/riverpod_annotation.dart';

import '../../../../core/api/api_client.dart';
import '../../data/repositories/attendance_repository_impl.dart';
import '../../domain/entities/attendance.dart';
import '../../domain/repositories/attendance_repository.dart';
import 'attendance_state.dart';

part 'attendance_provider.g.dart';

@riverpod
AttendanceRepository attendanceRepository(Ref ref) =>
    AttendanceRepositoryImpl(ref.watch(apiClientProvider));

@riverpod
class AttendanceNotifier extends _$AttendanceNotifier {
  @override
  AttendanceState build() => const AttendanceState();

  Future<void> loadAttendance({
    required String classId,
    required String date,
  }) async {
    state = state.copyWith(isLoading: true, error: null);
    try {
      final items = await ref.read(attendanceRepositoryProvider).getAttendance(
            classId: classId,
            date: date,
          );
      state = state.copyWith(items: items, isLoading: false);
    } catch (e) {
      state = state.copyWith(isLoading: false, error: e.toString());
    }
  }

  Future<void> markAttendance(Attendance attendance) async {
    state = state.copyWith(isLoading: true, error: null);
    try {
      final saved =
          await ref.read(attendanceRepositoryProvider).markAttendance(attendance);
      final items = [
        ...state.items.where((Attendance item) => item.id != saved.id),
        saved,
      ];
      state = state.copyWith(items: items, isLoading: false);
    } catch (e) {
      state = state.copyWith(isLoading: false, error: e.toString());
    }
  }
}

import 'package:freezed_annotation/freezed_annotation.dart';

part 'attendance.freezed.dart';

@freezed
class Attendance with _$Attendance {
  const factory Attendance({
    required String id,
    required String classId,
    required String studentId,
    required String date,
    required String status,
    String? remarks,
  }) = _Attendance;
}

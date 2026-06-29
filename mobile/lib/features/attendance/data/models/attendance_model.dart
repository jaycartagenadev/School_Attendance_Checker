import 'package:freezed_annotation/freezed_annotation.dart';

import '../../domain/entities/attendance.dart';

part 'attendance_model.freezed.dart';
part 'attendance_model.g.dart';

@freezed
class AttendanceModel with _$AttendanceModel {
  const factory AttendanceModel({
    required String id,
    required String classId,
    required String studentId,
    required String date,
    required String status,
    String? remarks,
  }) = _AttendanceModel;

  factory AttendanceModel.fromJson(Map<String, dynamic> json) =>
      _$AttendanceModelFromJson(json);
}

extension AttendanceModelX on AttendanceModel {
  Attendance toDomain() => Attendance(
        id: id,
        classId: classId,
        studentId: studentId,
        date: date,
        status: status,
        remarks: remarks,
      );
}

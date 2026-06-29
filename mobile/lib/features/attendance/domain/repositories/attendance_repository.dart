import '../entities/attendance.dart';

abstract class AttendanceRepository {
  Future<List<Attendance>> getAttendance({
    required String classId,
    required String date,
  });

  Future<Attendance> markAttendance(Attendance attendance);
}

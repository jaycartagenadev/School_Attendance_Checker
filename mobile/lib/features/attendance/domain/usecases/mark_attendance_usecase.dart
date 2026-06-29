import '../entities/attendance.dart';
import '../repositories/attendance_repository.dart';

class MarkAttendanceUseCase {
  const MarkAttendanceUseCase(this._repository);

  final AttendanceRepository _repository;

  Future<Attendance> call(Attendance attendance) =>
      _repository.markAttendance(attendance);
}

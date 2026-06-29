import '../entities/attendance.dart';
import '../repositories/attendance_repository.dart';

class GetAttendanceUseCase {
  const GetAttendanceUseCase(this._repository);

  final AttendanceRepository _repository;

  Future<List<Attendance>> call({
    required String classId,
    required String date,
  }) {
    return _repository.getAttendance(classId: classId, date: date);
  }
}

import '../entities/student.dart';

abstract class StudentsRepository {
  Future<List<Student>> getStudents({
    int page = 1,
    int pageSize = 20,
    String? search,
  });

  Future<Student> getStudentById(String id);
}

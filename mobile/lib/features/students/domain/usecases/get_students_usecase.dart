import '../entities/student.dart';
import '../repositories/students_repository.dart';

class GetStudentsUseCase {
  const GetStudentsUseCase(this._repository);

  final StudentsRepository _repository;

  Future<List<Student>> call({int page = 1, int pageSize = 20, String? search}) {
    return _repository.getStudents(page: page, pageSize: pageSize, search: search);
  }
}

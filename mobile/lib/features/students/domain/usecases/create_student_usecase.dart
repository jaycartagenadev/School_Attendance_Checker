import '../entities/student.dart';

class CreateStudentUseCase {
  const CreateStudentUseCase();

  Future<Student> call(Student student) async => student;
}

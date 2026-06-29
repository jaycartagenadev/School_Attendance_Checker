import 'package:freezed_annotation/freezed_annotation.dart';

part 'student.freezed.dart';

@freezed
class Student with _$Student {
  const factory Student({
    required String id,
    required String studentNumber,
    required String firstName,
    required String lastName,
    String? middleName,
    required String gender,
    required String dateOfBirth,
  }) = _Student;

  const Student._();

  String get fullName => '$firstName $lastName';
}

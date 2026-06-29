import 'package:freezed_annotation/freezed_annotation.dart';

import '../../domain/entities/student.dart';

part 'student_model.freezed.dart';
part 'student_model.g.dart';

@freezed
class StudentModel with _$StudentModel {
  const factory StudentModel({
    required String id,
    required String studentNumber,
    required String firstName,
    required String lastName,
    String? middleName,
    required String gender,
    required String dateOfBirth,
  }) = _StudentModel;

  factory StudentModel.fromJson(Map<String, dynamic> json) =>
      _$StudentModelFromJson(json);
}

extension StudentModelX on StudentModel {
  Student toDomain() => Student(
        id: id,
        studentNumber: studentNumber,
        firstName: firstName,
        lastName: lastName,
        middleName: middleName,
        gender: gender,
        dateOfBirth: dateOfBirth,
      );
}

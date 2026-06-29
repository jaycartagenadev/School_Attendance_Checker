// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'attendance_model.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

_$AttendanceModelImpl _$$AttendanceModelImplFromJson(
  Map<String, dynamic> json,
) => _$AttendanceModelImpl(
  id: json['id'] as String,
  classId: json['classId'] as String,
  studentId: json['studentId'] as String,
  date: json['date'] as String,
  status: json['status'] as String,
  remarks: json['remarks'] as String?,
);

Map<String, dynamic> _$$AttendanceModelImplToJson(
  _$AttendanceModelImpl instance,
) => <String, dynamic>{
  'id': instance.id,
  'classId': instance.classId,
  'studentId': instance.studentId,
  'date': instance.date,
  'status': instance.status,
  'remarks': instance.remarks,
};

import 'package:dio/dio.dart';

import '../../../../core/errors/app_exception.dart';
import '../../domain/entities/attendance.dart';
import '../../domain/repositories/attendance_repository.dart';
import '../models/attendance_model.dart';

class AttendanceRepositoryImpl implements AttendanceRepository {
  const AttendanceRepositoryImpl(this._dio);

  final Dio _dio;

  @override
  Future<List<Attendance>> getAttendance({
    required String classId,
    required String date,
  }) async {
    try {
      final response = await _dio.get<Map<String, dynamic>>(
        '/attendance',
        queryParameters: <String, dynamic>{
          'classId': classId,
          'date': date,
        },
      );
      final data = response.data?['data'] as List<dynamic>;
      return data
          .map((dynamic item) =>
              AttendanceModel.fromJson(item as Map<String, dynamic>).toDomain())
          .toList();
    } on DioException catch (e) {
      _mapError(e);
    }
  }

  @override
  Future<Attendance> markAttendance(Attendance attendance) async {
    try {
      final response = await _dio.post<Map<String, dynamic>>(
        '/attendance',
        data: <String, dynamic>{
          'id': attendance.id,
          'classId': attendance.classId,
          'studentId': attendance.studentId,
          'date': attendance.date,
          'status': attendance.status,
          'remarks': attendance.remarks,
        },
      );
      final data = response.data?['data'] as Map<String, dynamic>;
      return AttendanceModel.fromJson(data).toDomain();
    } on DioException catch (e) {
      _mapError(e);
    }
  }

  Never _mapError(DioException e) {
    if (e.response?.statusCode == 401) {
      throw const UnauthorizedException();
    }
    if (e.response == null) {
      throw const NetworkException();
    }
    final message = (e.response?.data is Map<String, dynamic>)
        ? ((e.response?.data as Map<String, dynamic>)['message'] as String? ??
            'Attendance error')
        : 'Attendance error';
    throw ServerException(message);
  }
}

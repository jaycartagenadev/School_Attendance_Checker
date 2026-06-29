import 'package:dio/dio.dart';

import '../../../../core/errors/app_exception.dart';
import '../../domain/entities/student.dart';
import '../../domain/repositories/students_repository.dart';
import '../models/student_model.dart';

class StudentsRepositoryImpl implements StudentsRepository {
  const StudentsRepositoryImpl(this._dio);

  final Dio _dio;

  @override
  Future<List<Student>> getStudents({
    int page = 1,
    int pageSize = 20,
    String? search,
  }) async {
    try {
      final response = await _dio.get<Map<String, dynamic>>(
        '/students',
        queryParameters: <String, dynamic>{
          'page': page,
          'pageSize': pageSize,
          if (search != null && search.isNotEmpty) 'search': search,
        },
      );
      final data = response.data?['data'] as Map<String, dynamic>;
      final items = data['items'] as List<dynamic>;
      return items
          .map((dynamic item) =>
              StudentModel.fromJson(item as Map<String, dynamic>).toDomain())
          .toList();
    } on DioException catch (e) {
      _mapError(e);
    }
  }

  @override
  Future<Student> getStudentById(String id) async {
    try {
      final response = await _dio.get<Map<String, dynamic>>('/students/$id');
      final data = response.data?['data'] as Map<String, dynamic>;
      return StudentModel.fromJson(data).toDomain();
    } on DioException catch (e) {
      _mapError(e);
    }
  }

  Never _mapError(DioException e) {
    switch (e.response?.statusCode) {
      case 404:
        throw const NotFoundException();
      case 401:
        throw const UnauthorizedException();
      case null:
        throw const NetworkException();
      default:
        final message = (e.response?.data is Map<String, dynamic>)
            ? ((e.response?.data as Map<String, dynamic>)['message']
                    as String? ??
                'Error')
            : 'Error';
        throw ServerException(message);
    }
  }
}

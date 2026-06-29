import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:riverpod_annotation/riverpod_annotation.dart';

import '../../../../core/api/api_client.dart';
import '../../data/repositories/students_repository_impl.dart';
import '../../domain/entities/student.dart';
import '../../domain/repositories/students_repository.dart';
import 'students_state.dart';

part 'students_provider.g.dart';

@riverpod
StudentsRepository studentsRepository(Ref ref) =>
    StudentsRepositoryImpl(ref.watch(apiClientProvider));

@riverpod
class StudentsNotifier extends _$StudentsNotifier {
  static const int _pageSize = 20;

  @override
  StudentsState build() => const StudentsState();

  Future<void> loadStudents({bool refresh = false}) async {
    if (state.isLoading) {
      return;
    }
    if (!refresh && !state.hasMore && state.students.isNotEmpty) {
      return;
    }

    final page = refresh ? 1 : state.currentPage;

    state = state.copyWith(isLoading: true, error: null);
    try {
      final repo = ref.read(studentsRepositoryProvider);
      final students = await repo.getStudents(
        page: page,
        pageSize: _pageSize,
        search: state.searchQuery,
      );
      state = state.copyWith(
        students: refresh ? students : <Student>[...state.students, ...students],
        currentPage: page + 1,
        hasMore: students.length == _pageSize,
        isLoading: false,
      );
    } catch (e) {
      state = state.copyWith(isLoading: false, error: e.toString());
    }
  }

  Future<void> search(String query) async {
    state = state.copyWith(
      searchQuery: query.isEmpty ? null : query,
      students: const <Student>[],
      currentPage: 1,
      hasMore: false,
    );
    await loadStudents(refresh: true);
  }
}


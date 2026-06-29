import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../../core/widgets/error_state_widget.dart';
import '../../../../core/widgets/loading_skeleton.dart';
import '../providers/students_provider.dart';
import '../widgets/student_list_item.dart';

class StudentsScreen extends ConsumerStatefulWidget {
  const StudentsScreen({super.key});

  @override
  ConsumerState<StudentsScreen> createState() => _StudentsScreenState();
}

class _StudentsScreenState extends ConsumerState<StudentsScreen> {
  final _scrollController = ScrollController();
  final _searchController = TextEditingController();

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addPostFrameCallback((_) {
      ref.read(studentsNotifierProvider.notifier).loadStudents(refresh: true);
    });
    _scrollController.addListener(_onScroll);
  }

  @override
  void dispose() {
    _scrollController
      ..removeListener(_onScroll)
      ..dispose();
    _searchController.dispose();
    super.dispose();
  }

  void _onScroll() {
    final state = ref.read(studentsNotifierProvider);
    if (!state.hasMore || state.isLoading) {
      return;
    }

    if (_scrollController.position.pixels >=
        _scrollController.position.maxScrollExtent - 200) {
      ref.read(studentsNotifierProvider.notifier).loadStudents();
    }
  }

  @override
  Widget build(BuildContext context) {
    final state = ref.watch(studentsNotifierProvider);

    return Scaffold(
      appBar: AppBar(
        title: const Text('Students'),
        bottom: PreferredSize(
          preferredSize: const Size.fromHeight(56),
          child: Padding(
            padding: const EdgeInsets.fromLTRB(16, 0, 16, 8),
            child: TextField(
              controller: _searchController,
              decoration: InputDecoration(
                hintText: 'Search students...',
                prefixIcon: const Icon(Icons.search),
                border: const OutlineInputBorder(),
                contentPadding: const EdgeInsets.symmetric(horizontal: 16),
                suffixIcon: _searchController.text.isNotEmpty
                    ? IconButton(
                        icon: const Icon(Icons.clear),
                        onPressed: () {
                          _searchController.clear();
                          setState(() {});
                          ref.read(studentsNotifierProvider.notifier).search('');
                        },
                      )
                    : null,
              ),
              onChanged: (String query) {
                setState(() {});
                ref.read(studentsNotifierProvider.notifier).search(query);
              },
            ),
          ),
        ),
      ),
      body: RefreshIndicator(
        onRefresh: () =>
            ref.read(studentsNotifierProvider.notifier).loadStudents(refresh: true),
        child: state.isLoading && state.students.isEmpty
            ? const ListLoadingSkeleton()
            : state.error != null && state.students.isEmpty
                ? ErrorStateWidget(
                    message: state.error!,
                    onRetry: () => ref
                        .read(studentsNotifierProvider.notifier)
                        .loadStudents(refresh: true),
                  )
                : ListView.builder(
                    controller: _scrollController,
                    itemCount: state.students.length + (state.hasMore ? 1 : 0),
                    itemBuilder: (BuildContext context, int index) {
                      if (index == state.students.length) {
                        return const Padding(
                          padding: EdgeInsets.all(16),
                          child: Center(child: CircularProgressIndicator()),
                        );
                      }
                      final student = state.students[index];
                      return StudentListItem(
                        student: student,
                        onTap: () =>
                            context.go('/dashboard/students/${student.id}'),
                      );
                    },
                  ),
      ),
    );
  }
}

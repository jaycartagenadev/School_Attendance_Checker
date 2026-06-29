import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:riverpod_annotation/riverpod_annotation.dart';

import '../../core/local_db/isar_service.dart';
import '../../core/utils/connectivity_service.dart';
import 'data/repositories/sync_repository_impl.dart';
import 'domain/repositories/sync_repository.dart';
import 'sync_manager.dart';

part 'sync_provider.g.dart';

@riverpod
ConnectivityService connectivityService(Ref ref) => ConnectivityService();

@riverpod
Future<SyncRepository> syncRepository(Ref ref) async {
  final isar = await ref.watch(isarProvider.future);
  return SyncRepositoryImpl(isar);
}

@riverpod
Future<SyncManager> syncManager(Ref ref) async {
  final repository = await ref.watch(syncRepositoryProvider.future);
  final connectivity = ref.watch(connectivityServiceProvider);

  final manager = SyncManager(
    repository: repository,
    connectivity: connectivity,
  );

  manager.startObserving();

  ref.onDispose(manager.dispose);

  return manager;
}

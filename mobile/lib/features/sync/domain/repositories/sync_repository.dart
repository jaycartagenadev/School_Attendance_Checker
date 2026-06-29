import '../entities/sync_operation.dart';
import '../entities/sync_queue_item.dart';

abstract class SyncRepository {
  Future<List<SyncQueueItem>> getPendingItems();
  Future<void> enqueue({
    required String entityType,
    required String entityId,
    required SyncOperation operation,
    required String payloadJson,
  });
  Future<void> markSyncing(int id);
  Future<void> markCompleted(int id);
  Future<void> markFailed(int id, {required int attempts});
  Future<void> resetFailed();
}

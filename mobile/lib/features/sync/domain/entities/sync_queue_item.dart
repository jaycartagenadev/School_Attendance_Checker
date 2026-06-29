import 'sync_operation.dart';
import 'sync_status.dart';

class SyncQueueItem {
  const SyncQueueItem({
    required this.id,
    required this.entityType,
    required this.entityId,
    required this.operation,
    required this.payloadJson,
    required this.attempts,
    required this.status,
    required this.createdAt,
    required this.updatedAt,
  });

  final int id;
  final String entityType;
  final String entityId;
  final SyncOperation operation;
  final String payloadJson;
  final int attempts;
  final SyncStatus status;
  final DateTime createdAt;
  final DateTime updatedAt;
}

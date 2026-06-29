import 'package:isar_community/isar.dart';

part 'sync_queue_model.g.dart';

enum SyncOperation { create, update, delete }
enum SyncStatus { pending, syncing, completed, failed }

@collection
class SyncQueueModel {
  Id id = Isar.autoIncrement;

  @Index()
  late String entityType;

  late String entityId;

  @enumerated
  late SyncOperation operation;

  late String payloadJson;

  int attempts = 0;

  @enumerated
  SyncStatus status = SyncStatus.pending;

  @Index()
  DateTime createdAt = DateTime.now();

  DateTime updatedAt = DateTime.now();
}


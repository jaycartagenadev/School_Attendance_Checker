import 'package:isar_community/isar.dart';

import '../../domain/entities/sync_operation.dart' as domain;
import '../../domain/entities/sync_queue_item.dart';
import '../../domain/entities/sync_status.dart' as domain;
import '../../domain/repositories/sync_repository.dart';
import '../models/sync_queue_model.dart';

class SyncRepositoryImpl implements SyncRepository {
  const SyncRepositoryImpl(this._isar);

  final Isar _isar;

  @override
  Future<List<SyncQueueItem>> getPendingItems() async {
    final records = await _isar.syncQueueModels
        .filter()
        .statusEqualTo(SyncStatus.pending)
        .sortByCreatedAt()
        .findAll();

    return records.map(_toDomain).toList();
  }

  @override
  Future<void> enqueue({
    required String entityType,
    required String entityId,
    required domain.SyncOperation operation,
    required String payloadJson,
  }) async {
    final model = SyncQueueModel()
      ..entityType = entityType
      ..entityId = entityId
      ..operation = switch (operation) {
        domain.SyncOperation.create => SyncOperation.create,
        domain.SyncOperation.update => SyncOperation.update,
        domain.SyncOperation.delete => SyncOperation.delete,
      }
      ..payloadJson = payloadJson
      ..status = SyncStatus.pending
      ..attempts = 0
      ..createdAt = DateTime.now()
      ..updatedAt = DateTime.now();

    await _isar.writeTxn(() => _isar.syncQueueModels.put(model));
  }

  @override
  Future<void> markCompleted(int id) {
    return _updateItem(id, status: SyncStatus.completed);
  }

  @override
  Future<void> markFailed(int id, {required int attempts}) {
    return _updateItem(id, status: SyncStatus.failed, attempts: attempts);
  }

  @override
  Future<void> markSyncing(int id) {
    return _updateItem(id, status: SyncStatus.syncing);
  }

  @override
  Future<void> resetFailed() async {
    final failed = await _isar.syncQueueModels
        .filter()
        .statusEqualTo(SyncStatus.failed)
        .findAll();

    if (failed.isEmpty) return;

    for (final item in failed) {
      item
        ..status = SyncStatus.pending
        ..attempts = 0
        ..updatedAt = DateTime.now();
    }
    await _isar.writeTxn(
      () => _isar.syncQueueModels.putAll(failed),
    );
  }

  Future<void> _updateItem(
    int id, {
    required SyncStatus status,
    int? attempts,
  }) async {
    final item = await _isar.syncQueueModels.get(id);
    if (item == null) {
      return;
    }

    item
      ..status = status
      ..updatedAt = DateTime.now();

    if (attempts != null) {
      item.attempts = attempts;
    }

    await _isar.writeTxn(() => _isar.syncQueueModels.put(item));
  }

  SyncQueueItem _toDomain(SyncQueueModel model) {
    return SyncQueueItem(
      id: model.id,
      entityType: model.entityType,
      entityId: model.entityId,
      operation: switch (model.operation) {
        SyncOperation.create => domain.SyncOperation.create,
        SyncOperation.update => domain.SyncOperation.update,
        SyncOperation.delete => domain.SyncOperation.delete,
      },
      payloadJson: model.payloadJson,
      attempts: model.attempts,
      status: switch (model.status) {
        SyncStatus.pending => domain.SyncStatus.pending,
        SyncStatus.syncing => domain.SyncStatus.syncing,
        SyncStatus.completed => domain.SyncStatus.completed,
        SyncStatus.failed => domain.SyncStatus.failed,
      },
      createdAt: model.createdAt,
      updatedAt: model.updatedAt,
    );
  }
}


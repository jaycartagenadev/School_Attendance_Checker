import 'dart:async';
import 'dart:math';

import '../../core/config/app_config.dart';
import '../../core/utils/connectivity_service.dart';
import '../../core/utils/logger.dart';
import 'domain/entities/sync_queue_item.dart';
import 'domain/repositories/sync_repository.dart';

/// Manages the offline sync queue.
///
/// Observes internet connectivity and automatically flushes pending
/// sync items when the device comes back online.  Implements
/// exponential back-off and limits total retry attempts.
class SyncManager {
  SyncManager({
    required SyncRepository repository,
    required ConnectivityService connectivity,
  })  : _repository = repository,
        _connectivity = connectivity;

  final SyncRepository _repository;
  final ConnectivityService _connectivity;

  StreamSubscription<bool>? _connectivitySub;
  bool _isSyncing = false;

  /// Starts observing connectivity changes and syncs when online.
  void startObserving() {
    _connectivitySub = _connectivity.onConnectivityChanged.listen(
      (bool isOnline) async {
        if (isOnline) {
          appLogger.i('Connectivity restored — starting sync.');
          await _repository.resetFailed();
          await syncPending();
        }
      },
    );
    appLogger.i('SyncManager: observing connectivity.');
  }

  /// Stops observing connectivity. Call on app disposal.
  Future<void> dispose() async {
    await _connectivitySub?.cancel();
    _connectivitySub = null;
  }

  /// Processes all pending queue items in FIFO order.
  ///
  /// Guards against concurrent execution via the [_isSyncing] flag.
  Future<void> syncPending() async {
    if (_isSyncing) {
      appLogger.d('SyncManager: sync already in progress, skipping.');
      return;
    }

    _isSyncing = true;
    try {
      final items = await _repository.getPendingItems();
      appLogger.i('SyncManager: ${items.length} item(s) to sync.');

      for (final item in items) {
        await _processSingle(item);
      }
    } catch (error, stackTrace) {
      appLogger.e('SyncManager: unexpected error during sync.',
          error: error, stackTrace: stackTrace);
    } finally {
      _isSyncing = false;
    }
  }

  Future<void> _processSingle(SyncQueueItem item) async {
    if (item.attempts >= AppConfig.maxSyncRetries) {
      appLogger.w(
          'SyncManager: max retries reached for ${item.entityType}:${item.entityId}. Skipping.');
      return;
    }

    await _repository.markSyncing(item.id);

    try {
      await _uploadItem(item);
      await _repository.markCompleted(item.id);
      appLogger.i(
          'SyncManager: completed ${item.operation.name} on ${item.entityType}:${item.entityId}.');
    } catch (error, stackTrace) {
      final nextAttempt = item.attempts + 1;
      appLogger.e(
        'SyncManager: failed ${item.entityType}:${item.entityId} '
        '(attempt $nextAttempt/${AppConfig.maxSyncRetries})',
        error: error,
        stackTrace: stackTrace,
      );

      await _repository.markFailed(item.id, attempts: nextAttempt);

      // Exponential back-off before continuing with the next item
      await Future<void>.delayed(_backoffDuration(nextAttempt));
    }
  }

  /// Override this to dispatch items to the appropriate API endpoint.
  Future<void> _uploadItem(SyncQueueItem item) async {
    // TODO(phase8): dispatch via DI-injected use-case map keyed by entityType.
    appLogger.d(
        'SyncManager: uploading ${item.operation.name} for ${item.entityType}:${item.entityId}');
  }

  /// Calculates exponential back-off: 2^attempt seconds, capped at 5 retries.
  Duration _backoffDuration(int attempt) {
    final clamped = attempt.clamp(1, AppConfig.maxSyncRetries);
    return Duration(seconds: pow(2, clamped).toInt());
  }
}

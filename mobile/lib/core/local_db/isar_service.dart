import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:isar_community/isar.dart';
import 'package:path_provider/path_provider.dart';
import 'package:riverpod_annotation/riverpod_annotation.dart';

import '../../features/sync/data/models/sync_queue_model.dart';

part 'isar_service.g.dart';

@riverpod
Future<Isar> isar(Ref ref) async {
  final dir = await getApplicationDocumentsDirectory();
  return Isar.open(
    <CollectionSchema<dynamic>>[SyncQueueModelSchema],
    directory: dir.path,
  );
}


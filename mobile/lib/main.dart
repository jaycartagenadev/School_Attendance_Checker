import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import 'core/config/router.dart';
import 'core/config/theme.dart';
import 'core/utils/logger.dart';
import 'core/widgets/offline_banner.dart';
import 'features/sync/sync_provider.dart';

void main() {
  runApp(const ProviderScope(child: SchoolAttendanceApp()));
}

class SchoolAttendanceApp extends ConsumerWidget {
  const SchoolAttendanceApp({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final router = ref.watch(routerProvider);

    // Eagerly initialize SyncManager so it starts observing connectivity.
    ref.watch(syncManagerProvider).whenData(
          (manager) => appLogger.i('SyncManager initialized.'),
        );

    return MaterialApp.router(
      title: 'School Attendance',
      theme: lightTheme,
      darkTheme: darkTheme,
      themeMode: ThemeMode.system,
      routerConfig: router,
      builder: (BuildContext context, Widget? child) =>
          OfflineBanner(child: child ?? const SizedBox()),
    );
  }
}

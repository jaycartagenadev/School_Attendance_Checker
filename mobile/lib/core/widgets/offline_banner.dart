import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:riverpod_annotation/riverpod_annotation.dart';

import '../utils/connectivity_service.dart';

part 'offline_banner.g.dart';

@riverpod
Stream<bool> isOnline(Ref ref) =>
    ref.watch(connectivityServiceProvider).onConnectivityChanged;

@riverpod
ConnectivityService connectivityService(Ref ref) => ConnectivityService();

class OfflineBanner extends ConsumerWidget {
  const OfflineBanner({super.key, required this.child});

  final Widget child;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final onlineAsync = ref.watch(isOnlineProvider);

    return Column(
      children: [
        onlineAsync.when(
          data: (bool online) => online
              ? const SizedBox.shrink()
              : ColoredBox(
                  color: Colors.red.shade700,
                  child: const SizedBox(
                    width: double.infinity,
                    child: Padding(
                      padding: EdgeInsets.symmetric(vertical: 6),
                      child: Text(
                        '⚠️  No internet connection — working offline',
                        textAlign: TextAlign.center,
                        style: TextStyle(color: Colors.white, fontSize: 12),
                      ),
                    ),
                  ),
                ),
          loading: () => const SizedBox.shrink(),
          error: (_, _) => const SizedBox.shrink(),
        ),
        Expanded(child: child),
      ],
    );
  }
}


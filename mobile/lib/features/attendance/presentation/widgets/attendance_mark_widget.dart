import 'package:flutter/material.dart';

class AttendanceMarkWidget extends StatelessWidget {
  const AttendanceMarkWidget({
    super.key,
    required this.onSelected,
    this.selectedStatus,
  });

  final ValueChanged<String> onSelected;
  final String? selectedStatus;

  @override
  Widget build(BuildContext context) {
    const statuses = <String>['Present', 'Late', 'Absent'];

    return Wrap(
      spacing: 8,
      children: statuses
          .map(
            (String status) => ChoiceChip(
              label: Text(status),
              selected: selectedStatus == status,
              onSelected: (_) => onSelected(status),
            ),
          )
          .toList(),
    );
  }
}

import 'package:flutter/material.dart';

class StudentForm extends StatelessWidget {
  const StudentForm({
    super.key,
    required this.firstNameController,
    required this.lastNameController,
    required this.studentNumberController,
    required this.onSubmit,
    this.submitLabel = 'Save Student',
  });

  final TextEditingController firstNameController;
  final TextEditingController lastNameController;
  final TextEditingController studentNumberController;
  final VoidCallback onSubmit;
  final String submitLabel;

  @override
  Widget build(BuildContext context) {
    return Column(
      children: [
        TextField(
          controller: firstNameController,
          decoration: const InputDecoration(labelText: 'First name'),
        ),
        const SizedBox(height: 12),
        TextField(
          controller: lastNameController,
          decoration: const InputDecoration(labelText: 'Last name'),
        ),
        const SizedBox(height: 12),
        TextField(
          controller: studentNumberController,
          decoration: const InputDecoration(labelText: 'Student number'),
        ),
        const SizedBox(height: 20),
        FilledButton(onPressed: onSubmit, child: Text(submitLabel)),
      ],
    );
  }
}

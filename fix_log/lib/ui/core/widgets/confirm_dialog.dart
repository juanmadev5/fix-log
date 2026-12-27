import 'package:go_router/go_router.dart';
import 'package:material_ui/material_ui.dart';

import '../strings.dart';

class ConfirmDialog extends StatelessWidget {
  const ConfirmDialog({
    super.key,
    required this.title,
    required this.message,
    required this.confirmLabel,
  });

  final String title;
  final String message;
  final String confirmLabel;

  /// Shows the dialog and returns whether the user confirmed.
  Future<bool> show(BuildContext context) async {
    final isConfirmed = await showDialog<bool>(
      context: context,
      builder: (_) => this,
    );
    return isConfirmed ?? false;
  }

  @override
  Widget build(BuildContext context) {
    return AlertDialog(
      title: Text(title),
      content: Text(message),
      actions: [
        TextButton(
          onPressed: () => context.pop(false),
          child: const Text(AppStrings.cancel),
        ),
        TextButton(
          onPressed: () => context.pop(true),
          child: Text(
            confirmLabel,
            style: TextStyle(color: Theme.of(context).colorScheme.error),
          ),
        ),
      ],
    );
  }
}

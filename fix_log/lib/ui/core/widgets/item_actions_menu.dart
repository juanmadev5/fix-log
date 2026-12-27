import 'package:material_ui/material_ui.dart';

import '../strings.dart';
import '../theme/app_dimensions.dart';

/// Edit and delete menu of a list item.
class ItemActionsMenu extends StatelessWidget {
  const ItemActionsMenu({
    super.key,
    required this.onEdit,
    required this.onDelete,
  });

  final VoidCallback onEdit;
  final VoidCallback onDelete;

  @override
  Widget build(BuildContext context) {
    final colorScheme = Theme.of(context).colorScheme;

    return PopupMenuButton<void>(
      icon: Icon(Icons.more_vert, color: colorScheme.onSurfaceVariant),
      itemBuilder: (_) => [
        PopupMenuItem(
          onTap: onEdit,
          child: const _ActionLabel(
            icon: Icons.edit_outlined,
            label: AppStrings.edit,
          ),
        ),
        PopupMenuItem(
          onTap: onDelete,
          child: _ActionLabel(
            icon: Icons.delete_outline,
            label: AppStrings.delete,
            color: colorScheme.error,
          ),
        ),
      ],
    );
  }
}

class _ActionLabel extends StatelessWidget {
  const _ActionLabel({required this.icon, required this.label, this.color});

  final IconData icon;
  final String label;
  final Color? color;

  @override
  Widget build(BuildContext context) {
    return Row(
      children: [
        Icon(icon, size: AppDimensions.iconMd, color: color),
        const SizedBox(width: AppDimensions.spacingLg),
        Text(label, style: TextStyle(color: color)),
      ],
    );
  }
}

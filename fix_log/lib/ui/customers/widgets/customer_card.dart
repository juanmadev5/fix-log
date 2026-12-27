import 'package:material_ui/material_ui.dart';

import '../../../domain/models/customer.dart';
import '../../core/strings.dart';
import '../../core/theme/app_dimensions.dart';
import '../../core/widgets/confirm_dialog.dart';
import '../../core/widgets/icon_caption.dart';
import '../../core/widgets/initials_avatar.dart';
import '../../core/widgets/item_actions_menu.dart';
import '../../core/widgets/item_card.dart';

class CustomerCard extends StatelessWidget {
  const CustomerCard({
    super.key,
    required this.customer,
    required this.onEdit,
    required this.onDelete,
  });

  final Customer customer;
  final VoidCallback onEdit;
  final VoidCallback onDelete;

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;

    return ItemCard(
      onTap: onEdit,
      leading: InitialsAvatar(name: customer.name),
      content: [
        Text(customer.name, style: textTheme.titleMedium),
        const SizedBox(height: AppDimensions.spacingXxs),
        Text(customer.email, style: textTheme.bodyMedium),
        IconCaption(icon: Icons.phone_outlined, text: customer.phoneNumber),
      ],
      trailing: ItemActionsMenu(
        onEdit: onEdit,
        onDelete: () => _confirmDelete(context),
      ),
    );
  }

  Future<void> _confirmDelete(BuildContext context) async {
    final isConfirmed = await ConfirmDialog(
      title: AppStrings.deleteCustomerTitle,
      message: AppStrings.deleteCustomerConfirmation(customer.name),
      confirmLabel: AppStrings.delete,
    ).show(context);
    if (isConfirmed) onDelete();
  }
}

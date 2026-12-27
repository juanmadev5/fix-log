import 'package:material_ui/material_ui.dart';

import '../../../domain/models/expense.dart';
import '../../../utils/formatters.dart';
import '../../core/strings.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_dimensions.dart';
import '../../core/widgets/confirm_dialog.dart';
import '../../core/widgets/icon_badge.dart';
import '../../core/widgets/info_chip.dart';
import '../../core/widgets/item_actions_menu.dart';
import '../../core/widgets/item_card.dart';

class ExpenseCard extends StatelessWidget {
  const ExpenseCard({
    super.key,
    required this.expense,
    required this.onEdit,
    required this.onDelete,
  });

  final Expense expense;
  final VoidCallback onEdit;
  final VoidCallback onDelete;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return ItemCard(
      onTap: onEdit,
      leading: IconBadge(
        icon: Icons.receipt_long_outlined,
        color: theme.colorScheme.onTertiaryContainer,
        backgroundColor: theme.colorScheme.tertiaryContainer,
      ),
      content: [
        Text(expense.title, style: theme.textTheme.titleMedium),
        const SizedBox(height: AppDimensions.spacingXxs),
        Text(
          expense.details,
          style: theme.textTheme.bodyMedium,
          maxLines: 1,
          overflow: TextOverflow.ellipsis,
        ),
        const SizedBox(height: AppDimensions.spacingXs),
        _ExpenseAmounts(expense: expense),
      ],
      trailing: ItemActionsMenu(
        onEdit: onEdit,
        onDelete: () => _confirmDelete(context),
      ),
    );
  }

  Future<void> _confirmDelete(BuildContext context) async {
    final isConfirmed = await ConfirmDialog(
      title: AppStrings.deleteExpenseTitle,
      message: AppStrings.deleteExpenseConfirmation(expense.title),
      confirmLabel: AppStrings.delete,
    ).show(context);
    if (isConfirmed) onDelete();
  }
}

class _ExpenseAmounts extends StatelessWidget {
  const _ExpenseAmounts({required this.expense});

  final Expense expense;

  @override
  Widget build(BuildContext context) {
    final price = AppStrings.guaranies(formatAmount(expense.price));
    final total = AppStrings.guaranies(formatAmount(expense.total));

    return Wrap(
      spacing: AppDimensions.spacingSm,
      runSpacing: AppDimensions.spacingXs,
      children: [
        InfoChip(label: price, color: AppColors.success),
        InfoChip(
          label: AppStrings.quantityOf(expense.quantity),
          color: Theme.of(context).colorScheme.primary,
        ),
        InfoChip(
          label: '${AppStrings.total}: $total',
          color: AppColors.warning,
        ),
      ],
    );
  }
}

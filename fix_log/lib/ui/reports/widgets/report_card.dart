import 'package:material_ui/material_ui.dart';

import '../../../domain/models/report.dart';
import '../../../utils/formatters.dart';
import '../../core/strings.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_dimensions.dart';
import '../../core/widgets/confirm_dialog.dart';
import '../../core/widgets/icon_badge.dart';
import '../../core/widgets/icon_caption.dart';
import '../../core/widgets/info_chip.dart';
import '../../core/widgets/item_actions_menu.dart';
import '../../core/widgets/item_card.dart';

class ReportCard extends StatelessWidget {
  const ReportCard({
    super.key,
    required this.report,
    required this.onEdit,
    required this.onDelete,
  });

  final Report report;
  final VoidCallback onEdit;
  final VoidCallback onDelete;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return ItemCard(
      onTap: onEdit,
      leading: IconBadge(
        icon: Icons.bar_chart_outlined,
        color: theme.colorScheme.onSecondaryContainer,
        backgroundColor: theme.colorScheme.secondaryContainer,
      ),
      content: [
        Text(
          report.details,
          style: theme.textTheme.titleMedium,
          maxLines: 2,
          overflow: TextOverflow.ellipsis,
        ),
        const SizedBox(height: AppDimensions.spacingXs),
        IconCaption(
          icon: Icons.calendar_today_outlined,
          text: formatDate(report.date),
        ),
        const SizedBox(height: AppDimensions.spacingXs),
        InfoChip(
          label: AppStrings.guaranies(formatAmount(report.cost)),
          color: theme.colorScheme.primary,
          icon: Icons.monetization_on_outlined,
        ),
        const SizedBox(height: AppDimensions.spacingSm),
        Wrap(
          spacing: AppDimensions.spacingSm,
          runSpacing: AppDimensions.spacingXs,
          children: [
            _CompletionChip(isCompleted: report.isCompleted),
            _PaymentChip(isPaid: report.isPaid),
          ],
        ),
      ],
      trailing: ItemActionsMenu(
        onEdit: onEdit,
        onDelete: () => _confirmDelete(context),
      ),
    );
  }

  Future<void> _confirmDelete(BuildContext context) async {
    final isConfirmed = await const ConfirmDialog(
      title: AppStrings.deleteReportTitle,
      message: AppStrings.deleteReportConfirmation,
      confirmLabel: AppStrings.delete,
    ).show(context);
    if (isConfirmed) onDelete();
  }
}

class _CompletionChip extends StatelessWidget {
  const _CompletionChip({required this.isCompleted});

  final bool isCompleted;

  @override
  Widget build(BuildContext context) {
    if (isCompleted) {
      return const InfoChip(
        label: AppStrings.completed,
        color: AppColors.success,
        icon: Icons.check_circle_outline,
      );
    }

    return const InfoChip(
      label: AppStrings.pending,
      color: AppColors.warning,
      icon: Icons.pending_outlined,
    );
  }
}

class _PaymentChip extends StatelessWidget {
  const _PaymentChip({required this.isPaid});

  final bool isPaid;

  @override
  Widget build(BuildContext context) {
    if (isPaid) {
      return const InfoChip(
        label: AppStrings.paid,
        color: AppColors.success,
        icon: Icons.payments_outlined,
      );
    }

    return InfoChip(
      label: AppStrings.unpaid,
      color: Theme.of(context).colorScheme.error,
      icon: Icons.money_off_outlined,
    );
  }
}

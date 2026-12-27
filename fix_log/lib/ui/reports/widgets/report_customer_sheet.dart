import 'package:go_router/go_router.dart';
import 'package:material_ui/material_ui.dart';

import '../../../domain/models/customer.dart';
import '../../core/strings.dart';
import '../../core/theme/app_dimensions.dart';
import '../../core/widgets/icon_caption.dart';
import '../../core/widgets/initials_avatar.dart';
import '../../core/widgets/item_card.dart';

/// Bottom sheet that searches a customer and pops with the chosen one.
class ReportCustomerSheet extends StatefulWidget {
  const ReportCustomerSheet({
    super.key,
    required this.customers,
    required this.selectedCustomer,
  });

  final List<Customer> customers;
  final Customer? selectedCustomer;

  @override
  State<ReportCustomerSheet> createState() => _ReportCustomerSheetState();
}

class _ReportCustomerSheetState extends State<ReportCustomerSheet> {
  static const _initialSize = 0.75;
  static const _minSize = 0.4;
  static const _maxSize = 0.95;

  final _searchController = TextEditingController();

  @override
  void dispose() {
    _searchController.dispose();
    super.dispose();
  }

  List<Customer> _findMatches(String searchText) {
    final normalizedText = searchText.toLowerCase();
    return widget.customers.where((customer) {
      final searchableFields = [
        customer.name,
        customer.email,
        customer.phoneNumber,
      ];
      return searchableFields.any(
        (field) => field.toLowerCase().contains(normalizedText),
      );
    }).toList();
  }

  @override
  Widget build(BuildContext context) {
    return DraggableScrollableSheet(
      initialChildSize: _initialSize,
      minChildSize: _minSize,
      maxChildSize: _maxSize,
      builder: (context, scrollController) => Material(
        color: Theme.of(context).colorScheme.surface,
        borderRadius: const BorderRadius.vertical(
          top: Radius.circular(AppDimensions.radiusSheet),
        ),
        child: ValueListenableBuilder(
          valueListenable: _searchController,
          builder: (_, searchValue, _) => Column(
            children: [
              const _SheetHeader(),
              _SearchField(controller: _searchController),
              Expanded(
                child: _CustomerMatches(
                  matches: _findMatches(searchValue.text),
                  selectedCustomer: widget.selectedCustomer,
                  scrollController: scrollController,
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _SheetHeader extends StatelessWidget {
  const _SheetHeader();

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.fromLTRB(
        AppDimensions.spacing2xl,
        AppDimensions.spacingXl,
        AppDimensions.spacing2xl,
        AppDimensions.spacingMd,
      ),
      child: Row(
        children: [
          Expanded(
            child: Text(
              AppStrings.selectCustomer,
              style: Theme.of(context).textTheme.titleLarge,
            ),
          ),
          IconButton(
            icon: const Icon(Icons.close),
            onPressed: () => context.pop(),
          ),
        ],
      ),
    );
  }
}

class _SearchField extends StatelessWidget {
  const _SearchField({required this.controller});

  final TextEditingController controller;

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.symmetric(
        horizontal: AppDimensions.spacingXl,
        vertical: AppDimensions.spacingXs,
      ),
      child: TextField(
        controller: controller,
        autofocus: true,
        decoration: InputDecoration(
          hintText: AppStrings.searchCustomerHint,
          prefixIcon: const Icon(Icons.search, size: AppDimensions.iconLg),
          suffixIcon: controller.text.isEmpty
              ? null
              : IconButton(
                  icon: const Icon(Icons.clear, size: AppDimensions.iconMd),
                  onPressed: controller.clear,
                ),
        ),
      ),
    );
  }
}

class _CustomerMatches extends StatelessWidget {
  const _CustomerMatches({
    required this.matches,
    required this.selectedCustomer,
    required this.scrollController,
  });

  final List<Customer> matches;
  final Customer? selectedCustomer;
  final ScrollController scrollController;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    if (matches.isEmpty) {
      return Center(
        child: Text(AppStrings.noResults, style: theme.textTheme.bodyMedium),
      );
    }

    return ListView.builder(
      controller: scrollController,
      padding: const EdgeInsets.fromLTRB(
        AppDimensions.spacingXl,
        AppDimensions.spacingXs,
        AppDimensions.spacingXl,
        AppDimensions.spacing3xl,
      ),
      itemCount: matches.length,
      itemBuilder: (context, index) {
        final customer = matches[index];
        return ItemCard(
          onTap: () => context.pop(customer),
          leading: InitialsAvatar(name: customer.name),
          content: [
            Text(customer.name, style: theme.textTheme.titleMedium),
            IconCaption(icon: Icons.email_outlined, text: customer.email),
            IconCaption(icon: Icons.phone_outlined, text: customer.phoneNumber),
          ],
          trailing: customer.id == selectedCustomer?.id
              ? Icon(
                  Icons.check_circle,
                  color: theme.colorScheme.primary,
                  size: AppDimensions.iconLg,
                )
              : null,
        );
      },
    );
  }
}

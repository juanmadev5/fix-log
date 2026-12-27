import 'package:material_ui/material_ui.dart';

import '../../../domain/models/customer.dart';
import '../../core/strings.dart';
import '../../core/theme/app_dimensions.dart';
import 'report_customer_sheet.dart';

/// Form field that opens the customer picker and requires a selection.
class ReportCustomerField extends StatelessWidget {
  const ReportCustomerField({
    super.key,
    required this.customers,
    required this.selectedCustomer,
    required this.isLoading,
    required this.onReload,
    required this.onSelected,
  });

  final List<Customer> customers;
  final Customer? selectedCustomer;
  final bool isLoading;

  /// Loads the customers again, or `null` when they didn't fail to load.
  final VoidCallback? onReload;
  final ValueChanged<Customer> onSelected;

  @override
  Widget build(BuildContext context) {
    return FormField<Customer>(
      validator: (_) {
        if (selectedCustomer == null) return AppStrings.selectACustomer;
        return null;
      },
      builder: (field) => InkWell(
        borderRadius: BorderRadius.circular(AppDimensions.radiusControl),
        onTap: isLoading ? null : onReload ?? () => _pickCustomer(context),
        child: InputDecorator(
          isEmpty: selectedCustomer == null,
          decoration: InputDecoration(
            labelText: isLoading
                ? AppStrings.loadingCustomers
                : AppStrings.selectCustomer,
            errorText: selectedCustomer == null ? field.errorText : null,
            prefixIcon: const Icon(
              Icons.person_search_outlined,
              size: AppDimensions.iconLg,
            ),
            suffixIcon: Icon(
              onReload == null ? Icons.arrow_drop_down : Icons.refresh,
            ),
          ),
          child: _buildSelection(context),
        ),
      ),
    );
  }

  Widget? _buildSelection(BuildContext context) {
    final customer = selectedCustomer;
    if (customer == null) return null;

    final textTheme = Theme.of(context).textTheme;
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text(customer.name, style: textTheme.titleMedium),
        Text(
          '${customer.email}  ·  ${customer.phoneNumber}',
          style: textTheme.bodyMedium?.copyWith(
            fontSize: AppDimensions.fontCaption,
          ),
        ),
      ],
    );
  }

  Future<void> _pickCustomer(BuildContext context) async {
    final pickedCustomer = await showModalBottomSheet<Customer>(
      context: context,
      isScrollControlled: true,
      useSafeArea: true,
      backgroundColor: Colors.transparent,
      builder: (_) => ReportCustomerSheet(
        customers: customers,
        selectedCustomer: selectedCustomer,
      ),
    );
    if (pickedCustomer == null) return;

    onSelected(pickedCustomer);
  }
}

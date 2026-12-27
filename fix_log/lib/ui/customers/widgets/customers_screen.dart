import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:material_ui/material_ui.dart';

import '../../../domain/models/customer.dart';
import '../../../routing/route_paths.dart';
import '../../core/strings.dart';
import '../../core/widgets/empty_state.dart';
import '../../core/widgets/resource_list.dart';
import '../../core/widgets/shimmer_list.dart';
import '../view_models/customers_cubit.dart';
import '../view_models/customers_state.dart';
import 'customer_card.dart';

class CustomersScreen extends StatelessWidget {
  const CustomersScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final customersCubit = context.read<CustomersCubit>();

    return BlocBuilder<CustomersCubit, CustomersState>(
      builder: (context, state) {
        if (state is CustomersLoading && state.customers.isEmpty) {
          return const ShimmerList();
        }

        return ResourceList(
          itemCount: state.customers.length,
          itemBuilder: (_, index) {
            final customer = state.customers[index];
            return CustomerCard(
              customer: customer,
              onEdit: () =>
                  _openForm(context, RoutePaths.customerEdit, customer),
              onDelete: () => customersCubit.delete(customer),
            );
          },
          emptyState: const EmptyState(
            icon: Icons.people_outline,
            title: AppStrings.noCustomers,
            subtitle: AppStrings.noCustomersSubtitle,
          ),
          exception: switch (state) {
            CustomersFailed(:final exception) => exception,
            CustomersLoading() || CustomersLoaded() => null,
          },
          onRefresh: customersCubit.load,
          onAdd: () => _openForm(context, RoutePaths.customerNew),
        );
      },
    );
  }

  Future<void> _openForm(
    BuildContext context,
    String formPath, [
    Customer? customer,
  ]) async {
    final customersCubit = context.read<CustomersCubit>();
    final savedCustomer = await context.push<Customer>(
      formPath,
      extra: customer,
    );
    if (savedCustomer == null || customersCubit.isClosed) return;

    customersCubit.showSaved(savedCustomer);
  }
}

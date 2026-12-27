import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:material_ui/material_ui.dart';

import '../../../domain/models/expense.dart';
import '../../../routing/route_paths.dart';
import '../../core/strings.dart';
import '../../core/widgets/empty_state.dart';
import '../../core/widgets/resource_list.dart';
import '../../core/widgets/shimmer_list.dart';
import '../view_models/expenses_cubit.dart';
import '../view_models/expenses_state.dart';
import 'expense_card.dart';

class ExpensesScreen extends StatelessWidget {
  const ExpensesScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final expensesCubit = context.read<ExpensesCubit>();

    return BlocBuilder<ExpensesCubit, ExpensesState>(
      builder: (context, state) {
        if (state is ExpensesLoading && state.expenses.isEmpty) {
          return const ShimmerList();
        }

        return ResourceList(
          itemCount: state.expenses.length,
          itemBuilder: (_, index) {
            final expense = state.expenses[index];
            return ExpenseCard(
              expense: expense,
              onEdit: () => _openForm(context, RoutePaths.expenseEdit, expense),
              onDelete: () => expensesCubit.delete(expense),
            );
          },
          emptyState: const EmptyState(
            icon: Icons.receipt_long_outlined,
            title: AppStrings.noExpenses,
            subtitle: AppStrings.noExpensesSubtitle,
          ),
          exception: switch (state) {
            ExpensesFailed(:final exception) => exception,
            ExpensesLoading() || ExpensesLoaded() => null,
          },
          onRefresh: expensesCubit.load,
          onAdd: () => _openForm(context, RoutePaths.expenseNew),
        );
      },
    );
  }

  Future<void> _openForm(
    BuildContext context,
    String formPath, [
    Expense? expense,
  ]) async {
    final expensesCubit = context.read<ExpensesCubit>();
    final savedExpense = await context.push<Expense>(formPath, extra: expense);
    if (savedExpense == null || expensesCubit.isClosed) return;

    expensesCubit.showSaved(savedExpense);
  }
}

import '../../../domain/models/app_exceptions.dart';
import '../../../domain/models/expense.dart';

sealed class ExpensesState {
  const ExpensesState(this.expenses);

  final List<Expense> expenses;
}

final class ExpensesLoading extends ExpensesState {
  const ExpensesLoading(super.expenses);
}

final class ExpensesLoaded extends ExpensesState {
  const ExpensesLoaded(super.expenses);
}

final class ExpensesFailed extends ExpensesState {
  const ExpensesFailed(super.expenses, this.exception);

  final AppException exception;
}

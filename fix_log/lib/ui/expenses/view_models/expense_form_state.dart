import '../../../domain/models/app_exceptions.dart';
import '../../../domain/models/expense.dart';

sealed class ExpenseFormState {
  const ExpenseFormState();
}

final class ExpenseFormEditing extends ExpenseFormState {
  const ExpenseFormEditing();
}

final class ExpenseFormSaving extends ExpenseFormState {
  const ExpenseFormSaving();
}

final class ExpenseFormSaved extends ExpenseFormState {
  const ExpenseFormSaved(this.expense);

  final Expense expense;
}

final class ExpenseFormFailed extends ExpenseFormState {
  const ExpenseFormFailed(this.exception);

  final AppException exception;
}

import 'package:flutter_bloc/flutter_bloc.dart';

import '../../../domain/models/app_exceptions.dart';
import '../../../domain/models/expense.dart';
import '../../../domain/repositories/expense_repository.dart';
import 'expenses_state.dart';

class ExpensesCubit extends Cubit<ExpensesState> {
  ExpensesCubit(this._expenseRepository) : super(const ExpensesLoading([]));

  final ExpenseRepository _expenseRepository;

  Future<void> load() async {
    emit(ExpensesLoading(state.expenses));
    try {
      _emitIfOpen(ExpensesLoaded(await _expenseRepository.fetchExpenses()));
    } on AppException catch (appException) {
      _emitIfOpen(ExpensesFailed(const [], appException));
    }
  }

  Future<void> delete(Expense expense) async {
    emit(ExpensesLoading(state.expenses));
    try {
      await _expenseRepository.deleteExpense(expense.id);
      final remainingExpenses = state.expenses
          .where((existingExpense) => existingExpense.id != expense.id)
          .toList();
      _emitIfOpen(ExpensesLoaded(remainingExpenses));
    } on AppException catch (appException) {
      _emitIfOpen(ExpensesFailed(state.expenses, appException));
    }
  }

  /// Shows an expense saved in its form, replacing its previous version if any.
  void showSaved(Expense savedExpense) {
    final isNew = state.expenses.every(
      (existingExpense) => existingExpense.id != savedExpense.id,
    );
    emit(
      ExpensesLoaded([
        for (final existingExpense in state.expenses)
          if (existingExpense.id == savedExpense.id)
            savedExpense
          else
            existingExpense,
        if (isNew) savedExpense,
      ]),
    );
  }

  // The session may end, closing this screen, before a request answers.
  void _emitIfOpen(ExpensesState nextState) {
    if (isClosed) return;
    emit(nextState);
  }
}

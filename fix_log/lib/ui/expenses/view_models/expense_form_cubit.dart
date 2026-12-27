import 'package:flutter_bloc/flutter_bloc.dart';

import '../../../domain/models/app_exceptions.dart';
import '../../../domain/models/expense.dart';
import '../../../domain/repositories/expense_repository.dart';
import 'expense_form_state.dart';

class ExpenseFormCubit extends Cubit<ExpenseFormState> {
  ExpenseFormCubit(this._expenseRepository) : super(const ExpenseFormEditing());

  final ExpenseRepository _expenseRepository;

  Future<void> createExpense(
    String title,
    String details,
    double price,
    int quantity,
  ) {
    return _save(
      () => _expenseRepository.createExpense(title, details, price, quantity),
    );
  }

  Future<void> updateExpense(Expense expense) {
    return _save(() => _expenseRepository.updateExpense(expense));
  }

  Future<void> _save(Future<Expense> Function() saveRequest) async {
    emit(const ExpenseFormSaving());
    try {
      _emitIfOpen(ExpenseFormSaved(await saveRequest()));
    } on AppException catch (appException) {
      _emitIfOpen(ExpenseFormFailed(appException));
    }
  }

  // The user may leave the form before the request answers.
  void _emitIfOpen(ExpenseFormState nextState) {
    if (isClosed) return;
    emit(nextState);
  }
}

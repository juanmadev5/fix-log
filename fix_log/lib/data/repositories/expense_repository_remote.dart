import '../../domain/models/app_exceptions.dart';
import '../../domain/models/expense.dart';
import '../../domain/models/expense_exceptions.dart';
import '../../domain/repositories/expense_repository.dart';
import '../../utils/api_error_mapper.dart';
import '../models/expense_api_model.dart';
import '../models/expense_request_api_model.dart';
import '../services/expenses_api_service.dart';

class ExpenseRepositoryRemote implements ExpenseRepository {
  ExpenseRepositoryRemote(this._expensesApiService);

  static const _knownErrors = <String, AppException>{
    ExpenseNotFoundException.errorCode: ExpenseNotFoundException(),
  };

  final ExpensesApiService _expensesApiService;

  @override
  Future<List<Expense>> fetchExpenses() {
    return guardApiCall(() async {
      final expenseApiModels = await _expensesApiService.fetchExpenses();
      return expenseApiModels.map(_toExpense).toList();
    });
  }

  @override
  Future<Expense> createExpense(
    String title,
    String details,
    double price,
    int quantity,
  ) {
    return guardApiCall(() async {
      final request = ExpenseRequestApiModel(
        title: title,
        details: details,
        price: price,
        quantity: quantity,
      );
      return _toExpense(await _expensesApiService.createExpense(request));
    }, knownErrors: _knownErrors);
  }

  @override
  Future<Expense> updateExpense(Expense expense) {
    return guardApiCall(() async {
      final request = ExpenseRequestApiModel(
        title: expense.title,
        details: expense.details,
        price: expense.price,
        quantity: expense.quantity,
      );
      return _toExpense(
        await _expensesApiService.updateExpense(expense.id, request),
      );
    }, knownErrors: _knownErrors);
  }

  @override
  Future<void> deleteExpense(int id) {
    return guardApiCall(
      () => _expensesApiService.deleteExpense(id),
      knownErrors: _knownErrors,
    );
  }

  Expense _toExpense(ExpenseApiModel expenseApiModel) {
    return Expense(
      id: expenseApiModel.id,
      title: expenseApiModel.title,
      details: expenseApiModel.details,
      price: expenseApiModel.price,
      quantity: expenseApiModel.quantity,
    );
  }
}

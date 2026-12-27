import '../models/expense_api_model.dart';
import '../models/expense_request_api_model.dart';

abstract class ExpensesApiService {
  Future<List<ExpenseApiModel>> fetchExpenses();
  Future<ExpenseApiModel> createExpense(ExpenseRequestApiModel request);
  Future<ExpenseApiModel> updateExpense(int id, ExpenseRequestApiModel request);
  Future<void> deleteExpense(int id);
}

import 'package:dio/dio.dart';

import '../models/expense_api_model.dart';
import '../models/expense_request_api_model.dart';
import 'api_client.dart';
import 'expenses_api_service.dart';

class ExpensesApiServiceImpl implements ExpensesApiService {
  ExpensesApiServiceImpl(this._apiClient);

  static const _expensesPath = '/expenses';

  final Dio _apiClient;

  @override
  Future<List<ExpenseApiModel>> fetchExpenses() async {
    final expensesJson = await _apiClient.getAllPages(_expensesPath);
    return expensesJson.map(ExpenseApiModel.fromJson).toList();
  }

  @override
  Future<ExpenseApiModel> createExpense(ExpenseRequestApiModel request) async {
    final response = await _apiClient.post<Map<String, dynamic>>(
      _expensesPath,
      data: request.toJson(),
    );
    return ExpenseApiModel.fromJson(response.data!);
  }

  @override
  Future<ExpenseApiModel> updateExpense(
    int id,
    ExpenseRequestApiModel request,
  ) async {
    final response = await _apiClient.put<Map<String, dynamic>>(
      '$_expensesPath/$id',
      data: request.toJson(),
    );
    return ExpenseApiModel.fromJson(response.data!);
  }

  @override
  Future<void> deleteExpense(int id) async {
    await _apiClient.delete<void>('$_expensesPath/$id');
  }
}

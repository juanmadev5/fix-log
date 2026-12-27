import 'package:dio/dio.dart';

import '../models/customer_api_model.dart';
import '../models/customer_request_api_model.dart';
import 'api_client.dart';
import 'customers_api_service.dart';

class CustomersApiServiceImpl implements CustomersApiService {
  CustomersApiServiceImpl(this._apiClient);

  static const _customersPath = '/customers';

  final Dio _apiClient;

  @override
  Future<List<CustomerApiModel>> fetchCustomers() async {
    final customersJson = await _apiClient.getAllPages(_customersPath);
    return customersJson.map(CustomerApiModel.fromJson).toList();
  }

  @override
  Future<CustomerApiModel> createCustomer(
    CustomerRequestApiModel request,
  ) async {
    final response = await _apiClient.post<Map<String, dynamic>>(
      _customersPath,
      data: request.toJson(),
    );
    return CustomerApiModel.fromJson(response.data!);
  }

  @override
  Future<CustomerApiModel> updateCustomer(
    int id,
    CustomerRequestApiModel request,
  ) async {
    final response = await _apiClient.put<Map<String, dynamic>>(
      '$_customersPath/$id',
      data: request.toJson(),
    );
    return CustomerApiModel.fromJson(response.data!);
  }

  @override
  Future<void> deleteCustomer(int id) async {
    await _apiClient.delete<void>('$_customersPath/$id');
  }
}

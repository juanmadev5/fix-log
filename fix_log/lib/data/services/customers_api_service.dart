import '../models/customer_api_model.dart';
import '../models/customer_request_api_model.dart';

abstract class CustomersApiService {
  Future<List<CustomerApiModel>> fetchCustomers();
  Future<CustomerApiModel> createCustomer(CustomerRequestApiModel request);
  Future<CustomerApiModel> updateCustomer(
    int id,
    CustomerRequestApiModel request,
  );
  Future<void> deleteCustomer(int id);
}

import '../../domain/models/app_exceptions.dart';
import '../../domain/models/customer.dart';
import '../../domain/models/customer_exceptions.dart';
import '../../domain/repositories/customer_repository.dart';
import '../../utils/api_error_mapper.dart';
import '../models/customer_api_model.dart';
import '../models/customer_request_api_model.dart';
import '../services/customers_api_service.dart';

class CustomerRepositoryRemote implements CustomerRepository {
  CustomerRepositoryRemote(this._customersApiService);

  static const _knownErrors = <String, AppException>{
    CustomerNotFoundException.errorCode: CustomerNotFoundException(),
  };

  final CustomersApiService _customersApiService;

  @override
  Future<List<Customer>> fetchCustomers() {
    return guardApiCall(() async {
      final customerApiModels = await _customersApiService.fetchCustomers();
      return customerApiModels.map(_toCustomer).toList();
    });
  }

  @override
  Future<Customer> createCustomer(
    String name,
    String email,
    String phoneNumber,
  ) {
    return guardApiCall(() async {
      final request = CustomerRequestApiModel(
        name: name,
        email: email,
        phoneNumber: phoneNumber,
      );
      return _toCustomer(await _customersApiService.createCustomer(request));
    }, knownErrors: _knownErrors);
  }

  @override
  Future<Customer> updateCustomer(Customer customer) {
    return guardApiCall(() async {
      final request = CustomerRequestApiModel(
        name: customer.name,
        email: customer.email,
        phoneNumber: customer.phoneNumber,
      );
      return _toCustomer(
        await _customersApiService.updateCustomer(customer.id, request),
      );
    }, knownErrors: _knownErrors);
  }

  @override
  Future<void> deleteCustomer(int id) {
    return guardApiCall(
      () => _customersApiService.deleteCustomer(id),
      knownErrors: _knownErrors,
    );
  }

  Customer _toCustomer(CustomerApiModel customerApiModel) {
    return Customer(
      id: customerApiModel.id,
      name: customerApiModel.name,
      email: customerApiModel.email,
      phoneNumber: customerApiModel.phoneNumber,
    );
  }
}

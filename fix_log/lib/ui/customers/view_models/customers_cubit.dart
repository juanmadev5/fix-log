import 'package:flutter_bloc/flutter_bloc.dart';

import '../../../domain/models/app_exceptions.dart';
import '../../../domain/models/customer.dart';
import '../../../domain/repositories/customer_repository.dart';
import 'customers_state.dart';

class CustomersCubit extends Cubit<CustomersState> {
  CustomersCubit(this._customerRepository) : super(const CustomersLoading([]));

  final CustomerRepository _customerRepository;

  Future<void> load() async {
    emit(CustomersLoading(state.customers));
    try {
      _emitIfOpen(CustomersLoaded(await _customerRepository.fetchCustomers()));
    } on AppException catch (appException) {
      _emitIfOpen(CustomersFailed(const [], appException));
    }
  }

  Future<void> delete(Customer customer) async {
    emit(CustomersLoading(state.customers));
    try {
      await _customerRepository.deleteCustomer(customer.id);
      final remainingCustomers = state.customers
          .where((existingCustomer) => existingCustomer.id != customer.id)
          .toList();
      _emitIfOpen(CustomersLoaded(remainingCustomers));
    } on AppException catch (appException) {
      _emitIfOpen(CustomersFailed(state.customers, appException));
    }
  }

  /// Shows a customer saved in its form, replacing its previous version if any.
  void showSaved(Customer savedCustomer) {
    final isNew = state.customers.every(
      (existingCustomer) => existingCustomer.id != savedCustomer.id,
    );
    emit(
      CustomersLoaded([
        for (final existingCustomer in state.customers)
          if (existingCustomer.id == savedCustomer.id)
            savedCustomer
          else
            existingCustomer,
        if (isNew) savedCustomer,
      ]),
    );
  }

  // The session may end, closing this screen, before a request answers.
  void _emitIfOpen(CustomersState nextState) {
    if (isClosed) return;
    emit(nextState);
  }
}

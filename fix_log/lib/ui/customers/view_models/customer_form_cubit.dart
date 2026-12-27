import 'package:flutter_bloc/flutter_bloc.dart';

import '../../../domain/models/app_exceptions.dart';
import '../../../domain/models/customer.dart';
import '../../../domain/repositories/customer_repository.dart';
import 'customer_form_state.dart';

class CustomerFormCubit extends Cubit<CustomerFormState> {
  CustomerFormCubit(this._customerRepository)
    : super(const CustomerFormEditing());

  final CustomerRepository _customerRepository;

  Future<void> createCustomer(String name, String email, String phoneNumber) {
    return _save(
      () => _customerRepository.createCustomer(name, email, phoneNumber),
    );
  }

  Future<void> updateCustomer(Customer customer) {
    return _save(() => _customerRepository.updateCustomer(customer));
  }

  Future<void> _save(Future<Customer> Function() saveRequest) async {
    emit(const CustomerFormSaving());
    try {
      _emitIfOpen(CustomerFormSaved(await saveRequest()));
    } on AppException catch (appException) {
      _emitIfOpen(CustomerFormFailed(appException));
    }
  }

  // The user may leave the form before the request answers.
  void _emitIfOpen(CustomerFormState nextState) {
    if (isClosed) return;
    emit(nextState);
  }
}

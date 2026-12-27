import '../../../domain/models/app_exceptions.dart';
import '../../../domain/models/customer.dart';

sealed class CustomersState {
  const CustomersState(this.customers);

  final List<Customer> customers;
}

final class CustomersLoading extends CustomersState {
  const CustomersLoading(super.customers);
}

final class CustomersLoaded extends CustomersState {
  const CustomersLoaded(super.customers);
}

final class CustomersFailed extends CustomersState {
  const CustomersFailed(super.customers, this.exception);

  final AppException exception;
}

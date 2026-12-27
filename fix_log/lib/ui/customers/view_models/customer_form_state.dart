import '../../../domain/models/app_exceptions.dart';
import '../../../domain/models/customer.dart';

sealed class CustomerFormState {
  const CustomerFormState();
}

final class CustomerFormEditing extends CustomerFormState {
  const CustomerFormEditing();
}

final class CustomerFormSaving extends CustomerFormState {
  const CustomerFormSaving();
}

final class CustomerFormSaved extends CustomerFormState {
  const CustomerFormSaved(this.customer);

  final Customer customer;
}

final class CustomerFormFailed extends CustomerFormState {
  const CustomerFormFailed(this.exception);

  final AppException exception;
}

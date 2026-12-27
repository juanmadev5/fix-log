import 'app_exceptions.dart';

final class CustomerNotFoundException extends AppException {
  const CustomerNotFoundException() : super(errorCode);

  static const errorCode = 'CUSTOMER_NOT_FOUND';
}

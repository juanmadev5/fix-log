import 'app_exceptions.dart';

final class ExpenseNotFoundException extends AppException {
  const ExpenseNotFoundException() : super(errorCode);

  static const errorCode = 'EXPENSE_NOT_FOUND';
}

import 'package:fix_log/domain/models/expense.dart';
import 'package:flutter_test/flutter_test.dart';

void main() {
  group('given an expense with a price and quantity', () {
    group('when computing the total', () {
      test('then multiplies price by quantity', () {
        // Given
        const expense = Expense(
          id: 1,
          title: 'Gasolina',
          details: 'Combustible',
          price: 50000,
          quantity: 3,
        );

        // When
        final total = expense.total;

        // Then
        expect(total, 150000);
      });
    });
  });
}

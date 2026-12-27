import 'package:fix_log/data/models/report_request_api_model.dart';
import 'package:flutter_test/flutter_test.dart';

void main() {
  group('given a report dated at local midnight', () {
    group('when serializing it', () {
      test('then sends the same instant in UTC', () {
        // Given
        final pickedDate = DateTime(2026, 12, 11);
        final request = ReportRequestApiModel(
          customerId: 1,
          date: pickedDate,
          details: 'Cambio de pantalla',
          isCompleted: false,
          isPaid: false,
          cost: 10,
        );

        // When
        final sentDate = request.toJson()['date'] as String;

        // Then
        expect(sentDate, endsWith('Z'));
        expect(DateTime.parse(sentDate).toLocal(), pickedDate);
      });
    });
  });
}

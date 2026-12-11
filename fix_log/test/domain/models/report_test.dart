import 'package:flutter_test/flutter_test.dart';

import 'package:fix_log/domain/models/report.dart';

void main() {
  group('given a report dated at local midnight', () {
    group('when serializing and parsing the API echo', () {
      test('then the local calendar day is preserved', () {
        // Given
        final pickedDate = DateTime(2026, 12, 11);
        final report = Report(
          id: 1,
          customerId: 1,
          date: pickedDate,
          details: 'Cambio de pantalla',
          isCompleted: false,
          isPaid: false,
        );

        // When
        final sentDate = report.toJson()['date'] as String;
        final echoed = DateTime.parse(sentDate).toLocal();

        // Then
        expect(sentDate, endsWith('Z'));
        expect(echoed.year, pickedDate.year);
        expect(echoed.month, pickedDate.month);
        expect(echoed.day, pickedDate.day);
      });
    });
  });
}

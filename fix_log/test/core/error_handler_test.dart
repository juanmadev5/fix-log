import 'package:flutter_test/flutter_test.dart';

import 'package:fix_log/core/error_handler.dart';
import 'package:fix_log/domain/exceptions/app_exception.dart';
import 'package:fix_log/ui/core/strings.dart';

void main() {
  group('given a timed-out request', () {
    group('when building the user message', () {
      test('then explains the server took too long', () {
        // Given
        const error = AppException('Request timed out', code: 'TIMEOUT');

        // When
        final message = friendlyError(error);

        // Then
        expect(message, AppStrings.requestTimeout);
      });
    });
  });
}

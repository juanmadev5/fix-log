import 'package:flutter_test/flutter_test.dart';

import 'package:fix_log/core/error_handler.dart';
import 'package:fix_log/domain/exceptions/app_exception.dart';
import 'package:fix_log/ui/core/strings.dart';

void main() {
  group('given a rate-limited response without a body', () {
    group('when building the user message', () {
      test('then explains there were too many attempts', () {
        // Given
        const error = AppException('Server error (429)', statusCode: 429);

        // When
        final message = friendlyError(error);

        // Then
        expect(message, AppStrings.tooManyRequests);
      });
    });
  });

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

  group('given an unauthorized response without a body', () {
    group('when building the user message', () {
      test('then says the session expired', () {
        // Given
        const error = AppException('Server error (401)', statusCode: 401);

        // When
        final message = friendlyError(error);

        // Then
        expect(message, AppStrings.sessionExpired);
      });
    });
  });
}

import 'dart:io';

import 'package:fix_log/domain/models/app_exceptions.dart';
import 'package:fix_log/domain/models/user_session_exceptions.dart';
import 'package:fix_log/ui/core/strings.dart';
import 'package:flutter_test/flutter_test.dart';

const _apiErrorCodesPath = '../fix-log-api/src/ErrorHandling/ErrorCodes.cs';
const _apiFieldErrorCodesPath =
    '../fix-log-api/src/Validation/ValidationErrorCodes.cs';

final _codeDeclaration = RegExp('const string \\w+ = "([A-Z_]+)"');

List<String> _readApiCodes(String path) {
  return _codeDeclaration
      .allMatches(File(path).readAsStringSync())
      .map((declaration) => declaration.group(1)!)
      .toList();
}

void main() {
  const messagesByCodeFile = {
    _apiErrorCodesPath: AppStrings.errorMessages,
    _apiFieldErrorCodesPath: AppStrings.fieldErrorMessages,
  };
  for (final MapEntry(key: path, value: messages)
      in messagesByCodeFile.entries) {
    group('given the codes the API declares in $path', () {
      group('when looking up their messages', () {
        test('then every code has one', () {
          // Given
          final apiCodes = _readApiCodes(path);

          // When
          final untranslatedCodes = apiCodes.where(
            (code) => !messages.containsKey(code),
          );

          // Then
          expect(apiCodes, isNotEmpty);
          expect(untranslatedCodes, isEmpty);
        });
      });
    });
  }

  group('given an exception with a translated code', () {
    group('when describing it', () {
      test('then returns its message', () {
        // Given
        const exception = EmailAlreadyRegisteredException();

        // When
        final description = AppStrings.describeError(exception);

        // Then
        expect(description, 'Ya existe una cuenta con ese correo electrónico.');
      });
    });
  });

  group('given an exception with an unknown code', () {
    group('when describing it', () {
      test('then returns the generic message', () {
        // Given
        const exception = RequestRejectedException('BRAND_NEW_CODE');

        // When
        final description = AppStrings.describeError(exception);

        // Then
        expect(description, AppStrings.unexpectedError);
      });
    });
  });

  group('given invalid fields', () {
    group('when describing the exception', () {
      test('then adds one line per field', () {
        // Given
        const exception = ValidationException({
          'phoneNumber': 'REQUIRED',
          'email': 'INVALID_EMAIL',
        });

        // When
        final description = AppStrings.describeError(exception);

        // Then
        expect(description.split('\n'), [
          'Revisa los datos ingresados.',
          'Teléfono: es obligatorio',
          'Correo electrónico: no es un correo válido',
        ]);
      });
    });
  });
}

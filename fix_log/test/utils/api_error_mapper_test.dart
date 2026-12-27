import 'dart:io';

import 'package:dio/dio.dart';
import 'package:fix_log/domain/models/app_exceptions.dart';
import 'package:fix_log/domain/models/customer_exceptions.dart';
import 'package:fix_log/utils/api_error_mapper.dart';
import 'package:flutter_test/flutter_test.dart';

final _requestOptions = RequestOptions(path: '/customers');

DioException _rejection(Object? body) {
  return DioException.badResponse(
    statusCode: HttpStatus.badRequest,
    requestOptions: _requestOptions,
    response: Response(
      requestOptions: _requestOptions,
      statusCode: HttpStatus.badRequest,
      data: body,
    ),
  );
}

void main() {
  group('given an API call that succeeds', () {
    group('when guarding it', () {
      test('then returns its value', () async {
        // Given
        Future<int> apiCall() async => 7;

        // When
        final value = await guardApiCall(apiCall);

        // Then
        expect(value, 7);
      });
    });
  });

  final typeByFailure = {
    'a connection timeout': (
      DioException.connectionTimeout(
        timeout: Duration.zero,
        requestOptions: _requestOptions,
      ),
      isA<RequestTimeoutException>(),
    ),
    'a response timeout': (
      DioException.receiveTimeout(
        timeout: Duration.zero,
        requestOptions: _requestOptions,
      ),
      isA<RequestTimeoutException>(),
    ),
    'a connection error': (
      DioException.connectionError(
        requestOptions: _requestOptions,
        reason: 'refused',
      ),
      isA<NetworkUnavailableException>(),
    ),
    'a connection closed halfway': (
      DioException(
        requestOptions: _requestOptions,
        error: const HttpException('closed'),
      ),
      isA<NetworkUnavailableException>(),
    ),
    'an expired session': (
      _rejection({'code': 'AUTHENTICATION_REQUIRED'}),
      isA<SessionExpiredException>(),
    ),
    'a code the caller knows': (
      _rejection({'code': 'CUSTOMER_NOT_FOUND'}),
      isA<CustomerNotFoundException>(),
    ),
    'a code nobody knows': (
      _rejection({'code': 'TOO_MANY_REQUESTS'}),
      isA<RequestRejectedException>().having(
        (exception) => exception.code,
        'code',
        'TOO_MANY_REQUESTS',
      ),
    ),
    'a body that is not an API error': (
      _rejection('<html></html>'),
      isA<RequestRejectedException>().having(
        (exception) => exception.code,
        'code',
        RequestRejectedException.unknownErrorCode,
      ),
    ),
    'invalid fields': (
      _rejection({
        'code': 'VALIDATION_FAILED',
        'fieldErrorCodes': {'phoneNumber': 'REQUIRED'},
      }),
      isA<ValidationException>().having(
        (exception) => exception.fieldErrorCodes,
        'fieldErrorCodes',
        {'phoneNumber': 'REQUIRED'},
      ),
    ),
  };

  for (final MapEntry(key: failure, value: (dioException, matcher))
      in typeByFailure.entries) {
    group('given an API call that fails with $failure', () {
      group('when guarding it', () {
        test('then throws the matching typed exception', () async {
          // Given
          Future<void> apiCall() async => throw dioException;

          // When
          final guardedCall = guardApiCall(
            apiCall,
            knownErrors: const {
              CustomerNotFoundException.errorCode: CustomerNotFoundException(),
            },
          );

          // Then
          await expectLater(guardedCall, throwsA(matcher));
        });
      });
    });
  }
}

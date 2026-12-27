import 'dart:io';

import 'package:dio/dio.dart';

import '../domain/models/app_exceptions.dart';

/// Runs [apiCall] and turns its HTTP failures into typed exceptions.
///
/// [knownErrors] adds the exceptions only the caller knows, by API error code.
Future<T> guardApiCall<T>(
  Future<T> Function() apiCall, {
  Map<String, AppException> knownErrors = const {},
}) async {
  try {
    return await apiCall();
  } on DioException catch (dioException) {
    throw _toAppException(dioException, knownErrors);
  }
}

AppException _toAppException(
  DioException dioException,
  Map<String, AppException> knownErrors,
) {
  final response = dioException.response;
  if (response != null) return _fromResponse(response.data, knownErrors);

  final rawError = dioException.error;
  if (rawError is SocketException || rawError is HttpException) {
    return const NetworkUnavailableException();
  }

  return switch (dioException.type) {
    DioExceptionType.connectionTimeout ||
    DioExceptionType.sendTimeout ||
    DioExceptionType.receiveTimeout ||
    DioExceptionType.transformTimeout => const RequestTimeoutException(),
    DioExceptionType.connectionError => const NetworkUnavailableException(),
    _ => const RequestRejectedException(
      RequestRejectedException.unknownErrorCode,
    ),
  };
}

AppException _fromResponse(
  Object? body,
  Map<String, AppException> knownErrors,
) {
  if (body is! Map<String, dynamic>) {
    return const RequestRejectedException(
      RequestRejectedException.unknownErrorCode,
    );
  }

  final code = body['code'];
  return switch (code) {
    SessionExpiredException.errorCode => const SessionExpiredException(),
    ValidationException.errorCode => ValidationException(
      _fieldErrorCodes(body['fieldErrorCodes']),
    ),
    String() => knownErrors[code] ?? RequestRejectedException(code),
    _ => const RequestRejectedException(
      RequestRejectedException.unknownErrorCode,
    ),
  };
}

Map<String, String> _fieldErrorCodes(Object? fieldErrorCodes) {
  if (fieldErrorCodes is! Map<String, dynamic>) return const {};

  return fieldErrorCodes.cast<String, String>();
}

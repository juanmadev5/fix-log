import 'dart:async';
import 'dart:io';

import 'package:dio/dio.dart';

import '../../utils/app_logger.dart';

// Override at build time: flutter run --dart-define=API_BASE_URL=http://192.168.x.x:5167/api/v1
const _definedBaseUrl = String.fromEnvironment('API_BASE_URL');
const _localBaseUrl = 'http://localhost:5167/api/v1';
// The Android emulator reaches the host's localhost through this address.
const _androidEmulatorBaseUrl = 'http://10.0.2.2:5167/api/v1';

const _requestTimeout = Duration(seconds: 15);
const _correlationIdHeader = 'X-Correlation-Id';

const _pageQueryName = 'page';
const _pageSizeQueryName = 'pageSize';
// Largest page the API returns.
const _maxPageSize = 100;

final _correlationFlowKey = Object();

String get _baseUrl {
  if (_definedBaseUrl.isNotEmpty) return _definedBaseUrl;
  return Platform.isAndroid ? _androidEmulatorBaseUrl : _localBaseUrl;
}

/// Creates the HTTP client every API service shares.
///
/// [onSessionRejected] runs when the API stops accepting the current token.
Dio createApiClient({
  required String? Function() readAccessToken,
  required void Function() onSessionRejected,
}) {
  final apiClient = Dio(
    BaseOptions(
      baseUrl: _baseUrl,
      connectTimeout: _requestTimeout,
      sendTimeout: _requestTimeout,
      receiveTimeout: _requestTimeout,
      contentType: Headers.jsonContentType,
    ),
  );
  apiClient.interceptors.addAll([
    _AccessTokenInterceptor(readAccessToken, onSessionRejected),
    _CorrelationIdInterceptor(),
    _FailureLogInterceptor(),
  ]);
  return apiClient;
}

/// Runs an operation made of several requests, which then share the correlation
/// ID the API assigned to the first one.
Future<T> runAsOneOperation<T>(Future<T> Function() operation) {
  return runZoned(
    operation,
    zoneValues: {_correlationFlowKey: _CorrelationFlow()},
  );
}

extension PaginatedRequests on Dio {
  /// Fetches every page of a paginated list endpoint and returns all items.
  Future<List<Map<String, dynamic>>> getAllPages(String path) {
    return runAsOneOperation(() async {
      final items = <Map<String, dynamic>>[];
      var page = 1;
      var totalPages = 1;

      while (page <= totalPages) {
        final response = await get<Map<String, dynamic>>(
          path,
          queryParameters: {
            _pageQueryName: page,
            _pageSizeQueryName: _maxPageSize,
          },
        );
        final body = response.data!;
        items.addAll((body['items'] as List).cast<Map<String, dynamic>>());
        totalPages = body['totalPages'] as int;
        page++;
      }

      return items;
    });
  }
}

class _CorrelationFlow {
  String? correlationId;
}

class _AccessTokenInterceptor extends Interceptor {
  _AccessTokenInterceptor(this._readAccessToken, this._onSessionRejected);

  final String? Function() _readAccessToken;
  final void Function() _onSessionRejected;

  String? get _authorization {
    final accessToken = _readAccessToken();
    if (accessToken == null) return null;

    return 'Bearer $accessToken';
  }

  @override
  void onRequest(RequestOptions options, RequestInterceptorHandler handler) {
    final authorization = _authorization;
    if (authorization != null) {
      options.headers[HttpHeaders.authorizationHeader] = authorization;
    }
    handler.next(options);
  }

  @override
  void onError(DioException err, ErrorInterceptorHandler handler) {
    final sentAuthorization =
        err.requestOptions.headers[HttpHeaders.authorizationHeader];
    // A late answer to a previous session must not close the current one.
    final isCurrentSession =
        sentAuthorization != null && sentAuthorization == _authorization;
    if (err.response?.statusCode == HttpStatus.unauthorized &&
        isCurrentSession) {
      _onSessionRejected();
    }
    handler.next(err);
  }
}

class _CorrelationIdInterceptor extends Interceptor {
  _CorrelationFlow? get _flow =>
      Zone.current[_correlationFlowKey] as _CorrelationFlow?;

  @override
  void onRequest(RequestOptions options, RequestInterceptorHandler handler) {
    final correlationId = _flow?.correlationId;
    if (correlationId != null) {
      options.headers[_correlationIdHeader] = correlationId;
    }
    handler.next(options);
  }

  @override
  void onResponse(
    Response<dynamic> response,
    ResponseInterceptorHandler handler,
  ) {
    _flow?.correlationId ??= response.headers.value(_correlationIdHeader);
    handler.next(response);
  }
}

class _FailureLogInterceptor extends Interceptor {
  @override
  void onError(DioException err, ErrorInterceptorHandler handler) {
    final response = err.response;
    final body = response?.data;
    appLogger.w({
      'event': 'API request failed',
      'method': err.requestOptions.method,
      'path': err.requestOptions.path,
      'failure': err.type.name,
      'status': response?.statusCode,
      'code': body is Map ? body['code'] : null,
      'correlationId': response?.headers.value(_correlationIdHeader),
    });
    handler.next(err);
  }
}

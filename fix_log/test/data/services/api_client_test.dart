import 'dart:convert';
import 'dart:io';
import 'dart:typed_data';

import 'package:dio/dio.dart';
import 'package:fix_log/data/services/api_client.dart';
import 'package:flutter_test/flutter_test.dart';

const _correlationIdHeader = 'X-Correlation-Id';

/// Answers each request in memory and records what was sent.
class _FakeHttpClientAdapter implements HttpClientAdapter {
  _FakeHttpClientAdapter(this._respond);

  final ResponseBody Function(RequestOptions request) _respond;
  final sentRequests = <RequestOptions>[];

  @override
  Future<ResponseBody> fetch(
    RequestOptions options,
    Stream<Uint8List>? requestStream,
    Future<void>? cancelFuture,
  ) async {
    sentRequests.add(options);
    return _respond(options);
  }

  @override
  void close({bool force = false}) {}
}

ResponseBody _jsonResponse(Object body, {int statusCode = HttpStatus.ok}) {
  return ResponseBody.fromString(
    jsonEncode(body),
    statusCode,
    headers: {
      Headers.contentTypeHeader: [Headers.jsonContentType],
      _correlationIdHeader: ['from-server'],
    },
  );
}

ResponseBody _pageOf(RequestOptions request, List<List<int>> idsByPage) {
  final page = request.queryParameters['page'] as int;
  return _jsonResponse({
    'items': [
      if (idsByPage.isNotEmpty)
        for (final id in idsByPage[page - 1]) {'id': id},
    ],
    'totalPages': idsByPage.length,
  });
}

void main() {
  late String? accessToken;
  late int sessionRejections;

  setUp(() {
    accessToken = null;
    sessionRejections = 0;
  });

  Dio createClient(_FakeHttpClientAdapter httpClientAdapter) {
    return createApiClient(
      readAccessToken: () => accessToken,
      onSessionRejected: () => sessionRejections++,
    )..httpClientAdapter = httpClientAdapter;
  }

  group('given a list endpoint with several pages', () {
    group('when fetching all of them', () {
      test('then joins the items of every page', () async {
        // Given
        final httpClientAdapter = _FakeHttpClientAdapter(
          (request) => _pageOf(request, [
            [1, 2],
            [3],
          ]),
        );
        final apiClient = createClient(httpClientAdapter);

        // When
        final items = await apiClient.getAllPages('/customers');

        // Then
        expect(items.map((customerJson) => customerJson['id']), [1, 2, 3]);
        expect(
          httpClientAdapter.sentRequests.map(
            (request) => request.queryParameters,
          ),
          [
            {'page': 1, 'pageSize': 100},
            {'page': 2, 'pageSize': 100},
          ],
        );
      });

      test('then shares the correlation ID of the first response', () async {
        // Given
        final httpClientAdapter = _FakeHttpClientAdapter(
          (request) => _pageOf(request, [
            [1],
            [2],
          ]),
        );
        final apiClient = createClient(httpClientAdapter);

        // When
        await apiClient.getAllPages('/customers');

        // Then
        expect(
          httpClientAdapter.sentRequests.map(
            (request) => request.headers[_correlationIdHeader],
          ),
          [null, 'from-server'],
        );
      });
    });
  });

  group('given a list endpoint with no items', () {
    group('when fetching all pages', () {
      test('then makes one request and returns an empty list', () async {
        // Given
        final httpClientAdapter = _FakeHttpClientAdapter(
          (request) => _pageOf(request, []),
        );
        final apiClient = createClient(httpClientAdapter);

        // When
        final items = await apiClient.getAllPages('/customers');

        // Then
        expect(items, isEmpty);
        expect(httpClientAdapter.sentRequests, hasLength(1));
      });
    });
  });

  group('given a previous response carried a correlation ID', () {
    group('when sending an unrelated request', () {
      test('then does not reuse that correlation ID', () async {
        // Given
        final httpClientAdapter = _FakeHttpClientAdapter(
          (_) => _jsonResponse({}),
        );
        final apiClient = createClient(httpClientAdapter);
        await apiClient.get<Object>('/customers');

        // When
        await apiClient.get<Object>('/expenses');

        // Then
        expect(
          httpClientAdapter.sentRequests.last.headers[_correlationIdHeader],
          isNull,
        );
      });
    });
  });

  group('given a logged-in user', () {
    group('when sending a request', () {
      test('then carries the access token', () async {
        // Given
        accessToken = 'token123';
        final httpClientAdapter = _FakeHttpClientAdapter(
          (_) => _jsonResponse({}),
        );
        final apiClient = createClient(httpClientAdapter);

        // When
        await apiClient.get<Object>('/customers');

        // Then
        expect(
          httpClientAdapter.sentRequests.single.headers['authorization'],
          'Bearer token123',
        );
      });
    });

    group('when the API answers 401', () {
      test('then reports the session as rejected', () async {
        // Given
        accessToken = 'token123';
        final apiClient = createClient(
          _FakeHttpClientAdapter(
            (_) => _jsonResponse({}, statusCode: HttpStatus.unauthorized),
          ),
        );

        // When
        final request = apiClient.get<Object>('/customers');

        // Then
        await expectLater(request, throwsA(isA<DioException>()));
        expect(sessionRejections, 1);
      });
    });

    group('when a 401 answers a request of a previous session', () {
      test('then keeps the current session', () async {
        // Given
        accessToken = 'old-token';
        final apiClient = createClient(
          _FakeHttpClientAdapter((_) {
            accessToken = 'new-token';
            return _jsonResponse({}, statusCode: HttpStatus.unauthorized);
          }),
        );

        // When
        final request = apiClient.get<Object>('/customers');

        // Then
        await expectLater(request, throwsA(isA<DioException>()));
        expect(sessionRejections, 0);
      });
    });
  });

  group('given nobody is logged in', () {
    group('when a login attempt answers 401', () {
      test('then does not report a rejected session', () async {
        // Given
        final apiClient = createClient(
          _FakeHttpClientAdapter(
            (_) => _jsonResponse({}, statusCode: HttpStatus.unauthorized),
          ),
        );

        // When
        final request = apiClient.post<Object>('/access-tokens');

        // Then
        await expectLater(request, throwsA(isA<DioException>()));
        expect(sessionRejections, 0);
      });
    });
  });
}

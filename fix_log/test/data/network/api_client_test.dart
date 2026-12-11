import 'dart:async';
import 'dart:convert';

import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';

import 'package:fix_log/data/network/api_client.dart';
import 'package:fix_log/domain/exceptions/app_exception.dart';

http.Response _page(List<int> ids, int page, int totalPages) {
  return http.Response(
    jsonEncode({
      'items': [
        for (final id in ids) {'id': id},
      ],
      'page': page,
      'page_size': 100,
      'total_count': ids.length,
      'total_pages': totalPages,
    }),
    200,
  );
}

void main() {
  final listUri = Uri.parse('http://api.test/api/v1/customer');

  group('given a list endpoint with several pages', () {
    group('when fetching all items', () {
      test('then requests every page and joins the items', () async {
        // Given
        final requestedPages = <String?>[];
        final client = ApiClient(
          client: MockClient((request) async {
            final page = request.url.queryParameters['page'];
            requestedPages.add(page);
            expect(request.url.queryParameters['page_size'], '100');
            return page == '1' ? _page([1, 2], 1, 2) : _page([3], 2, 2);
          }),
        );

        // When
        final items = await client.getAllItems(listUri);

        // Then
        expect(requestedPages, ['1', '2']);
        expect(items.map((item) => item['id']), [1, 2, 3]);
      });
    });
  });

  group('given a list endpoint with no items', () {
    group('when fetching all items', () {
      test('then makes one request and returns an empty list', () async {
        // Given
        var requests = 0;
        final client = ApiClient(
          client: MockClient((_) async {
            requests++;
            return _page([], 1, 0);
          }),
        );

        // When
        final items = await client.getAllItems(listUri);

        // Then
        expect(requests, 1);
        expect(items, isEmpty);
      });
    });
  });

  group('given a server that does not answer in time', () {
    group('when sending a request', () {
      test('then throws a TIMEOUT AppException', () async {
        // Given
        final client = ApiClient(
          client: MockClient((_) => Completer<http.Response>().future),
          requestTimeout: const Duration(milliseconds: 10),
        );

        // When
        final request = client.get(listUri);

        // Then
        await expectLater(
          request,
          throwsA(isA<AppException>().having((e) => e.code, 'code', 'TIMEOUT')),
        );
      });
    });
  });

  group('given the connection fails at the HTTP client level', () {
    group('when sending a request', () {
      test('then throws a NETWORK_ERROR AppException', () async {
        // Given
        final client = ApiClient(
          client: MockClient((_) => throw http.ClientException('closed')),
        );

        // When
        final request = client.get(listUri);

        // Then
        await expectLater(
          request,
          throwsA(
            isA<AppException>().having((e) => e.code, 'code', 'NETWORK_ERROR'),
          ),
        );
      });
    });
  });

  group('given a previous response carried a correlation id', () {
    group('when sending the next request', () {
      test('then does not reuse that correlation id', () async {
        // Given
        final sentCorrelationIds = <String?>[];
        final client = ApiClient(
          client: MockClient((request) async {
            sentCorrelationIds.add(request.headers['X-Correlation-Id']);
            return http.Response(
              '{}',
              200,
              headers: {'x-correlation-id': 'from-server'},
            );
          }),
        );
        await client.get(listUri);

        // When
        await client.get(listUri);

        // Then
        expect(sentCorrelationIds, [null, null]);
      });
    });
  });
}

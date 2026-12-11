import 'dart:io';

// Override at build time: flutter run --dart-define=API_BASE_URL=http://192.168.x.x:5167/api/v1
const _definedBaseUrl = String.fromEnvironment(
  'API_BASE_URL',
  defaultValue: '',
);

String get fixLogApiBaseUrl {
  if (_definedBaseUrl.isNotEmpty) return _definedBaseUrl;
  // Android emulator routes localhost traffic through 10.0.2.2
  return Platform.isAndroid
      ? 'http://10.0.2.2:5167/api/v1'
      : 'http://localhost:5167/api/v1';
}

const String authLoginPath = '/auth/login';
const String authRegisterPath = '/auth/register';
const String customersPath = '/customer';
const String expensesPath = '/expense';
const String reportsPath = '/report';

const String pageQueryName = 'page';
const String pageSizeQueryName = 'page_size';
// Mirrors PaginationDefaults.MaxPageSize on the API; larger values are clamped server-side.
const int maxPageSize = 100;

const Duration defaultRequestTimeout = Duration(seconds: 15);

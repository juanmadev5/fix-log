import 'package:fix_log/config/dependencies.dart';
import 'package:fix_log/main.dart';
import 'package:fix_log/routing/app_router.dart';
import 'package:fix_log/ui/core/strings.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:shared_preferences/shared_preferences.dart';

void main() {
  group('given nobody is logged in', () {
    group('when opening the app', () {
      testWidgets('then shows the login screen', (tester) async {
        // Given
        SharedPreferences.setMockInitialValues({});
        setupDependencies();

        // When
        await tester.pumpWidget(FixLogApp(router: buildAppRouter()));
        await tester.pumpAndSettle();

        // Then
        expect(find.text(AppStrings.welcome), findsOneWidget);
      });
    });
  });
}

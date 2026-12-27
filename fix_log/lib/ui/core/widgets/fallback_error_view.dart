import 'package:material_ui/material_ui.dart';

import '../strings.dart';
import '../theme/app_dimensions.dart';

class FallbackErrorView extends StatelessWidget {
  const FallbackErrorView({super.key});

  @override
  Widget build(BuildContext context) {
    return const Material(
      child: Center(
        child: Padding(
          padding: EdgeInsets.all(AppDimensions.spacing3xl),
          child: Text(
            AppStrings.unexpectedErrorFallback,
            textAlign: TextAlign.center,
          ),
        ),
      ),
    );
  }
}

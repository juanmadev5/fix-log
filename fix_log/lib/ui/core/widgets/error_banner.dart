import 'package:material_ui/material_ui.dart';

import '../../../domain/models/app_exceptions.dart';
import '../strings.dart';
import '../theme/app_dimensions.dart';

class ErrorBanner extends StatelessWidget {
  const ErrorBanner({super.key, required this.exception});

  final AppException exception;

  @override
  Widget build(BuildContext context) {
    final colorScheme = Theme.of(context).colorScheme;

    return Container(
      width: double.infinity,
      padding: const EdgeInsets.symmetric(
        horizontal: AppDimensions.cardPadding,
        vertical: AppDimensions.spacingLg,
      ),
      decoration: BoxDecoration(
        color: colorScheme.errorContainer,
        borderRadius: BorderRadius.circular(AppDimensions.radiusBanner),
      ),
      child: Row(
        children: [
          Icon(
            Icons.error_outline,
            color: colorScheme.onErrorContainer,
            size: AppDimensions.iconSm,
          ),
          const SizedBox(width: AppDimensions.spacingMd),
          Expanded(
            child: Text(
              AppStrings.describeError(exception),
              style: TextStyle(
                color: colorScheme.onErrorContainer,
                fontSize: AppDimensions.fontBanner,
              ),
            ),
          ),
        ],
      ),
    );
  }
}

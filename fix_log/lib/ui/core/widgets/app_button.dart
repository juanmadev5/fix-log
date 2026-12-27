import 'package:material_ui/material_ui.dart';

import '../theme/app_dimensions.dart';

class AppButton extends StatelessWidget {
  const AppButton({
    super.key,
    required this.label,
    required this.onPressed,
    this.isLoading = false,
  });

  final String label;
  final VoidCallback onPressed;
  final bool isLoading;

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: double.infinity,
      child: ElevatedButton(
        onPressed: isLoading ? null : onPressed,
        child: isLoading ? const _ButtonProgress() : Text(label),
      ),
    );
  }
}

class _ButtonProgress extends StatelessWidget {
  const _ButtonProgress();

  @override
  Widget build(BuildContext context) {
    return SizedBox.square(
      dimension: AppDimensions.iconMd,
      child: CircularProgressIndicator(
        strokeWidth: AppDimensions.strokeStrong,
        color: Theme.of(context).colorScheme.onPrimary,
      ),
    );
  }
}

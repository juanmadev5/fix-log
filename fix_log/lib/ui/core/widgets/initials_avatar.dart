import 'package:material_ui/material_ui.dart';

import '../../../utils/formatters.dart';
import '../theme/app_dimensions.dart';

class InitialsAvatar extends StatelessWidget {
  const InitialsAvatar({super.key, required this.name});

  final String name;

  @override
  Widget build(BuildContext context) {
    final colorScheme = Theme.of(context).colorScheme;

    return CircleAvatar(
      radius: AppDimensions.cardBadgeSize / 2,
      backgroundColor: colorScheme.primaryContainer,
      child: Text(
        initialsOf(name),
        style: TextStyle(
          color: colorScheme.onPrimaryContainer,
          fontWeight: FontWeight.w600,
          fontSize: AppDimensions.fontBody,
        ),
      ),
    );
  }
}

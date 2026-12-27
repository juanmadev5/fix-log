import 'package:material_ui/material_ui.dart';

import '../theme/app_dimensions.dart';

class IconBadge extends StatelessWidget {
  const IconBadge({
    super.key,
    required this.icon,
    required this.color,
    required this.backgroundColor,
  });

  final IconData icon;
  final Color color;
  final Color backgroundColor;

  @override
  Widget build(BuildContext context) {
    return Container(
      width: AppDimensions.cardBadgeSize,
      height: AppDimensions.cardBadgeSize,
      decoration: BoxDecoration(
        color: backgroundColor,
        borderRadius: BorderRadius.circular(AppDimensions.radiusControl),
      ),
      child: Icon(icon, color: color, size: AppDimensions.iconXl),
    );
  }
}

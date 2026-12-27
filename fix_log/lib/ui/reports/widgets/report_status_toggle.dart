import 'package:material_ui/material_ui.dart';

import '../../core/theme/app_dimensions.dart';

class ReportStatusToggle extends StatelessWidget {
  const ReportStatusToggle({
    super.key,
    required this.label,
    required this.subtitle,
    required this.isOn,
    required this.activeColor,
    required this.icon,
    required this.onChanged,
  });

  static const _activeBackgroundOpacity = 0.07;
  static const _inactiveBackgroundOpacity = 0.4;

  final String label;
  final String subtitle;
  final bool isOn;
  final Color activeColor;
  final IconData icon;
  final ValueChanged<bool> onChanged;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    var iconColor = theme.colorScheme.onSurfaceVariant;
    var borderColor = theme.colorScheme.outlineVariant;
    var backgroundColor = theme.colorScheme.surfaceContainerHighest.withValues(
      alpha: _inactiveBackgroundOpacity,
    );
    if (isOn) {
      iconColor = activeColor;
      borderColor = activeColor;
      backgroundColor = activeColor.withValues(alpha: _activeBackgroundOpacity);
    }

    return SwitchListTile(
      value: isOn,
      onChanged: onChanged,
      activeThumbColor: activeColor,
      tileColor: backgroundColor,
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(AppDimensions.radiusCard),
        side: BorderSide(color: borderColor),
      ),
      secondary: Icon(icon, size: AppDimensions.iconLg, color: iconColor),
      title: Text(label, style: theme.textTheme.titleMedium),
      subtitle: Text(
        subtitle,
        style: theme.textTheme.bodyMedium?.copyWith(
          fontSize: AppDimensions.fontCaption,
        ),
      ),
    );
  }
}

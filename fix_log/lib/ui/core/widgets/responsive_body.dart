import 'package:material_ui/material_ui.dart';

import '../theme/app_dimensions.dart';

/// Caps content width on tablet/desktop-sized viewports so lists and forms
/// don't stretch edge-to-edge, while leaving phone-sized layouts untouched.
class ResponsiveBody extends StatelessWidget {
  const ResponsiveBody({
    super.key,
    required this.child,
    required this.maxWidth,
  });

  final Widget child;
  final double maxWidth;

  @override
  Widget build(BuildContext context) {
    return LayoutBuilder(
      builder: (_, constraints) {
        if (constraints.maxWidth < AppDimensions.tabletBreakpoint) {
          return child;
        }

        return Align(
          alignment: Alignment.topCenter,
          child: ConstrainedBox(
            constraints: BoxConstraints(maxWidth: maxWidth),
            child: child,
          ),
        );
      },
    );
  }
}

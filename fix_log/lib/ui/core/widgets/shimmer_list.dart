import 'package:material_ui/material_ui.dart';

import '../theme/app_colors.dart';
import '../theme/app_dimensions.dart';

class ShimmerList extends StatefulWidget {
  const ShimmerList({super.key});

  @override
  State<ShimmerList> createState() => _ShimmerListState();
}

class _ShimmerListState extends State<ShimmerList>
    with SingleTickerProviderStateMixin {
  static const _placeholderCount = 6;
  static const _cycle = Duration(milliseconds: 1200);

  late AnimationController _controller;
  late Animation<double> _animation;

  @override
  void initState() {
    super.initState();
    _controller = AnimationController(vsync: this, duration: _cycle)..repeat();
    _animation = Tween<double>(begin: -2, end: 2).animate(
      CurvedAnimation(parent: _controller, curve: Curves.easeInOutSine),
    );
  }

  @override
  void dispose() {
    _controller.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final baseColor = isDark
        ? AppColors.shimmerBaseDark
        : AppColors.shimmerBaseLight;
    final highlightColor = isDark
        ? AppColors.shimmerHighlightDark
        : AppColors.shimmerHighlightLight;

    return ListView.builder(
      padding: const EdgeInsets.all(AppDimensions.spacingXl),
      itemCount: _placeholderCount,
      itemBuilder: (_, _) => AnimatedBuilder(
        animation: _animation,
        builder: (_, _) {
          return Container(
            margin: const EdgeInsets.only(bottom: AppDimensions.spacingMd),
            padding: const EdgeInsets.all(AppDimensions.spacingXl),
            decoration: BoxDecoration(
              borderRadius: BorderRadius.circular(AppDimensions.radiusCard),
              gradient: LinearGradient(
                begin: Alignment(_animation.value - 1, 0),
                end: Alignment(_animation.value + 1, 0),
                colors: [baseColor, highlightColor, baseColor],
              ),
            ),
            child: const _PlaceholderLines(),
          );
        },
      ),
    );
  }
}

/// Reserves the height of a loaded card.
class _PlaceholderLines extends StatelessWidget {
  const _PlaceholderLines();

  static const _cardContentHeight = 50.0;

  @override
  Widget build(BuildContext context) {
    return const SizedBox(width: double.infinity, height: _cardContentHeight);
  }
}

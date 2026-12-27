import 'package:material_ui/material_ui.dart';

import '../theme/app_dimensions.dart';

/// Tappable card with the layout every list item shares.
class ItemCard extends StatelessWidget {
  const ItemCard({
    super.key,
    required this.leading,
    required this.content,
    required this.onTap,
    this.trailing,
  });

  final Widget leading;
  final List<Widget> content;
  final VoidCallback onTap;
  final Widget? trailing;

  @override
  Widget build(BuildContext context) {
    return Card(
      child: InkWell(
        borderRadius: BorderRadius.circular(AppDimensions.radiusCard),
        onTap: onTap,
        child: Padding(
          padding: const EdgeInsets.all(AppDimensions.cardPadding),
          child: Row(
            children: [
              leading,
              const SizedBox(width: AppDimensions.spacingLg),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: content,
                ),
              ),
              ?trailing,
            ],
          ),
        ),
      ),
    );
  }
}

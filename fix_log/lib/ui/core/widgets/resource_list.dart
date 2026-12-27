import 'package:material_ui/material_ui.dart';

import '../../../domain/models/app_exceptions.dart';
import '../strings.dart';
import '../theme/app_dimensions.dart';
import 'error_banner.dart';
import 'responsive_body.dart';

/// Refreshable list with its empty state, its last error, and an add button.
class ResourceList extends StatelessWidget {
  const ResourceList({
    super.key,
    required this.itemCount,
    required this.itemBuilder,
    required this.emptyState,
    required this.exception,
    required this.onRefresh,
    required this.onAdd,
  });

  final int itemCount;
  final IndexedWidgetBuilder itemBuilder;
  final Widget emptyState;
  final AppException? exception;
  final RefreshCallback onRefresh;
  final VoidCallback onAdd;

  @override
  Widget build(BuildContext context) {
    final failure = exception;

    return Scaffold(
      body: RefreshIndicator(
        onRefresh: onRefresh,
        child: ResponsiveBody(
          maxWidth: AppDimensions.listMaxWidth,
          child: CustomScrollView(
            slivers: [
              if (failure != null)
                SliverPadding(
                  padding: const EdgeInsets.fromLTRB(
                    AppDimensions.spacingXl,
                    AppDimensions.spacingLg,
                    AppDimensions.spacingXl,
                    0,
                  ),
                  sliver: SliverToBoxAdapter(
                    child: ErrorBanner(exception: failure),
                  ),
                ),
              if (itemCount == 0)
                SliverFillRemaining(child: emptyState)
              else
                SliverPadding(
                  padding: const EdgeInsets.fromLTRB(
                    AppDimensions.spacingXl,
                    AppDimensions.spacingLg,
                    AppDimensions.spacingXl,
                    AppDimensions.listBottomPadding,
                  ),
                  sliver: SliverList.builder(
                    itemCount: itemCount,
                    itemBuilder: itemBuilder,
                  ),
                ),
            ],
          ),
        ),
      ),
      floatingActionButton: FloatingActionButton.extended(
        onPressed: onAdd,
        icon: const Icon(Icons.add),
        label: const Text(AppStrings.newLabel),
      ),
    );
  }
}

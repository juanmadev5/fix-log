import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:material_ui/material_ui.dart';

import '../../../domain/models/report.dart';
import '../../../routing/route_paths.dart';
import '../../core/strings.dart';
import '../../core/widgets/empty_state.dart';
import '../../core/widgets/resource_list.dart';
import '../../core/widgets/shimmer_list.dart';
import '../view_models/reports_cubit.dart';
import '../view_models/reports_state.dart';
import 'report_card.dart';

class ReportsScreen extends StatelessWidget {
  const ReportsScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final reportsCubit = context.read<ReportsCubit>();

    return BlocBuilder<ReportsCubit, ReportsState>(
      builder: (context, state) {
        if (state is ReportsLoading && state.reports.isEmpty) {
          return const ShimmerList();
        }

        return ResourceList(
          itemCount: state.reports.length,
          itemBuilder: (_, index) {
            final report = state.reports[index];
            return ReportCard(
              report: report,
              onEdit: () => _openForm(context, RoutePaths.reportEdit, report),
              onDelete: () => reportsCubit.delete(report),
            );
          },
          emptyState: const EmptyState(
            icon: Icons.bar_chart_outlined,
            title: AppStrings.noReports,
            subtitle: AppStrings.noReportsSubtitle,
          ),
          exception: switch (state) {
            ReportsFailed(:final exception) => exception,
            ReportsLoading() || ReportsLoaded() => null,
          },
          onRefresh: reportsCubit.load,
          onAdd: () => _openForm(context, RoutePaths.reportNew),
        );
      },
    );
  }

  Future<void> _openForm(
    BuildContext context,
    String formPath, [
    Report? report,
  ]) async {
    final reportsCubit = context.read<ReportsCubit>();
    final savedReport = await context.push<Report>(formPath, extra: report);
    if (savedReport == null || reportsCubit.isClosed) return;

    reportsCubit.showSaved(savedReport);
  }
}

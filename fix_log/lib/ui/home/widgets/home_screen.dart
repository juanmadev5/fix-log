import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:material_ui/material_ui.dart';

import '../../core/strings.dart';
import '../../core/theme/app_dimensions.dart';
import '../../core/widgets/app_logo.dart';
import '../../core/widgets/confirm_dialog.dart';
import '../../customers/widgets/customers_screen.dart';
import '../../expenses/widgets/expenses_screen.dart';
import '../../reports/widgets/reports_screen.dart';
import '../../theme/view_models/theme_cubit.dart';
import '../view_models/home_cubit.dart';
import '../view_models/home_state.dart';

class HomeScreen extends StatelessWidget {
  const HomeScreen({super.key});

  static const _logoSize = 28.0;

  @override
  Widget build(BuildContext context) {
    return BlocBuilder<HomeCubit, HomeState>(
      builder: (context, state) {
        final tab = switch (state) {
          HomeShowingTab(:final tab) => tab,
        };

        return Scaffold(
          appBar: AppBar(
            title: const Row(
              mainAxisSize: MainAxisSize.min,
              spacing: AppDimensions.spacingMd,
              children: [
                AppLogo(size: _logoSize),
                Text(AppStrings.appTitle),
              ],
            ),
            actions: const [_ThemeButton(), _LogoutButton()],
          ),
          body: switch (tab) {
            HomeTab.customers => const CustomersScreen(),
            HomeTab.expenses => const ExpensesScreen(),
            HomeTab.reports => const ReportsScreen(),
          },
          bottomNavigationBar: _HomeNavigationBar(selectedTab: tab),
        );
      },
    );
  }
}

class _ThemeButton extends StatelessWidget {
  const _ThemeButton();

  @override
  Widget build(BuildContext context) {
    final themeCubit = context.watch<ThemeCubit>();
    final isDark = themeCubit.state.isDark;

    return IconButton(
      icon: Icon(isDark ? Icons.light_mode_outlined : Icons.dark_mode_outlined),
      tooltip: isDark ? AppStrings.lightMode : AppStrings.darkMode,
      onPressed: themeCubit.toggle,
    );
  }
}

class _LogoutButton extends StatelessWidget {
  const _LogoutButton();

  @override
  Widget build(BuildContext context) {
    return IconButton(
      icon: const Icon(Icons.logout_outlined),
      tooltip: AppStrings.logout,
      onPressed: () => _confirmLogout(context),
    );
  }

  Future<void> _confirmLogout(BuildContext context) async {
    final homeCubit = context.read<HomeCubit>();
    final isConfirmed = await const ConfirmDialog(
      title: AppStrings.logout,
      message: AppStrings.logoutConfirmation,
      confirmLabel: AppStrings.exit,
    ).show(context);
    if (isConfirmed) homeCubit.logout();
  }
}

class _HomeNavigationBar extends StatelessWidget {
  const _HomeNavigationBar({required this.selectedTab});

  final HomeTab selectedTab;

  @override
  Widget build(BuildContext context) {
    return NavigationBar(
      selectedIndex: selectedTab.index,
      onDestinationSelected: (index) =>
          context.read<HomeCubit>().showTab(HomeTab.values[index]),
      destinations: [
        for (final tab in HomeTab.values)
          switch (tab) {
            HomeTab.customers => const NavigationDestination(
              icon: Icon(Icons.people_outline),
              selectedIcon: Icon(Icons.people),
              label: AppStrings.customersTab,
            ),
            HomeTab.expenses => const NavigationDestination(
              icon: Icon(Icons.receipt_long_outlined),
              selectedIcon: Icon(Icons.receipt_long),
              label: AppStrings.expensesTab,
            ),
            HomeTab.reports => const NavigationDestination(
              icon: Icon(Icons.bar_chart_outlined),
              selectedIcon: Icon(Icons.bar_chart),
              label: AppStrings.reportsTab,
            ),
          },
      ],
    );
  }
}

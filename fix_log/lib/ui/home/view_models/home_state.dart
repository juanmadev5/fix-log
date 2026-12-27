enum HomeTab { customers, expenses, reports }

sealed class HomeState {
  const HomeState();
}

final class HomeShowingTab extends HomeState {
  const HomeShowingTab(this.tab);

  final HomeTab tab;
}

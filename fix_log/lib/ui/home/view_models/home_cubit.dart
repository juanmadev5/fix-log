import 'package:flutter_bloc/flutter_bloc.dart';

import '../../../domain/repositories/auth_repository.dart';
import 'home_state.dart';

class HomeCubit extends Cubit<HomeState> {
  HomeCubit(this._authRepository)
    : super(const HomeShowingTab(HomeTab.customers));

  final AuthRepository _authRepository;

  void showTab(HomeTab tab) => emit(HomeShowingTab(tab));

  void logout() => _authRepository.logout();
}

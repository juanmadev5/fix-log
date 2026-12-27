import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:material_ui/material_ui.dart';

import '../../../routing/route_paths.dart';
import '../../../utils/validators.dart';
import '../../core/strings.dart';
import '../view_models/login_cubit.dart';
import '../view_models/login_state.dart';
import 'credentials_form.dart';

class LoginScreen extends StatelessWidget {
  const LoginScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: SafeArea(
        child: BlocBuilder<LoginCubit, LoginState>(
          builder: (context, state) => CredentialsForm(
            title: AppStrings.welcome,
            subtitle: AppStrings.loginSubtitle,
            submitLabel: AppStrings.login,
            validatePassword: requiredField(AppStrings.enterYourPassword),
            isSubmitting: state is LoginSubmitting,
            exception: switch (state) {
              LoginFailed(:final exception) => exception,
              LoginIdle() || LoginSubmitting() || LoginSucceeded() => null,
            },
            onSubmit: context.read<LoginCubit>().login,
            alternativeQuestion: AppStrings.noAccountYet,
            alternativeLabel: AppStrings.createAccount,
            onAlternative: () => context.push(RoutePaths.register),
          ),
        ),
      ),
    );
  }
}

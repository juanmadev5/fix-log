import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:material_ui/material_ui.dart';

import '../../core/strings.dart';
import '../view_models/register_cubit.dart';
import '../view_models/register_state.dart';
import 'credentials_form.dart';

class RegisterScreen extends StatelessWidget {
  const RegisterScreen({super.key});

  static const _minPasswordLength = 6;

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text(AppStrings.registerTitle)),
      body: SafeArea(
        child: BlocBuilder<RegisterCubit, RegisterState>(
          builder: (context, state) => CredentialsForm(
            title: AppStrings.newAccount,
            subtitle: AppStrings.registerSubtitle,
            submitLabel: AppStrings.register,
            validatePassword: _validatePassword,
            isSubmitting: state is RegisterSubmitting,
            exception: switch (state) {
              RegisterFailed(:final exception) => exception,
              RegisterIdle() ||
              RegisterSubmitting() ||
              RegisterSucceeded() => null,
            },
            onSubmit: context.read<RegisterCubit>().register,
            alternativeQuestion: AppStrings.alreadyHaveAccount,
            alternativeLabel: AppStrings.signIn,
            onAlternative: () => context.pop(),
          ),
        ),
      ),
    );
  }

  String? _validatePassword(String? password) {
    if (password == null || password.isEmpty) {
      return AppStrings.enterYourPassword;
    }
    if (password.length < _minPasswordLength) {
      return AppStrings.passwordMinLength;
    }
    return null;
  }
}

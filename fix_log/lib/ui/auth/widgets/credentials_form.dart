import 'package:material_ui/material_ui.dart';

import '../../../domain/models/app_exceptions.dart';
import '../../../utils/validators.dart';
import '../../core/strings.dart';
import '../../core/theme/app_dimensions.dart';
import '../../core/widgets/app_button.dart';
import '../../core/widgets/app_logo.dart';
import '../../core/widgets/app_text_field.dart';
import '../../core/widgets/error_banner.dart';
import '../../core/widgets/responsive_body.dart';

/// Email and password form the login and registration screens share.
class CredentialsForm extends StatefulWidget {
  const CredentialsForm({
    super.key,
    required this.title,
    required this.subtitle,
    required this.submitLabel,
    required this.validatePassword,
    required this.isSubmitting,
    required this.exception,
    required this.onSubmit,
    required this.alternativeQuestion,
    required this.alternativeLabel,
    required this.onAlternative,
  });

  final String title;
  final String subtitle;
  final String submitLabel;
  final FormFieldValidator<String> validatePassword;
  final bool isSubmitting;
  final AppException? exception;
  final void Function(String email, String password) onSubmit;
  final String alternativeQuestion;
  final String alternativeLabel;
  final VoidCallback onAlternative;

  @override
  State<CredentialsForm> createState() => _CredentialsFormState();
}

class _CredentialsFormState extends State<CredentialsForm> {
  final _formKey = GlobalKey<FormState>();
  final _emailController = TextEditingController();
  final _passwordController = TextEditingController();

  @override
  void dispose() {
    _emailController.dispose();
    _passwordController.dispose();
    super.dispose();
  }

  void _submit() {
    if (!_formKey.currentState!.validate()) return;

    widget.onSubmit(
      _emailController.text.trim(),
      _passwordController.text.trim(),
    );
  }

  @override
  Widget build(BuildContext context) {
    final failure = widget.exception;

    return SingleChildScrollView(
      padding: const EdgeInsets.symmetric(
        horizontal: AppDimensions.spacing3xl,
        vertical: AppDimensions.spacing4xl,
      ),
      child: ResponsiveBody(
        maxWidth: AppDimensions.authMaxWidth,
        child: Form(
          key: _formKey,
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            spacing: AppDimensions.spacingXl,
            children: [
              _FormHeader(title: widget.title, subtitle: widget.subtitle),
              AppTextField(
                controller: _emailController,
                label: AppStrings.email,
                prefixIcon: Icons.email_outlined,
                keyboardType: TextInputType.emailAddress,
                validator: requiredField(AppStrings.enterYourEmail),
              ),
              _PasswordField(
                controller: _passwordController,
                validator: widget.validatePassword,
              ),
              if (failure != null) ErrorBanner(exception: failure),
              AppButton(
                label: widget.submitLabel,
                onPressed: _submit,
                isLoading: widget.isSubmitting,
              ),
              Center(
                child: _AlternativeAction(
                  question: widget.alternativeQuestion,
                  label: widget.alternativeLabel,
                  onPressed: widget.isSubmitting ? null : widget.onAlternative,
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _FormHeader extends StatelessWidget {
  const _FormHeader({required this.title, required this.subtitle});

  static const _logoSize = 64.0;

  final String title;
  final String subtitle;

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        const AppLogo(size: _logoSize),
        const SizedBox(height: AppDimensions.spacing2xl),
        Text(title, style: textTheme.headlineMedium),
        const SizedBox(height: AppDimensions.spacingSm),
        Text(subtitle, style: textTheme.bodyMedium),
        const SizedBox(height: AppDimensions.spacingXl),
      ],
    );
  }
}

class _PasswordField extends StatefulWidget {
  const _PasswordField({required this.controller, required this.validator});

  final TextEditingController controller;
  final FormFieldValidator<String> validator;

  @override
  State<_PasswordField> createState() => _PasswordFieldState();
}

class _PasswordFieldState extends State<_PasswordField> {
  bool _isObscured = true;

  @override
  Widget build(BuildContext context) {
    return AppTextField(
      controller: widget.controller,
      label: AppStrings.password,
      prefixIcon: Icons.lock_outline,
      obscureText: _isObscured,
      validator: widget.validator,
      suffixIcon: IconButton(
        icon: Icon(
          _isObscured
              ? Icons.visibility_outlined
              : Icons.visibility_off_outlined,
          size: AppDimensions.iconLg,
        ),
        onPressed: () => setState(() => _isObscured = !_isObscured),
      ),
    );
  }
}

class _AlternativeAction extends StatelessWidget {
  const _AlternativeAction({
    required this.question,
    required this.label,
    required this.onPressed,
  });

  final String question;
  final String label;
  final VoidCallback? onPressed;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return Wrap(
      crossAxisAlignment: WrapCrossAlignment.center,
      children: [
        Text(question, style: theme.textTheme.bodyMedium),
        TextButton(
          onPressed: onPressed,
          style: TextButton.styleFrom(
            padding: EdgeInsets.zero,
            minimumSize: Size.zero,
            tapTargetSize: MaterialTapTargetSize.shrinkWrap,
          ),
          child: Text(
            label,
            style: TextStyle(
              color: theme.colorScheme.primary,
              fontWeight: FontWeight.w600,
              fontSize: AppDimensions.fontBody,
            ),
          ),
        ),
      ],
    );
  }
}

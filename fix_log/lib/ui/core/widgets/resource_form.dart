import 'package:material_ui/material_ui.dart';

import '../../../domain/models/app_exceptions.dart';
import '../theme/app_dimensions.dart';
import 'app_button.dart';
import 'error_banner.dart';
import 'responsive_body.dart';

/// Form screen with its fields, its last error, and the save button.
class ResourceForm extends StatelessWidget {
  const ResourceForm({
    super.key,
    required this.formKey,
    required this.title,
    required this.saveLabel,
    required this.fields,
    required this.exception,
    required this.isSaving,
    required this.onSave,
  });

  final GlobalKey<FormState> formKey;
  final String title;
  final String saveLabel;
  final List<Widget> fields;
  final AppException? exception;
  final bool isSaving;
  final VoidCallback onSave;

  @override
  Widget build(BuildContext context) {
    final failure = exception;

    return Scaffold(
      appBar: AppBar(title: Text(title)),
      body: SafeArea(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(AppDimensions.spacing2xl),
          child: ResponsiveBody(
            maxWidth: AppDimensions.formMaxWidth,
            child: Form(
              key: formKey,
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                spacing: AppDimensions.spacingXl,
                children: [
                  ...fields,
                  if (failure != null) ErrorBanner(exception: failure),
                  AppButton(
                    label: saveLabel,
                    onPressed: onSave,
                    isLoading: isSaving,
                  ),
                ],
              ),
            ),
          ),
        ),
      ),
    );
  }
}

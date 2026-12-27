import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:material_ui/material_ui.dart';

import '../../../domain/models/customer.dart';
import '../../../utils/validators.dart';
import '../../core/strings.dart';
import '../../core/widgets/app_text_field.dart';
import '../../core/widgets/resource_form.dart';
import '../view_models/customer_form_cubit.dart';
import '../view_models/customer_form_state.dart';

class CustomerFormScreen extends StatefulWidget {
  const CustomerFormScreen({super.key, required this.customer});

  /// Customer to edit, or `null` to create one.
  final Customer? customer;

  @override
  State<CustomerFormScreen> createState() => _CustomerFormScreenState();
}

class _CustomerFormScreenState extends State<CustomerFormScreen> {
  final _formKey = GlobalKey<FormState>();
  late final _nameController = TextEditingController(
    text: widget.customer?.name,
  );
  late final _emailController = TextEditingController(
    text: widget.customer?.email,
  );
  late final _phoneController = TextEditingController(
    text: widget.customer?.phoneNumber,
  );

  bool get _isEditing => widget.customer != null;

  @override
  void dispose() {
    _nameController.dispose();
    _emailController.dispose();
    _phoneController.dispose();
    super.dispose();
  }

  void _save() {
    if (!_formKey.currentState!.validate()) return;

    final customerFormCubit = context.read<CustomerFormCubit>();
    final name = _nameController.text.trim();
    final email = _emailController.text.trim();
    final phoneNumber = _phoneController.text.trim();
    final customer = widget.customer;

    if (customer == null) {
      customerFormCubit.createCustomer(name, email, phoneNumber);
      return;
    }
    customerFormCubit.updateCustomer(
      Customer(
        id: customer.id,
        name: name,
        email: email,
        phoneNumber: phoneNumber,
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return BlocConsumer<CustomerFormCubit, CustomerFormState>(
      listener: (context, state) {
        if (state is CustomerFormSaved) context.pop(state.customer);
      },
      builder: (_, state) => ResourceForm(
        formKey: _formKey,
        title: _isEditing ? AppStrings.editCustomer : AppStrings.newCustomer,
        saveLabel: _isEditing ? AppStrings.update : AppStrings.saveCustomer,
        isSaving: state is CustomerFormSaving,
        exception: switch (state) {
          CustomerFormFailed(:final exception) => exception,
          CustomerFormEditing() ||
          CustomerFormSaving() ||
          CustomerFormSaved() => null,
        },
        onSave: _save,
        fields: [
          AppTextField(
            controller: _nameController,
            label: AppStrings.fullName,
            prefixIcon: Icons.person_outline,
            textCapitalization: TextCapitalization.words,
            autofocus: !_isEditing,
            validator: requiredField(AppStrings.enterName),
          ),
          AppTextField(
            controller: _emailController,
            label: AppStrings.email,
            prefixIcon: Icons.email_outlined,
            keyboardType: TextInputType.emailAddress,
            validator: requiredField(AppStrings.enterEmail),
          ),
          AppTextField(
            controller: _phoneController,
            label: AppStrings.phoneNumber,
            prefixIcon: Icons.phone_outlined,
            keyboardType: TextInputType.phone,
            validator: requiredField(AppStrings.enterPhoneNumber),
          ),
        ],
      ),
    );
  }
}

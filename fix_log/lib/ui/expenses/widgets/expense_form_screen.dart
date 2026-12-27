import 'package:flutter/services.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:material_ui/material_ui.dart';

import '../../../domain/models/expense.dart';
import '../../../utils/validators.dart';
import '../../core/strings.dart';
import '../../core/theme/app_dimensions.dart';
import '../../core/widgets/app_text_field.dart';
import '../../core/widgets/resource_form.dart';
import '../view_models/expense_form_cubit.dart';
import '../view_models/expense_form_state.dart';

class ExpenseFormScreen extends StatefulWidget {
  const ExpenseFormScreen({super.key, required this.expense});

  /// Expense to edit, or `null` to create one.
  final Expense? expense;

  @override
  State<ExpenseFormScreen> createState() => _ExpenseFormScreenState();
}

class _ExpenseFormScreenState extends State<ExpenseFormScreen> {
  static const _defaultQuantity = 1;
  static final _priceFormat = RegExp(r'^\d+\.?\d{0,2}');

  final _formKey = GlobalKey<FormState>();
  late final _titleController = TextEditingController(
    text: widget.expense?.title,
  );
  late final _detailsController = TextEditingController(
    text: widget.expense?.details,
  );
  late final _priceController = TextEditingController(
    text: widget.expense?.price.toString(),
  );
  late final _quantityController = TextEditingController(
    text: '${widget.expense?.quantity ?? _defaultQuantity}',
  );

  bool get _isEditing => widget.expense != null;

  @override
  void dispose() {
    _titleController.dispose();
    _detailsController.dispose();
    _priceController.dispose();
    _quantityController.dispose();
    super.dispose();
  }

  void _save() {
    if (!_formKey.currentState!.validate()) return;

    final expenseFormCubit = context.read<ExpenseFormCubit>();
    final title = _titleController.text.trim();
    final details = _detailsController.text.trim();
    final price = double.tryParse(_priceController.text) ?? 0;
    final quantity = int.tryParse(_quantityController.text) ?? 0;
    final expense = widget.expense;

    if (expense == null) {
      expenseFormCubit.createExpense(title, details, price, quantity);
      return;
    }
    expenseFormCubit.updateExpense(
      Expense(
        id: expense.id,
        title: title,
        details: details,
        price: price,
        quantity: quantity,
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return BlocConsumer<ExpenseFormCubit, ExpenseFormState>(
      listener: (context, state) {
        if (state is ExpenseFormSaved) context.pop(state.expense);
      },
      builder: (_, state) => ResourceForm(
        formKey: _formKey,
        title: _isEditing ? AppStrings.editExpense : AppStrings.newExpense,
        saveLabel: _isEditing ? AppStrings.update : AppStrings.saveExpense,
        isSaving: state is ExpenseFormSaving,
        exception: switch (state) {
          ExpenseFormFailed(:final exception) => exception,
          ExpenseFormEditing() ||
          ExpenseFormSaving() ||
          ExpenseFormSaved() => null,
        },
        onSave: _save,
        fields: [
          AppTextField(
            controller: _titleController,
            label: AppStrings.title,
            prefixIcon: Icons.title,
            textCapitalization: TextCapitalization.sentences,
            autofocus: !_isEditing,
            validator: requiredField(AppStrings.enterTitle),
          ),
          AppTextField(
            controller: _detailsController,
            label: AppStrings.details,
            prefixIcon: Icons.notes,
            maxLines: 3,
            textCapitalization: TextCapitalization.sentences,
            validator: requiredField(AppStrings.enterDetails),
          ),
          Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            spacing: AppDimensions.spacingLg,
            children: [
              Expanded(flex: 3, child: _buildPriceField()),
              Expanded(flex: 2, child: _buildQuantityField()),
            ],
          ),
        ],
      ),
    );
  }

  Widget _buildPriceField() {
    return AppTextField(
      controller: _priceController,
      label: AppStrings.priceInGs,
      prefixIcon: Icons.monetization_on_outlined,
      keyboardType: const TextInputType.numberWithOptions(decimal: true),
      inputFormatters: [FilteringTextInputFormatter.allow(_priceFormat)],
      validator: requiredField(AppStrings.required),
    );
  }

  Widget _buildQuantityField() {
    return AppTextField(
      controller: _quantityController,
      label: AppStrings.quantity,
      prefixIcon: Icons.numbers,
      keyboardType: TextInputType.number,
      inputFormatters: [FilteringTextInputFormatter.digitsOnly],
      validator: requiredField(AppStrings.required),
    );
  }
}

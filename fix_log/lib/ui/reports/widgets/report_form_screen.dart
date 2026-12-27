import 'package:flutter/services.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:material_ui/material_ui.dart';

import '../../../domain/models/customer.dart';
import '../../../domain/models/report.dart';
import '../../../utils/formatters.dart';
import '../../../utils/validators.dart';
import '../../core/strings.dart';
import '../../core/theme/app_colors.dart';
import '../../core/theme/app_dimensions.dart';
import '../../core/widgets/app_text_field.dart';
import '../../core/widgets/resource_form.dart';
import '../view_models/report_form_cubit.dart';
import '../view_models/report_form_state.dart';
import 'report_customer_field.dart';
import 'report_status_toggle.dart';

class ReportFormScreen extends StatefulWidget {
  const ReportFormScreen({super.key, required this.report});

  /// Report to edit, or `null` to create one.
  final Report? report;

  @override
  State<ReportFormScreen> createState() => _ReportFormScreenState();
}

class _ReportFormScreenState extends State<ReportFormScreen> {
  static final _firstDate = DateTime(2000);
  static final _lastDate = DateTime(2100);

  final _formKey = GlobalKey<FormState>();
  late final _detailsController = TextEditingController(
    text: widget.report?.details,
  );
  late final _costController = TextEditingController(
    text: widget.report?.cost.round().toString(),
  );
  late final _dateController = TextEditingController(
    text: formatDate(_selectedDate),
  );
  late DateTime _selectedDate = widget.report?.date ?? DateTime.now();
  late int? _selectedCustomerId = widget.report?.customerId;
  late bool _isCompleted = widget.report?.isCompleted ?? false;
  late bool _isPaid = widget.report?.isPaid ?? false;

  bool get _isEditing => widget.report != null;

  @override
  void dispose() {
    _detailsController.dispose();
    _costController.dispose();
    _dateController.dispose();
    super.dispose();
  }

  Future<void> _pickDate() async {
    final pickedDate = await showDatePicker(
      context: context,
      initialDate: _selectedDate,
      firstDate: _firstDate,
      lastDate: _lastDate,
    );
    if (pickedDate == null || !mounted) return;

    setState(() {
      _selectedDate = pickedDate;
      _dateController.text = formatDate(pickedDate);
    });
  }

  void _save() {
    if (!_formKey.currentState!.validate()) return;
    final customerId = _selectedCustomerId;
    if (customerId == null) return;

    final reportFormCubit = context.read<ReportFormCubit>();
    final details = _detailsController.text.trim();
    final cost = double.tryParse(_costController.text) ?? 0;
    final report = widget.report;

    if (report == null) {
      reportFormCubit.createReport(
        customerId,
        _selectedDate,
        details,
        _isCompleted,
        _isPaid,
        cost,
      );
      return;
    }
    reportFormCubit.updateReport(
      Report(
        id: report.id,
        customerId: customerId,
        date: _selectedDate,
        details: details,
        isCompleted: _isCompleted,
        isPaid: _isPaid,
        cost: cost,
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return BlocConsumer<ReportFormCubit, ReportFormState>(
      listener: (context, state) {
        if (state is ReportFormSaved) context.pop(state.report);
      },
      builder: (context, state) => ResourceForm(
        formKey: _formKey,
        title: _isEditing ? AppStrings.editReport : AppStrings.newReport,
        saveLabel: _isEditing ? AppStrings.update : AppStrings.saveReport,
        isSaving: state is ReportFormSaving,
        exception: switch (state) {
          ReportFormCustomersFailed(:final exception) ||
          ReportFormSaveFailed(:final exception) => exception,
          ReportFormLoadingCustomers() ||
          ReportFormEditing() ||
          ReportFormSaving() ||
          ReportFormSaved() => null,
        },
        onSave: _save,
        fields: [
          ReportCustomerField(
            customers: state.customers,
            selectedCustomer: _findSelectedCustomer(state.customers),
            isLoading: state is ReportFormLoadingCustomers,
            onReload: state is ReportFormCustomersFailed
                ? context.read<ReportFormCubit>().loadCustomers
                : null,
            onSelected: (customer) =>
                setState(() => _selectedCustomerId = customer.id),
          ),
          AppTextField(
            controller: _detailsController,
            label: AppStrings.workDetails,
            prefixIcon: Icons.notes,
            maxLines: 3,
            textCapitalization: TextCapitalization.sentences,
            validator: requiredField(AppStrings.enterDetails),
          ),
          AppTextField(
            controller: _costController,
            label: AppStrings.workCostInGs,
            prefixIcon: Icons.monetization_on_outlined,
            keyboardType: TextInputType.number,
            inputFormatters: [FilteringTextInputFormatter.digitsOnly],
            validator: requiredField(AppStrings.enterCost),
          ),
          AppTextField(
            controller: _dateController,
            label: AppStrings.date,
            prefixIcon: Icons.calendar_today_outlined,
            readOnly: true,
            onTap: _pickDate,
            suffixIcon: const Icon(
              Icons.arrow_drop_down,
              size: AppDimensions.iconLg,
            ),
          ),
          _buildStatusToggles(context),
        ],
      ),
    );
  }

  Customer? _findSelectedCustomer(List<Customer> customers) {
    return customers
        .where((customer) => customer.id == _selectedCustomerId)
        .firstOrNull;
  }

  Widget _buildStatusToggles(BuildContext context) {
    final theme = Theme.of(context);

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      spacing: AppDimensions.spacingMd,
      children: [
        Text(AppStrings.status, style: theme.textTheme.titleMedium),
        ReportStatusToggle(
          label: AppStrings.completed,
          subtitle: _isCompleted
              ? AppStrings.completedSubtitleOn
              : AppStrings.completedSubtitleOff,
          isOn: _isCompleted,
          activeColor: AppColors.success,
          icon: Icons.check_circle_outline,
          onChanged: (isCompleted) =>
              setState(() => _isCompleted = isCompleted),
        ),
        ReportStatusToggle(
          label: AppStrings.paid,
          subtitle: _isPaid
              ? AppStrings.paidSubtitleOn
              : AppStrings.paidSubtitleOff,
          isOn: _isPaid,
          activeColor: theme.colorScheme.primary,
          icon: Icons.payments_outlined,
          onChanged: (isPaid) => setState(() => _isPaid = isPaid),
        ),
      ],
    );
  }
}

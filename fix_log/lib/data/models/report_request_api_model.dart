/// Fields the client submits to create or replace a report.
class ReportRequestApiModel {
  const ReportRequestApiModel({
    required this.customerId,
    required this.date,
    required this.details,
    required this.isCompleted,
    required this.isPaid,
    required this.cost,
  });

  final int customerId;
  final DateTime date;
  final String details;
  final bool isCompleted;
  final bool isPaid;
  final double cost;

  Map<String, dynamic> toJson() {
    return {
      'customerId': customerId,
      'date': date.toUtc().toIso8601String(),
      'details': details,
      'isCompleted': isCompleted,
      'isPaid': isPaid,
      'cost': cost,
    };
  }
}

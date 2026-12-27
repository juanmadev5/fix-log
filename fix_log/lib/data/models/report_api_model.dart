class ReportApiModel {
  const ReportApiModel({
    required this.id,
    required this.customerId,
    required this.date,
    required this.details,
    required this.isCompleted,
    required this.isPaid,
    required this.cost,
  });

  factory ReportApiModel.fromJson(Map<String, dynamic> json) {
    return ReportApiModel(
      id: json['id'] as int,
      customerId: json['customerId'] as int,
      date: DateTime.parse(json['date'] as String),
      details: json['details'] as String,
      isCompleted: json['isCompleted'] as bool,
      isPaid: json['isPaid'] as bool,
      cost: (json['cost'] as num).toDouble(),
    );
  }

  final int id;
  final int customerId;
  final DateTime date;
  final String details;
  final bool isCompleted;
  final bool isPaid;
  final double cost;
}

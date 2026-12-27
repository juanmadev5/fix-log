class Report {
  const Report({
    required this.id,
    required this.customerId,
    required this.date,
    required this.details,
    required this.isCompleted,
    required this.isPaid,
    required this.cost,
  });

  final int id;
  final int customerId;

  /// Local date and time of the work.
  final DateTime date;
  final String details;
  final bool isCompleted;
  final bool isPaid;
  final double cost;
}

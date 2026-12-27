class Expense {
  const Expense({
    required this.id,
    required this.title,
    required this.details,
    required this.price,
    required this.quantity,
  });

  final int id;
  final String title;
  final String details;
  final double price;
  final int quantity;

  double get total => price * quantity;
}

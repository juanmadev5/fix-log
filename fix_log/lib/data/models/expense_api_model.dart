class ExpenseApiModel {
  const ExpenseApiModel({
    required this.id,
    required this.title,
    required this.details,
    required this.price,
    required this.quantity,
  });

  factory ExpenseApiModel.fromJson(Map<String, dynamic> json) {
    return ExpenseApiModel(
      id: json['id'] as int,
      title: json['title'] as String,
      details: json['details'] as String,
      price: (json['price'] as num).toDouble(),
      quantity: json['quantity'] as int,
    );
  }

  final int id;
  final String title;
  final String details;
  final double price;
  final int quantity;
}

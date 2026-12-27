/// Fields the client submits to create or replace an expense.
class ExpenseRequestApiModel {
  const ExpenseRequestApiModel({
    required this.title,
    required this.details,
    required this.price,
    required this.quantity,
  });

  final String title;
  final String details;
  final double price;
  final int quantity;

  Map<String, dynamic> toJson() {
    return {
      'title': title,
      'details': details,
      'price': price,
      'quantity': quantity,
    };
  }
}

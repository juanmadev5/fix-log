/// Fields the client submits to create or replace a customer.
class CustomerRequestApiModel {
  const CustomerRequestApiModel({
    required this.name,
    required this.email,
    required this.phoneNumber,
  });

  final String name;
  final String email;
  final String phoneNumber;

  Map<String, dynamic> toJson() {
    return {'name': name, 'email': email, 'phoneNumber': phoneNumber};
  }
}

class CustomerApiModel {
  const CustomerApiModel({
    required this.id,
    required this.name,
    required this.email,
    required this.phoneNumber,
  });

  factory CustomerApiModel.fromJson(Map<String, dynamic> json) {
    return CustomerApiModel(
      id: json['id'] as int,
      name: json['name'] as String,
      email: json['email'] as String,
      phoneNumber: json['phoneNumber'] as String,
    );
  }

  final int id;
  final String name;
  final String email;
  final String phoneNumber;
}

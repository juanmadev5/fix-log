class AccessTokenApiModel {
  const AccessTokenApiModel({required this.token, required this.email});

  factory AccessTokenApiModel.fromJson(Map<String, dynamic> json) {
    return AccessTokenApiModel(
      token: json['token'] as String,
      email: json['email'] as String,
    );
  }

  final String token;
  final String email;
}

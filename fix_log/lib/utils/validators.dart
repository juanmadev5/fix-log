/// Returns a form validator that shows [message] when the field is blank.
String? Function(String?) requiredField(String message) {
  return (value) {
    if (value == null || value.trim().isEmpty) return message;
    return null;
  };
}

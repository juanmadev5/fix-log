const _thousandsGroupLength = 3;

/// Formats [amount] without decimals and with dots between thousands.
String formatAmount(double amount) {
  final digits = amount.round().toString();
  final formatted = StringBuffer();
  for (var i = 0; i < digits.length; i++) {
    final remainingDigits = digits.length - i;
    if (i > 0 && remainingDigits % _thousandsGroupLength == 0) {
      formatted.write('.');
    }
    formatted.write(digits[i]);
  }
  return formatted.toString();
}

/// Formats [date] as `dd/mm/yyyy`.
String formatDate(DateTime date) {
  final day = date.day.toString().padLeft(2, '0');
  final month = date.month.toString().padLeft(2, '0');
  return '$day/$month/${date.year}';
}

/// Returns the first letter of the first two words of [name], or `?`.
String initialsOf(String name) {
  final initials = name
      .split(' ')
      .where((word) => word.isNotEmpty)
      .take(2)
      .map((word) => word[0])
      .join();
  if (initials.isEmpty) return '?';

  return initials.toUpperCase();
}

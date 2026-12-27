import 'package:material_ui/material_ui.dart';

class AppLogo extends StatelessWidget {
  const AppLogo({super.key, required this.size});

  static const _assetPath = 'assets/icon.png';
  static const _cornerRatio = 0.25;

  final double size;

  @override
  Widget build(BuildContext context) {
    return ClipRRect(
      borderRadius: BorderRadius.circular(size * _cornerRatio),
      child: Image.asset(_assetPath, width: size, height: size),
    );
  }
}

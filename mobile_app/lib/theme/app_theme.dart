import 'package:flutter/material.dart';

/// Bảng màu sáng sạch, tối giản đồng bộ thiết kế Selmate / RentMate mẫu.
class AppColors {
  static const primary = Color(0xFF164234); // xanh rừng đậm chủ đạo
  static const primaryDark = Color(0xFF0F2E24);
  static const link = Color(0xFF2D6A4F); // xanh lá vừa cho link & gạch chân tab
  static const accent = Color(0xFF8AC926); // xanh lá mạ điểm nhấn
  static const accentSoft = Color(0xFFECF7D6);
  static const tint = Color(0xFFEAF2EE); // xanh lá pastel dịu cho icon
  static const lilac = Color(0xFFCDE0D7);
  static const background = Color(0xFFF7F8F7);
  static const surface = Colors.white;
  static const card = Colors.white;
  static const imageBg = Color(0xFFF2F4F3);
  static const ink = Color(0xFF111815);
  static const muted = Color(0xFF6B7280);
  static const hint = Color(0xFF9CA3AF);
  static const border = Color(0xFFE8ECEA);
  static const divider = Color(0xFFE8ECEA);
  static const error = Color(0xFFDC2626);
  static const success = Color(0xFF16A34A);
}

const double pagePadding = 16;
const double cardRadius = 16;

ThemeData buildAppTheme() {
  final scheme = ColorScheme.fromSeed(
    seedColor: AppColors.primary,
    primary: AppColors.primary,
    onPrimary: Colors.white,
    primaryContainer: AppColors.tint,
    onPrimaryContainer: AppColors.ink,
    surface: Colors.white,
    onSurface: AppColors.ink,
    onSurfaceVariant: AppColors.muted,
    outline: AppColors.border,
    error: AppColors.error,
  );

  final btnRadius = BorderRadius.circular(28);

  return ThemeData(
    useMaterial3: true,
    colorScheme: scheme,
    scaffoldBackgroundColor: AppColors.background,
    dividerTheme: const DividerThemeData(
      color: AppColors.divider,
      thickness: 1,
      space: 1,
    ),
    appBarTheme: const AppBarTheme(
      backgroundColor: AppColors.background,
      surfaceTintColor: Colors.transparent,
      elevation: 0,
      scrolledUnderElevation: 0,
      centerTitle: true,
      foregroundColor: AppColors.ink,
    ),
    filledButtonTheme: FilledButtonThemeData(
      style: FilledButton.styleFrom(
        backgroundColor: AppColors.primary,
        foregroundColor: Colors.white,
        minimumSize: const Size(0, 48),
        padding: const EdgeInsets.symmetric(horizontal: 24),
        shape: RoundedRectangleBorder(borderRadius: btnRadius),
        textStyle: const TextStyle(fontSize: 15, fontWeight: FontWeight.w600),
        elevation: 0,
      ),
    ),
    outlinedButtonTheme: OutlinedButtonThemeData(
      style: OutlinedButton.styleFrom(
        minimumSize: const Size(0, 48),
        padding: const EdgeInsets.symmetric(horizontal: 24),
        shape: RoundedRectangleBorder(borderRadius: btnRadius),
        backgroundColor: Colors.white,
        side: const BorderSide(color: AppColors.primary, width: 1.2),
        foregroundColor: AppColors.primary,
        textStyle: const TextStyle(fontSize: 15, fontWeight: FontWeight.w600),
      ),
    ),
    textButtonTheme: TextButtonThemeData(
      style: TextButton.styleFrom(
        foregroundColor: AppColors.primary,
        textStyle: const TextStyle(fontSize: 14, fontWeight: FontWeight.w500),
      ),
    ),
    bottomSheetTheme: const BottomSheetThemeData(
      backgroundColor: Colors.white,
      surfaceTintColor: Colors.transparent,
      showDragHandle: true,
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(24)),
      ),
    ),
  );
}

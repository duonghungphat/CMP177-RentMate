import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:shared_preferences/shared_preferences.dart';

class AuthService {
  // Đổi 5xxx thành đúng cổng HTTP mà Project.Api đang lắng nghe
  static const String baseUrl = 'http://10.0.2.2:5091';

  static Future<String?> register({
    required String fullName,
    required String email,
    required String phoneNumber,
    required String password,
  }) async {
    final res = await http.post(
      Uri.parse('$baseUrl/api/auth/register'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({
        'fullName': fullName.trim(),
        'email': email.trim(),
        'phoneNumber': phoneNumber.trim(),
        'password': password,
      }),
    );

    if (res.statusCode == 200) return null; // Thành công (không có lỗi)
    return _extractError(res.body, 'Đăng ký thất bại.');
  }

  static Future<String?> login({
    required String email,
    required String password,
  }) async {
    final res = await http.post(
      Uri.parse('$baseUrl/api/auth/login'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({'email': email.trim(), 'password': password}),
    );

    if (res.statusCode == 200) {
      final data = jsonDecode(res.body) as Map<String, dynamic>;
      final prefs = await SharedPreferences.getInstance();
      await prefs.setString('token', data['token'] ?? '');
      await prefs.setString('fullName', data['fullName'] ?? '');
      await prefs.setString('email', data['email'] ?? '');
      return null; // Thành công
    }

    return _extractError(res.body, 'Đăng nhập thất bại.');
  }

  static Future<bool> isLoggedIn() async {
    final prefs = await SharedPreferences.getInstance();
    final token = prefs.getString('token');
    return token != null && token.isNotEmpty;
  }

  static Future<String> getSavedName() async {
    final prefs = await SharedPreferences.getInstance();
    return prefs.getString('fullName') ?? 'Người dùng';
  }

  static Future<void> logout() async {
    final prefs = await SharedPreferences.getInstance();
    await prefs.remove('token');
    await prefs.remove('fullName');
    await prefs.remove('email');
  }

  static String _extractError(String body, String fallback) {
    final trimmed = body.trim();
    if (trimmed.isEmpty) return fallback;
    try {
      final decoded = jsonDecode(trimmed);
      if (decoded is String) return decoded;
      if (decoded is Map && decoded['errors'] is Map) {
        final first = (decoded['errors'] as Map).values.first;
        if (first is List && first.isNotEmpty) return first.first.toString();
      }
      if (decoded is Map && decoded['title'] != null) {
        return decoded['title'].toString();
      }
    } catch (_) {
      return trimmed.replaceAll('"', '');
    }
    return fallback;
  }
}

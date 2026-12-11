import 'dart:convert';
import 'package:http/http.dart' as http;
import '../models/catalog_models.dart';
import 'auth_service.dart';

class CatalogService {
  static Future<List<CategoryModel>> getCategories() async {
    final res = await http.get(
      Uri.parse('${AuthService.baseUrl}/api/categories'),
    );
    if (res.statusCode != 200) {
      throw Exception('Không tải được danh mục (${res.statusCode}).');
    }
    final list = jsonDecode(res.body) as List<dynamic>;
    return list
        .map((e) => CategoryModel.fromJson(e as Map<String, dynamic>))
        .toList();
  }

  static Future<List<ItemModel>> getItems({
    int? categoryId,
    String? search,
    String? province,
  }) async {
    final queryParams = <String, String>{};
    if (categoryId != null) queryParams['categoryId'] = categoryId.toString();
    if (search != null && search.trim().isNotEmpty) {
      queryParams['search'] = search.trim();
    }
    if (province != null && province.trim().isNotEmpty) {
      queryParams['province'] = province.trim();
    }

    final uri = Uri.parse('${AuthService.baseUrl}/api/items').replace(
      queryParameters: queryParams.isEmpty ? null : queryParams,
    );
    final res = await http.get(uri);
    if (res.statusCode != 200) {
      throw Exception('Không tải được danh sách đồ cho thuê (${res.statusCode}).');
    }
    final list = jsonDecode(res.body) as List<dynamic>;
    return list
        .map((e) => ItemModel.fromJson(e as Map<String, dynamic>))
        .toList();
  }

  static Future<ItemModel> getItemById(int id) async {
    final res = await http.get(
      Uri.parse('${AuthService.baseUrl}/api/items/$id'),
    );
    if (res.statusCode == 404) {
      throw Exception('Sản phẩm không còn tồn tại.');
    }
    if (res.statusCode != 200) {
      throw Exception('Không tải được chi tiết sản phẩm (${res.statusCode}).');
    }
    return ItemModel.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
  }
}

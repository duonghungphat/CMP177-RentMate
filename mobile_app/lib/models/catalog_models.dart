import 'package:flutter/material.dart';
import '../services/auth_service.dart';

String? resolveImageUrl(String? path) {
  if (path == null || path.trim().isEmpty) return null;
  final trimmed = path.trim();
  if (trimmed.startsWith('http://') || trimmed.startsWith('https://')) {
    return trimmed;
  }
  return '${AuthService.baseUrl}$trimmed';
}

class CategoryModel {
  final int id;
  final String name;
  final String? description;
  final bool isActive;
  final String? imageUrl;
  final int? parentId;

  const CategoryModel({
    required this.id,
    required this.name,
    this.description,
    required this.isActive,
    this.imageUrl,
    this.parentId,
  });

  factory CategoryModel.fromJson(Map<String, dynamic> json) {
    return CategoryModel(
      id: (json['categoryId'] as num).toInt(),
      name: (json['categoryName'] ?? '') as String,
      description: json['description'] as String?,
      isActive: (json['isActive'] ?? true) as bool,
      imageUrl: resolveImageUrl(json['imageUrl'] as String?),
      parentId: (json['parentCategoryId'] as num?)?.toInt(),
    );
  }
}

class ItemImageModel {
  final int id;
  final String imageUrl;
  final bool isPrimary;

  const ItemImageModel({
    required this.id,
    required this.imageUrl,
    required this.isPrimary,
  });

  factory ItemImageModel.fromJson(Map<String, dynamic> json) {
    return ItemImageModel(
      id: (json['imageId'] as num).toInt(),
      imageUrl: resolveImageUrl(json['imageUrl'] as String?) ?? '',
      isPrimary: (json['isPrimary'] ?? false) as bool,
    );
  }
}

class ItemModel {
  final int id;
  final String name;
  final String? brand;
  final String description;
  final String? knownDefects;
  final bool requireVerifiedRenter;
  final num pricePerDay;
  final num depositAmount;
  final String condition;
  final String status;
  final String? province;
  final String? area;
  final int discountPercent;
  final int discountMinDays;
  final int categoryId;
  final String categoryName;
  final String ownerId;
  final String ownerName;
  final String? ownerAvatarUrl;
  final int rentCount;
  final DateTime createdAt;
  final String? imageUrl;
  final List<ItemImageModel> images;

  const ItemModel({
    required this.id,
    required this.name,
    this.brand,
    required this.description,
    this.knownDefects,
    required this.requireVerifiedRenter,
    required this.pricePerDay,
    required this.depositAmount,
    required this.condition,
    required this.status,
    this.province,
    this.area,
    required this.discountPercent,
    required this.discountMinDays,
    required this.categoryId,
    required this.categoryName,
    required this.ownerId,
    required this.ownerName,
    this.ownerAvatarUrl,
    required this.rentCount,
    required this.createdAt,
    this.imageUrl,
    required this.images,
  });

  bool get hasDeal => discountPercent > 0;

  String? get locationText {
    if (province == null || province!.isEmpty) return null;
    if (area == null || area!.isEmpty) return province;
    return '$area, $province';
  }

  factory ItemModel.fromJson(Map<String, dynamic> json) {
    return ItemModel(
      id: (json['itemId'] as num).toInt(),
      name: (json['itemName'] ?? '') as String,
      brand: json['brand'] as String?,
      description: (json['description'] ?? '') as String,
      knownDefects: json['knownDefects'] as String?,
      requireVerifiedRenter: (json['requireVerifiedRenter'] ?? false) as bool,
      pricePerDay: (json['pricePerDay'] ?? 0) as num,
      depositAmount: (json['depositAmount'] ?? 0) as num,
      condition: (json['condition'] ?? '') as String,
      status: (json['status'] ?? '') as String,
      province: json['province'] as String?,
      area: json['area'] as String?,
      discountPercent: ((json['discountPercent'] ?? 0) as num).toInt(),
      discountMinDays: ((json['discountMinDays'] ?? 0) as num).toInt(),
      categoryId: (json['categoryId'] as num).toInt(),
      categoryName: (json['categoryName'] ?? '') as String,
      ownerId: (json['ownerId'] ?? '') as String,
      ownerName: (json['ownerName'] ?? '') as String,
      ownerAvatarUrl: resolveImageUrl(json['ownerAvatarUrl'] as String?),
      rentCount: ((json['rentCount'] ?? 0) as num).toInt(),
      createdAt:
          DateTime.tryParse((json['createdAt'] ?? '') as String) ??
          DateTime.now(),
      imageUrl: resolveImageUrl(json['imageUrl'] as String?),
      images: ((json['images'] ?? []) as List)
          .map((e) => ItemImageModel.fromJson(e as Map<String, dynamic>))
          .toList(),
    );
  }
}

/// 250000 -> "250.000 đ"
String formatVnd(num value) {
  final negative = value < 0;
  final s = value.abs().round().toString();
  final buf = StringBuffer();
  for (var i = 0; i < s.length; i++) {
    if (i > 0 && (s.length - i) % 3 == 0) buf.write('.');
    buf.write(s[i]);
  }
  return '${negative ? '-' : ''}$buf đ';
}

String conditionLabel(String condition) {
  return switch (condition) {
    'New' => 'Mới',
    'LikeNew' => 'Như mới',
    'Good' => 'Tốt',
    'Fair' => 'Khá',
    'Damaged' => 'Hư hỏng',
    _ => condition,
  };
}

IconData categoryIconFor(String categoryName) {
  final lower = categoryName.toLowerCase();
  if (lower.contains('máy ảnh') ||
      lower.contains('quay') ||
      lower.contains('gimbal')) {
    return Icons.photo_camera_rounded;
  }
  if (lower.contains('cắm trại') ||
      lower.contains('lều') ||
      lower.contains('dã ngoại')) {
    return Icons.forest_rounded;
  }
  if (lower.contains('laptop') ||
      lower.contains('công nghệ') ||
      lower.contains('máy chiếu') ||
      lower.contains('âm thanh')) {
    return Icons.laptop_mac_rounded;
  }
  if (lower.contains('xe đạp') ||
      lower.contains('thể thao') ||
      lower.contains('di chuyển')) {
    return Icons.directions_bike_rounded;
  }
  return Icons.inventory_2_rounded;
}

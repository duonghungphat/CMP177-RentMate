import 'package:flutter/material.dart';
import 'package:shared_preferences/shared_preferences.dart';

import '../theme/app_theme.dart';
import 'home_screen.dart';

const String onboardingDoneKey = 'onboarding_done';

class _OnboardingPageData {
  final String before;
  final String bold;
  final String after;
  final String subtitle;
  final IconData front;
  final IconData back;

  const _OnboardingPageData({
    required this.before,
    required this.bold,
    required this.after,
    required this.subtitle,
    required this.front,
    required this.back,
  });
}

class OnboardingScreen extends StatefulWidget {
  const OnboardingScreen({super.key});

  @override
  State<OnboardingScreen> createState() => _OnboardingScreenState();
}

class _OnboardingScreenState extends State<OnboardingScreen> {
  final _controller = PageController();
  int _index = 0;

  static const _pages = <_OnboardingPageData>[
    _OnboardingPageData(
      before: 'Thuê ',
      bold: 'mọi thứ bạn cần',
      after: ' ngay gần nhà',
      subtitle: 'Máy ảnh, lều trại, laptop... thuê theo ngày với giá hợp lý.',
      front: Icons.photo_camera_rounded,
      back: Icons.forest_rounded,
    ),
    _OnboardingPageData(
      before: 'Kiếm tiền từ ',
      bold: 'đồ để không',
      after: '',
      subtitle: 'Đăng đồ cho thuê trong vài phút, tiền về ví sau mỗi đơn.',
      front: Icons.inventory_2_rounded,
      back: Icons.account_balance_wallet_rounded,
    ),
    _OnboardingPageData(
      before: 'Thuê ',
      bold: 'an tâm',
      after: ' với biên bản và tiền cọc',
      subtitle:
          'Ảnh lúc giao, lúc nhận và tiền cọc giữ hộ giúp cả hai bên yên tâm.',
      front: Icons.verified_user_rounded,
      back: Icons.receipt_long_rounded,
    ),
  ];

  @override
  void dispose() {
    _controller.dispose();
    super.dispose();
  }

  Future<void> _finish() async {
    final prefs = await SharedPreferences.getInstance();
    await prefs.setBool(onboardingDoneKey, true);
    if (!mounted) return;
    Navigator.of(context).pushReplacement(
      MaterialPageRoute(builder: (_) => const HomeScreen()),
    );
  }

  @override
  Widget build(BuildContext context) {
    final last = _index == _pages.length - 1;

    return Scaffold(
      backgroundColor: AppColors.background,
      body: SafeArea(
        child: Padding(
          padding: const EdgeInsets.symmetric(horizontal: pagePadding),
          child: Column(
            children: [
              SizedBox(
                height: 52,
                child: Align(
                  alignment: Alignment.centerRight,
                  child: last
                      ? null
                      : TextButton(
                          onPressed: _finish,
                          child: const Text(
                            'Bỏ qua',
                            style: TextStyle(color: AppColors.muted),
                          ),
                        ),
                ),
              ),
              Expanded(
                child: PageView.builder(
                  controller: _controller,
                  itemCount: _pages.length,
                  onPageChanged: (i) => setState(() => _index = i),
                  itemBuilder: (_, i) =>
                      _OnboardingPageView(page: _pages[i], flip: i == 1),
                ),
              ),
              Row(
                mainAxisAlignment: MainAxisAlignment.center,
                children: [
                  for (var i = 0; i < _pages.length; i++)
                    AnimatedContainer(
                      duration: const Duration(milliseconds: 240),
                      margin: const EdgeInsets.symmetric(horizontal: 4),
                      width: i == _index ? 26 : 8,
                      height: 8,
                      decoration: BoxDecoration(
                        color:
                            i == _index ? AppColors.primary : AppColors.lilac,
                        borderRadius: BorderRadius.circular(8),
                      ),
                    ),
                ],
              ),
              const SizedBox(height: 36),
              SizedBox(
                width: double.infinity,
                child: FilledButton(
                  onPressed: last
                      ? _finish
                      : () => _controller.nextPage(
                            duration: const Duration(milliseconds: 300),
                            curve: Curves.easeOut,
                          ),
                  child: Text(last ? 'Bắt đầu' : 'Tiếp'),
                ),
              ),
              const SizedBox(height: 28),
            ],
          ),
        ),
      ),
    );
  }
}

class _OnboardingPageView extends StatelessWidget {
  final _OnboardingPageData page;
  final bool flip;

  const _OnboardingPageView({required this.page, required this.flip});

  @override
  Widget build(BuildContext context) {
    return Column(
      children: [
        Expanded(
          child: Center(
            child: SizedBox(
              width: 240,
              height: 290,
              child: Stack(
                children: [
                  Positioned(
                    left: flip ? 0 : null,
                    right: flip ? null : 0,
                    bottom: 0,
                    child: _Capsule(icon: page.back, dark: true),
                  ),
                  Positioned(
                    left: flip ? null : 0,
                    right: flip ? 0 : null,
                    top: 0,
                    child: _Capsule(icon: page.front, dark: false),
                  ),
                ],
              ),
            ),
          ),
        ),
        const SizedBox(height: 20),
        Text.rich(
          TextSpan(
            style: const TextStyle(
              fontSize: 25,
              height: 1.3,
              color: AppColors.ink,
            ),
            children: [
              TextSpan(text: page.before),
              TextSpan(
                text: page.bold,
                style: const TextStyle(
                  fontWeight: FontWeight.w700,
                  color: AppColors.primary,
                ),
              ),
              TextSpan(text: page.after),
            ],
          ),
          textAlign: TextAlign.center,
        ),
        const SizedBox(height: 12),
        Text(
          page.subtitle,
          textAlign: TextAlign.center,
          style: const TextStyle(
            color: AppColors.muted,
            fontSize: 14,
            height: 1.5,
          ),
        ),
        const SizedBox(height: 24),
      ],
    );
  }
}

class _Capsule extends StatelessWidget {
  final IconData icon;
  final bool dark;

  const _Capsule({required this.icon, required this.dark});

  @override
  Widget build(BuildContext context) {
    return Container(
      width: 148,
      height: 224,
      decoration: BoxDecoration(
        color: dark ? AppColors.primary : AppColors.card,
        borderRadius: BorderRadius.circular(74),
        border: dark ? null : Border.all(color: AppColors.border),
      ),
      child: Icon(
        icon,
        size: 62,
        color: dark ? AppColors.accent : AppColors.primary,
      ),
    );
  }
}

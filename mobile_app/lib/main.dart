import 'package:flutter/material.dart';
import 'package:shared_preferences/shared_preferences.dart';

import 'screens/home_screen.dart';
import 'screens/onboarding_screen.dart';
import 'services/auth_service.dart';
import 'theme/app_theme.dart';

void main() {
  WidgetsFlutterBinding.ensureInitialized();
  runApp(const MyApp());
}

class MyApp extends StatelessWidget {
  const MyApp({super.key});

  Future<Widget> _resolveStartScreen() async {
    final results = await Future.wait<dynamic>([
      AuthService.isLoggedIn(),
      SharedPreferences.getInstance(),
    ]);
    final isLoggedIn = results[0] as bool;
    final prefs = results[1] as SharedPreferences;
    final onboardingDone = prefs.getBool(onboardingDoneKey) ?? false;

    if (isLoggedIn || onboardingDone) {
      return const HomeScreen();
    }
    return const OnboardingScreen();
  }

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'RentMate',
      debugShowCheckedModeBanner: false,
      theme: buildAppTheme(),
      home: FutureBuilder<Widget>(
        future: _resolveStartScreen(),
        builder: (context, snapshot) {
          if (!snapshot.hasData) {
            return const Scaffold(
              backgroundColor: AppColors.background,
              body: Center(
                child: CircularProgressIndicator(color: AppColors.primary),
              ),
            );
          }
          return snapshot.data!;
        },
      ),
    );
  }
}

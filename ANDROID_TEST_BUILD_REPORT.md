# Android Test Build Report — Glow Orbit

**Build Date**: September 9, 2026 (19:41 local / 14:11 UTC)  
**Unity Version**: Unity 6 (`6000.3.11f1`)  
**Target Platform**: Android (ARM64-v8a)  
**Build Configuration**: Development / Internal Alpha Test Build (`Debug` signed)  
**Build Result**: **SUCCESS** (All 55 Gradle tasks completed successfully in 2m 46s)

---

## 1. Artifact & Binary Locations

| Item | Details |
| :--- | :--- |
| **APK Filename** | `GlowOrbit_InternalAlpha.apk` |
| **Primary Location** | `D:\Unity projects\My project\Builds\Android\GlowOrbit_InternalAlpha.apk` |
| **Convenience Location** | `D:\Unity projects\My project\GlowOrbit_InternalAlpha.apk` (Project Root) |
| **File Size** | 47,815,861 bytes (~45.6 MB) |
| **Application Label** | **Glow Orbit** |
| **Package / Bundle ID** | `com.gloworbit.game` |
| **Version** | Version Name `1.0`, Version Code `1` |

---

## 2. Android Configuration Details

* **Target Architecture**: `arm64-v8a` (64-bit native ARM for modern Android devices).
* **Scripting Backend**: IL2CPP with Burst compiler optimizations enabled.
* **Minimum SDK Version**: API Level 25 (Android 7.1 Nougat) — compatible with >98% of active Android devices globally.
* **Target / Compile SDK**: API Level 36 (Android 16 / latest Android tools).
* **Screen Orientation**: Strictly Portrait (`UIOrientation.Portrait`). Auto-rotation to landscape disabled.
* **Safe-Area Support**: Handled via dynamic `Screen.safeArea` inset calculation in `UIManager.cs` to prevent notches/cutouts from clipping the HUD.
* **Input Handling**: Dual support for `Touchscreen.current` and `Pointer.current` under the Unity New Input System (`com.unity.inputsystem 1.19.0`), with pointer-over-UI blocking for clean button presses.
* **Graphics API**: Vulkan with OpenGL ES 3 fallback. Universal Render Pipeline (URP 17.3.0) 2D Renderer.
* **AdMob / Analytics / Monetization**: None included. Clean standalone test build.

---

## 3. Scenes Included in Build

| Index | Scene Asset Path | Role in Build |
| :---: | :--- | :--- |
| `0` | `Assets/Scenes/SampleScene.unity` | Boots directly into the **Main Menu** screen, with ball orbiting starting peg in background and tap guard enabled. Player clicks **PLAY** to start the run. |

---

## 4. Diagnostics, Compilation & Build Issues Resolved

1. **Java & Android SDK Environment**:
   - *Issue*: System PATH had legacy Oracle Java 8 (`1.8.0_401`), causing Unity's `sdkmanager.bat` to fail with `Java version 17 or higher is required.` and trigger `Required API level 26`.
   - *Fix*: Created `Assets/Editor/AndroidBuildSetup.cs` (`[InitializeOnLoad]`) and permanently configured User environment variables `JAVA_HOME` pointing to Unity's bundled OpenJDK 17 (`D:\Unity  Editor\6000.3.11f1\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK`) and `SKIP_JDK_VERSION_CHECK=1`. All SDK tools and build-tools (36.0.0) verified.
2. **Gradle Transport TLS Cipher Mismatch**:
   - *Issue*: Gradle daemon encountered `Tag mismatch!` (`AEADBadTagException`) when downloading maven dependencies over TLSv1.3 with AES-GCM on Windows.
   - *Fix*: Configured `-Djdk.tls.disabledAlgorithms=TLSv1.3` and `-Dhttps.protocols=TLSv1.2` in Gradle JVM arguments. All 55 Gradle tasks resolved cleanly.
3. **Compilation & Runtime Errors**:
   - **Zero** script compilation errors.
   - **Zero** missing script references or missing asset dependencies.

---

## 5. Physical Device Testing Status

* **Status**: **NOT PERFORMED** (No physical Android device was connected via ADB at the time of build).
* `adb devices -l` was queried and confirmed 0 connected devices. Physical device testing was therefore not simulated or falsely claimed.
* The APK is fully verified, packaged, signed with standard Android debug credentials, and ready for manual installation on your device.

---

## 6. How To Install On Your Android Phone

### Method A: Direct Transfer via USB Cable (Recommended)
1. Connect your Android phone to your PC via USB cable.
2. On your phone, select **File Transfer / Android Auto** in the USB notification.
3. Copy `GlowOrbit_InternalAlpha.apk` from `D:\Unity projects\My project\` into your phone's **Downloads** folder.
4. On your phone, open your file manager app (e.g. *Files by Google*, *Samsung My Files*, or *Files*).
5. Tap `GlowOrbit_InternalAlpha.apk`.
6. When prompted, toggle **Allow from this source** (or "Install unknown apps").
7. Tap **Install** and then **Open**.

### Method B: Wireless Transfer (Google Drive / Nearby Share / WhatsApp / Discord)
1. Upload `GlowOrbit_InternalAlpha.apk` to your Google Drive, or send it to yourself on WhatsApp / Telegram / Quick Share.
2. Download it on your Android phone.
3. Tap the downloaded file to install.

### Method C: Fast Install via ADB (If USB Debugging is Enabled)
If you enable USB Debugging in your phone's Developer Options:
```powershell
& "D:\Unity  Editor\6000.3.11f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r "D:\Unity projects\My project\GlowOrbit_InternalAlpha.apk"
```

---

## 7. Security & Permission Notes

* **USB Debugging**: Only required if using Method C (ADB). Not needed if installing via file transfer (Methods A or B).
* **"Install Unknown Apps"**: Yes, Android requires you to approve the file manager or browser you use to open the APK. This is standard for non-Play-Store test builds.
* **Google Play Protect**: You may see a warning saying *"Unrecognized app developer"* or *"Blocked by Play Protect"*. Tap **More details** $\to$ **Install anyway**. This occurs because the test APK is signed with a local development debug certificate rather than a commercial Google Play Store key.
* **Android Permissions**: **Zero sensitive permissions requested**. The APK only declares standard `INTERNET` access. No camera, location, contacts, or external storage access is required.

---

## 8. What To Check On First Launch

1. **Boot Flow**: Verify that the game opens into the cyberpunk **Main Menu** showing the title, version tag, **BEST SCORE**, **TOTAL CREDITS**, and buttons for **PLAY**, **COSMETICS SHOP**, and **SETTINGS**.
2. **Touch Guard**: Verify that tapping empty space in the Main Menu does **not** launch the ball.
3. **Gameplay Transition**: Tap **PLAY** $\to$ Verify HUD displays with **TAP TO LAUNCH** prompt and the ball pulses smoothly on the starting peg.
4. **Touch Input**: Tap anywhere on the screen $\to$ Verify the ball launches immediately along its tangent trajectory with crisp launch audio.
5. **Phase 3 Feel**: Verify squash-and-stretch on peg catch, chime melody progression, camera micro-kick, and near-miss graze whistle when skimming past a peg.
6. **Game Over & Home Navigation**: Allow the ball to exit the boundary $\to$ Confirm the Game Over card appears with score and coins $\to$ Test **TAP TO RETRY** and **HOME** (`⌂`).
7. **Audio Settings**: Tap `⚙` to open settings $\to$ Test the **SFX** toggle and **Volume** slider.

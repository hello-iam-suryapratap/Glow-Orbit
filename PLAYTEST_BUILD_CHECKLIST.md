# Glow Orbit — Playtest Build Checklist (Phase 3: Polish & Game Feel)

This checklist provides standard operating procedures for validating release and playtest builds of **Glow Orbit** across target platforms (Mobile Android/iOS, WebGL, PC Standalone).

---

## 1. Build Configuration & Target Settings
- [ ] **Unity Version**: Unity 6 (`6000.3.11f1`) or higher.
- [ ] **Render Pipeline**: Universal Render Pipeline (URP 17.3.0) with 2D Renderer configured.
- [ ] **Target Frame Rate**:
  - Mobile: Solid 60 FPS (recommended: 120 FPS on ProMotion / high-refresh displays).
  - VSync / frame rate cap enforced via `Application.targetFrameRate = 60` or `120`.
- [ ] **Orientation**: Strictly Portrait (`ScreenOrientation.Portrait`). Auto-rotation disabled.
- [ ] **Reference Resolution**: $1080 \times 1920$ (9:16 aspect ratio). Canvas Scaler set to `Scale With Screen Size`, Match Width/Height = `0.5`.
- [ ] **Input System**: Unity New Input System package active and responsive to touches, mouse clicks, and spacebar.

---

## 2. Core Game Feel & Visual Feedback Verification
- [ ] **Orbit Visual Clarity**:
  - [ ] Pivot ring outer perimeter is sharp, clearly defining the exact launch radius.
  - [ ] Subtle breathing pulse while orbiting confirms active ready state.
  - [ ] Aim guide laser is visible, indicating instantaneous tangent trajectory.
- [ ] **Tap / Release Feedback**:
  - [ ] Crisp launch chirp plays immediately upon tap with zero perceived audio latency (< 20 ms).
  - [ ] Pivot ring emits an expanding neon flare upon ball departure.
  - [ ] Ball trail brightens to maximum emission upon release.
- [ ] **Catch Feedback & Juiciness**:
  - [ ] Ball squashes and stretches smoothly ($1.35\times$ punch lerping back over 0.16s).
  - [ ] Peg emits an expanding circular neon shockwave and 16-spark electric radial burst.
  - [ ] Triple-harmonic crystal catch chime plays, stepping up in pitch with consecutive scores.
  - [ ] Camera performs subtle micro-kick ($0.06\,\text{s}$ duration, $0.12\,\text{m}$ amplitude).
  - [ ] HUD score text punches up with elastic bounce feedback.
- [ ] **Near-Miss Feedback**:
  - [ ] When the ball passes within $0.45\,\text{m}$ outside the catch radius, soft airy graze whistle triggers.
  - [ ] Peg emits a faint ripple flash and subtle spark spray.
  - [ ] Flight path, velocity, and hit detection remain completely unaltered (strictly aesthetic).
- [ ] **Miss / Game Over Feedback**:
  - [ ] Ball dissolves into alpha fade smoothly.
  - [ ] Low-frequency thud / miss sound plays.
  - [ ] Camera performs impact trauma shake ($0.30\,\text{s}$).
  - [ ] Smooth `CanvasGroup` crossfade reveals Game Over card ($0.18\,\text{s}$).

---

## 3. Visual Hierarchy & Contrast Readability
- [ ] **Peg Visual States**:
  - **Current Pivot Peg**: 100% full brightness, active orbital glow ring.
  - **Next Target Peg**: 100% brightness with pulsing accent ring drawing player focus.
  - **Previous Pegs (Passed)**: Faded to 35–40% alpha, non-distracting background element.
  - **Future Pegs (Ahead)**: 70% opacity, anticipating upcoming trajectory.
- [ ] **Stage Progression Palette**:
  - **Stage 1 (Scores 0–10)**: Cyber Cyan (`#00F5FF`)
  - **Stage 2 (Scores 11–25)**: Electric Neon Blue (`#1E90FF`)
  - **Stage 3 (Scores 26–50)**: Neon Violet (`#9933FF`)
  - **Stage 4 (Scores 51–100)**: Vivid Magenta (`#FF007F`)
  - **Stage 5 (Scores 101+)**: Solar Gold (`#FFD700`)
- [ ] **Stage Milestone Banner**:
  - Stage transition banner fades in, displays stage title, and fades out cleanly without blocking ball visibility.

---

## 4. Audio Quality & Mixing
- [ ] **Balance**:
  - Launch chirp: Distinct, snappy, non-fatiguing.
  - Catch chime: Melodic, rich harmonics, satisfying milestone reward.
  - Near-miss whistle: Subtle, non-intrusive graze cue.
  - Miss thud: Heavy, clear failure signal.
- [ ] **Settings Integration**:
  - SFX Mute toggle immediately silences all in-game sound effects.
  - Volume slider smoothly scales master procedural audio output.

---

## 5. Mobile & Edge-Case Testing Protocol
- [ ] **Rapid Tapping**: Spamming the screen during flight or death does not cause desyncs, ghost catches, or stuck states.
- [ ] **Restart Debounce**: Game Over restart button enforces a 0.35s debounce delay to prevent accidental retries on death.
- [ ] **Object Pooling & Garbage Collection**:
  - Peg recycling does not allocate heap memory per frame.
  - Running for 200+ catches shows zero GC frame drops / hitches.
- [ ] **Screen Bounds & Safe Area**:
  - On phones with notches / dynamic islands, HUD elements (Score, Settings, Coins) sit safely within safe margin.
  - Peg generation never positions pegs outside visible screen width.
- [ ] **Data Persistence**:
  - Closing and reopening the application preserves High Score and Total Credits wallet.

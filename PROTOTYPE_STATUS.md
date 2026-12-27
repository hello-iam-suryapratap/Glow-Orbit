# Prototype Status — Glow Orbit (Phase 3: Polish & Game Feel Complete)

## 1. Current Core Loop & State Architecture
1. **Main Menu State (`GameState.MainMenu`)**:
   - Boots directly into clean cyberpunk **Main Menu**.
   - Background ball orbits starting peg with live breathing pulse, with player taps guarded.
   - UI displays:
     - Title: **GLOW ORBIT** with subtitle "• HYPER-CASUAL PRECISION ARCADE •".
     - Badges: **BEST SCORE** and **TOTAL CREDITS** (persistent wallet).
     - CTAs: **PLAY** (enters Ready state), **COSMETICS SHOP** (Phase 4 placeholder modal), **SETTINGS** (audio controls).
2. **Ready State (`GameState.Ready`)**:
   - HUD reveals live score counter, credit wallet, and settings button.
   - **TAP TO LAUNCH** prompt guides the player.
   - Ball exhibits subtle breathing glow pulse ($1.0 \pm 0.06$ scale) confirming ready state.
   - Aim guide laser projects instantaneous tangent trajectory, switching to golden-green when lined up with target.
3. **Orbital & Flying Phase (`GameState.Playing`)**:
   - Player taps: Crisp launch audio snap ($340 \to 960\,\text{Hz}$) plays immediately.
   - Vacated peg emits an expanding departure ring flare ($1.4\times$).
   - Ball trail brightens to maximum emission and shoots along tangent trajectory ($18\,\text{m/s}$).
4. **Catch Phase**:
   - Continuous line-segment collision detection checks for intersection within catch radius.
   - Upon contact:
     - Ball latches and snaps cleanly to orbit radius, reversing orbital direction.
     - Ball squashes and stretches ($1.35\times$ punch lerping back over $0.16\,\text{s}$).
     - Peg emits an expanding neon shockwave and 16-spark electric radial burst.
     - Camera executes micro-kick ($0.06\,\text{s}$, $0.12\,\text{m}$ amplitude).
     - HUD score punches up with elastic scale feedback; wallet earns +1 coin.
     - Crystalline triple-harmonic chime plays, scaling up the musical pitch with streak count.
     - Caught peg becomes new pivot; camera tracks upward; next procedural pegs spawn ahead.
5. **Near-Miss Grace Cue**:
   - If ball passes within $0.45\,\text{m}$ outside catch radius without contact, soft graze whistle triggers with subtle peg spark spray.
   - Strictly aesthetic—no collision or trajectory alterations.
6. **Peg Visual Hierarchy**:
   - **Current Pivot Peg**: Full brightness ($100\%$), active solid orbital ring.
   - **Next Target Peg**: Full brightness ($100\%$) with pulsing accent ring ($1.0 \text{--} 1.25\times$) at $5\,\text{Hz}$.
   - **Previous Pegs**: Faded to $38\%$ alpha, receding into background.
   - **Future Pegs**: Displayed at $70\%$ alpha.
7. **5-Stage Difficulty & Visual Theme Progression**:
   - **Stage 1 (0–10)**: Cyber Cyan (`#00F5FF`), 100% scale, static, 180°/s orbit.
   - **Stage 2 (11–25)**: Electric Blue (`#1E90FF`), 80% scale, static, 210°/s orbit.
   - **Stage 3 (26–50)**: Neon Violet (`#9933FF`), 70% scale, lateral oscillation, 240°/s orbit.
   - **Stage 4 (51–100)**: Vivid Magenta (`#FF007F`), 55% scale, fast lateral oscillation, 280°/s orbit.
   - **Stage 5 (101+)**: Solar Gold (`#FFD700`), 45% scale, chaotic drift, 320°/s orbit.
8. **Miss & Game Over Phase (`GameState.GameOver`)**:
   - If ball exits boundary, ball dissolves smoothly into alpha fade over $0.25\,\text{s}$.
   - Low-frequency impact thud plays; camera triggers $0.30\,\text{s}$ trauma shake.
   - Smooth `CanvasGroup` crossfade ($0.18\,\text{s}$) presents Game Over card with score, best score, run earnings, Total Credits, **TAP TO RETRY**, **DOUBLE COINS**, and footer navigation (**HOME** and **SETTINGS**).
   - $0.35\,\text{s}$ restart debounce prevents accidental click-throughs.

---

## 2. Implemented Components & Verification Status
| Component / System | File / Location | Implementation & Verification Status |
| :--- | :--- | :---: |
| **Game State Machine** | [`GameManager.cs`](file:///d:/Unity%20projects/My%20project/Assets/Scripts/GameManager.cs) | Resilient singleton, full lifecycle verified live |
| **Ball Visuals & Scaling** | [`BallController.cs`](file:///d:/Unity%20projects/My%20project/Assets/Scripts/BallController.cs) | Verified: Preserves $0.42$ base scale, breathing pulse, squash/stretch, dissolve death |
| **Peg Visual Hierarchy** | [`Peg.cs`](file:///d:/Unity%20projects/My%20project/Assets/Scripts/Peg.cs) | Verified: Current Pivot, Next Target pulse, Previous faded ($38\%$), Future ($70\%$) |
| **Procedural Audio Suite** | [`SoundEffects.cs`](file:///d:/Unity%20projects/My%20project/Assets/Scripts/SoundEffects.cs) | Verified: Launch chirp, triple-harmonic catch chimes, near-miss whistle, miss thud |
| **Camera Juice** | [`CameraFollow.cs`](file:///d:/Unity%20projects/My%20project/Assets/Scripts/CameraFollow.cs) | Verified: Micro-kick ($0.06\text{s}$) on catch, trauma shake ($0.30\text{s}$) on miss |
| **Dynamic Color Progression** | [`DifficultyConfig.cs`](file:///d:/Unity%20projects/My%20project/Assets/Scripts/DifficultyConfig.cs) | Verified live: Cyan $\to$ Blue $\to$ Violet $\to$ Magenta $\to$ Gold across 5 stages |
| **UI Transitions** | [`UIManager.cs`](file:///d:/Unity%20projects/My%20project/Assets/Scripts/UIManager.cs) | Verified: Smooth `CanvasGroup` alpha fades ($0.18\text{s}$), resilient singleton |
| **Peg Spawning & Pooling** | [`PegSpawner.cs`](file:///d:/Unity%20projects/My%20project/Assets/Scripts/PegSpawner.cs) | Verified: Bounds clamping, theme dissemination, clean recycling |
| **Persistence & Settings** | [`GameManager.cs`](file:///d:/Unity%20projects/My%20project/Assets/Scripts/GameManager.cs) | Verified: High score, credits, volume & mute states persist across sessions |

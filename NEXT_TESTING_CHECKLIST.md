# Next Testing Checklist — Glow Orbit (Phase 2 Validation & QA)

## 1. Game State & Screen Navigation
- [x] **Boot to Main Menu**: Launch the game; verify the Main Menu screen is displayed, background peg is orbiting, and no accidental launch occurs on screen tap.
- [x] **Play CTA**: Tap the primary "PLAY" button on the Main Menu; verify HUD appears with current score (0), credits balance, and "TAP TO LAUNCH" prompt.
- [x] **In-Game Settings**: Tap the gear icon in the top-left corner during Ready or Playing state; verify Settings modal opens and gameplay is paused/tap-guarded.
- [x] **Audio Controls**: Toggle SFX mute/unmute and drag master volume slider; verify immediate audio response and that settings persist across app restarts.
- [x] **Shop Placeholder**: Tap "COSMETICS SHOP" from Main Menu; verify "COMING IN PHASE 4" modal opens and can be dismissed via "✕" or "RETURN TO MENU".
- [x] **Home Navigation**: Upon Game Over, tap the Home icon (`⌂`); verify smooth return to Main Menu with updated high score and total credits.

## 2. Core Mechanics & Launch Feel
- [x] **Orbital Motion**: Verify ball rotates smoothly around the active peg with consistent angular velocity.
- [x] **Tangential Release**: Tap anywhere on screen; verify ball disconnects immediately along its tangent velocity vector without delay or curving.
- [x] **Fairness Window**: Verify catches trigger fairly when passing within the peg's catch radius (forgiving collision margin).
- [x] **Direction Alternation**: Verify orbit direction reverses cleanly upon latching to each subsequent peg.
- [x] **Visual Polish & Feedback**: Verify peg pulse scale, expanding ripple ring, 16-spark particle burst, camera micro-kick (`0.08s`), and rising musical chime on every catch.

## 3. Difficulty Curve (Stages 1–5)
- [x] **Stage 1 (0–10 Catches)**: Static pegs, 100% scale, 180°/s orbit, generous hit margin (Warm-up).
- [x] **Stage 2 (11–25 Catches)**: Static pegs, 80% scale, 210°/s orbit (Ramp-up).
- [x] **Stage 3 (26–50 Catches)**: Moving pegs, 70% scale, 240°/s orbit, slow lateral sine oscillation (Wobble).
- [x] **Stage 4 (51–100 Catches)**: Moving pegs, 55% scale, 280°/s orbit, faster movement (Snap Reflex).
- [x] **Stage 5 (100+ Catches)**: Moving pegs, 45% scale, 320°/s orbit, maximum dynamic speed (Endless Chaos).
- [x] **Debug Hotkeys**: Press keys `1`, `2`, `3`, `4`, `5` during play to instantly jump to each difficulty stage and verify stage banner notifications.

## 4. Endless Generation & Screen Safety
- [x] **Procedural Generation**: Verify at least 3–4 pegs remain spawned ahead of the camera at all times.
- [x] **Horizontal Clamping**: Verify that moving pegs and wide orbits are strictly clamped inside the portrait screen bounds (`camHalfWidth - moveWidth - pegRadius - safeMargin`).
- [x] **Culling**: Verify that obsolete pegs trailing below `camY - 12` are cleanly destroyed.

## 5. Economy & Persistence
- [x] **Catch Credits**: Verify each successful catch awards +1 coin directly to total wallet.
- [x] **Game Over Summary**: Verify Game Over screen displays correct run score, all-time high score, coins earned this run, and total bank balance.
- [x] **Double Coins Simulation**: Tap "DOUBLE COINS" on Game Over screen; verify run earnings are doubled, credited to wallet, and persisted in `PlayerPrefs`.
- [x] **Persistence Check**: Restart Play Mode; verify high score and total coins reload accurately.

## 6. Stability & Repeated Play Stress Test
- [x] **5x Fast Retries**: Tap "TAP TO RETRY" rapidly 5 times in a row; verify peg count remains strictly at baseline (3 active pegs) with zero duplicate objects or orphan clones.
- [x] **Menu-to-Play-to-Menu Loops**: Cycle repeatedly between Main Menu, In-Game, and Game Over; confirm zero `NullReferenceException` or missing UI references.

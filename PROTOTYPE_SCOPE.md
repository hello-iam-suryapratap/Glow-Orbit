# Glow Orbit — Prototype Scope

## Core Gameplay Loop
The player observes a glowing ball orbiting automatically around a fixed peg.
1. **Player Action**: Tap / Click / Spacebar to release the ball.
2. **Core Mechanic**: The ball detaches and hurtles in a straight line along its instantaneous tangent vector at high speed.
3. **Challenge**: Precise timing to align the tangential flight with the position of the next peg ahead.
4. **Result**:
   - **Catch**: If the ball collides with the target peg, it instantly latches on, matches the orbit radius, and begins orbiting the new peg. Score increments (+1 coin).
   - **Miss**: If the ball misses and travels off-screen / out of bounds, the run terminates immediately.
5. **Reward / Consequence**: Score increments, next peg is dynamically spawned ahead with progressive challenge (higher speed / smaller peg size), camera follows upward. On miss, Game Over is triggered with score summary.
6. **Repeat**: Immediate tap to restart and retry from Peg 0.

## Required Systems
- **Orbit & Physics System**: Computes 2D circular orbit around the active peg and straight ballistic flight on release.
- **Peg Collision / Catch Detection**: Detects contact between ball and next peg, transitioning state from ballistic flight to circular orbit.
- **Peg Generator**: Spawns pegs ahead in reachable positions and cleans up obsolete pegs behind the player.
- **Camera Follow**: Smoothly scrolls the viewport upward to keep the current peg and forward trajectory centered.
- **Game State & Score Manager**: Handles Ready, Playing, and GameOver states, and keeps score and high score.
- **Minimal HUD & UI**: Displays current score during gameplay and a Game Over screen with restart option.

## Player Interactions
- **Single Tap / Left Click / Spacebar**:
  - While orbiting: Releases the ball along its current tangent.
  - On Game Over: Restarts the game immediately.

## Win Condition
- As an endless arcade reflex game, there is no fixed final win screen;  success is beating previous high scores, chaining consecutive catches, and advancing through escalating difficulty stages.

## Lose Condition
- The ball flies past the next peg and leaves the playable camera boundary / bounds without latching onto a peg.

## Restart Condition
- When Game Over is displayed, tapping the screen or pressing the restart button resets the score to 0, resets camera and peg positions, and places the ball into an initial orbit around the starting peg.

## Intentionally Excluded
- **AdMob Ads**: Interstitial, rewarded video revive, double coin bonus.
- **Cosmetic Shop & Economy**: Unlocking ball skins, particle trails, UI themes, and music packs.
- **Audio & Chiptune Soundtrack**: Multi-track dynamic background music and audio mixing.
- **Complex Curve Datasets**: Advanced 5-tier ScriptableObject difficulty pipelines (streamlined to direct progressive math).
- **Post-Processing Fine-Tuning**: Complex URP bloom volume adjustments (standard bright unlit glow colors used).
- **Platform Packaging**: Android Google Play & itch.io build pipeline configurations.

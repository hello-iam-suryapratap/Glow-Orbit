# Glow Orbit — Phase 3: Polish & Game Feel Technical Notes

## 1. Executive Summary
Phase 3 elevates the proven core loop of **Glow Orbit** with visual clarity, rhythmic responsiveness, tactile game feel ("juice"), and aesthetic coherence. All adjustments were implemented without modifying the fundamental orbit physics, launch speed, or hit-box formulas established in Phases 1 and 2.

---

## 2. Parameter & Tuning Reference

### A. Orbital Mechanics & Visual Priming
- **Ball Scale**: Standard baseline `0.42` in world units ($0.42 \times 0.42 \times 1.0$).
- **Breathing Pulse**: In `State.Orbiting` and `State.Ready`, scale pulses continuously:
  $$\text{scale} = \text{baseScale} \times (1.0 + 0.06 \cdot \sin(7 \cdot t))$$
  Gives organic, primed energy without disrupting release trajectory estimation.
- **Aim Guide**: Dynamic 2-point tangent ray, length $3.2\,\text{m}$.
  - Color gradient: Cyan (`#00FFFF`) fading to transparent blue at ray terminus.
  - Alignment cue: Shifts to golden-green when heading is within $\pm 7.5^\circ$ of the next target peg center.

### B. Launch & Release Feedback
- **Launch Snap Audio**: Procedural synthesis via `SoundEffects.CreateLaunchClip()`. Frequency sweeps rapidly upwards from $340\,\text{Hz} \to 960\,\text{Hz}$ over $0.045\,\text{s}$ with exponential decay.
- **Pivot Ring Departure Flare**: When the ball launches, the vacated peg executes `OnBallLaunch()`, triggering an instantaneous $1.4\times$ ring scale pulse that relaxes back over $0.15\,\text{s}$.
- **Trail Emission**: Ball `TrailRenderer` flares to maximum opacity ($0.95$) and dynamic width ($0.22 \to 0.0$).

### C. Catch Feedback & Juiciness
- **Squash & Stretch**: Upon peg contact, the ball punches to $1.35\times$ scale before lerping smoothly back to baseline over $0.16\,\text{s}$ ($\text{decay speed} = 6.0$).
- **Triple-Harmonic Catch Chime**:
  - Base frequency: $440 \cdot 2^{(\text{streak} \pmod{12})/12}\,\text{Hz}$
  - Overtones: Fundamental ($1.0\times$), Second Harmonic ($2.0\times$ at $0.35$ amplitude), Fifth Harmonic ($1.5\times$ at $0.22$ amplitude) for a bell-like, crystalline chime.
- **Radial Shockwave & Particle Burst**: Peg ring ripples outwards ($1.0 \to 2.2\times$ over $0.25\,\text{s}$ with alpha fade) accompanied by a 16-spark electric radial burst.
- **Camera Micro-Kick**:
  - Duration: $0.06\,\text{s}$
  - Kick Amplitude: $0.12\,\text{m}$ along instantaneous impact direction.

### D. Near-Miss Grace Feedback
- **Detection Criteria**:
  $$\text{catchRadius} < \text{distanceToTarget} \le \text{catchRadius} + 0.45\,\text{m}$$
- **Aesthetic Cue**: Soft airy whistle synthesized via `SoundEffects.CreateNearMissClip()` ($620\,\text{Hz} \to 440\,\text{Hz}$ gentle downsweep over $0.09\,\text{s}$) accompanied by a subtle spark spray on the target peg.
- **Fairness Guarantee**: Zero gameplay influence—no gravity pull, no trajectory snapping, no score alterations.

### E. Failure & Game Over Feedback
- **Ball Dissolve**: Upon missing the screen boundary, ball visual executes smooth alpha dissolution over $0.25\,\text{s}$ ($4.0 \cdot \Delta t$).
- **Camera Trauma Shake**: High-frequency Perlin noise shake with amplitude $0.45\,\text{m}$ lasting $0.30\,\text{s}$.
- **UI Transition**: Game Over card fades smoothly via `CanvasGroup` over $0.18\,\text{s}$.

---

## 3. Peg Visual Hierarchy & Depth Roles
To maximize readability during fast-paced play, pegs dynamically update their visual presentation based on their relationship to the player:

| Role | Target Alpha | Accent Ring | Behavior / Visual Emphasis |
| :--- | :---: | :---: | :--- |
| **Current Pivot** | $100\%$ | Active Solid | Brightest entity on screen; anchor of current rotation. |
| **Next Target** | $100\%$ | Pulsing ($1.0 \text{--} 1.25\times$) | Neon ring actively pulses at $5\,\text{Hz}$ to draw player focus. |
| **Previous (Passed)** | $38\%$ | Dimmed / Hidden | Non-distracting, visually recedes into the background. |
| **Future (Ahead)** | $70\%$ | Standard Accent | Readable for trajectory anticipation. |

---

## 4. 5-Stage Difficulty Visual Themes
The orbital perimeter ring and environment accents adapt dynamically across difficulty stages:

| Stage | Score Range | Theme Name | Ring Hex Color | Orbit Speed | Motion Type |
| :---: | :---: | :--- | :---: | :---: | :--- |
| **1** | $0\text{--}10$ | Cyber Cyan | `#00F5FF` | $180^\circ/\text{s}$ | Static |
| **2** | $11\text{--}25$ | Electric Blue | `#1E90FF` | $210^\circ/\text{s}$ | Static, reduced radius |
| **3** | $26\text{--}50$ | Neon Violet | `#9933FF` | $240^\circ/\text{s}$ | Smooth lateral oscillation |
| **4** | $51\text{--}100$ | Vivid Magenta | `#FF007F` | $280^\circ/\text{s}$ | Fast lateral oscillation |
| **5** | $101+$ | Solar Gold | `#FFD700` | $320^\circ/\text{s}$ | High-speed chaotic drift |

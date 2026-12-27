using UnityEngine;
using UnityEngine.UI;

namespace GlowOrbit.UI
{
    /// <summary>
    /// Centralized design tokens and programmatic styling utilities for the Glow Orbit Cyber-Neon UI design system.
    /// Matches the Figma design specification and tokens.
    /// </summary>
    public static class GlowOrbitUIDesignTokens
    {
        // --- Color Palette Tokens ---
        public static readonly Color VoidBackground   = new Color(0.031f, 0.043f, 0.078f, 1.0f); // #080B14
        public static readonly Color SurfaceDark       = new Color(0.055f, 0.075f, 0.133f, 0.95f); // #0E1322
        public static readonly Color SurfaceRaised     = new Color(0.086f, 0.106f, 0.180f, 0.90f); // #161B2E
        public static readonly Color SurfaceBorder     = new Color(0.149f, 0.200f, 0.322f, 0.50f); // #263352

        public static readonly Color PrimaryCyan       = new Color(0.000f, 0.961f, 1.000f, 1.0f); // #00F5FF
        public static readonly Color CyanGlow          = new Color(0.000f, 0.961f, 1.000f, 0.35f);
        public static readonly Color NeonViolet        = new Color(0.600f, 0.200f, 1.000f, 1.0f); // #9933FF
        public static readonly Color VioletGlow        = new Color(0.600f, 0.200f, 1.000f, 0.35f);
        public static readonly Color CurrencyGold      = new Color(1.000f, 0.843f, 0.000f, 1.0f); // #FFD700
        public static readonly Color GoldGlow          = new Color(1.000f, 0.843f, 0.000f, 0.35f);
        public static readonly Color SuccessEmerald    = new Color(0.000f, 1.000f, 0.533f, 1.0f); // #00FF88
        public static readonly Color DangerCrimson     = new Color(1.000f, 0.000f, 0.333f, 1.0f); // #FF0055

        public static readonly Color TextHigh          = new Color(0.941f, 0.957f, 1.000f, 0.98f); // #F0F4FF
        public static readonly Color TextMuted         = new Color(0.557f, 0.608f, 0.710f, 0.85f); // #8E9BB5

        // --- Procedural Sprite Generation for Crisp Neon & Casual UI Elements ---
        private static Sprite _roundedBoxSprite;
        private static Sprite _circleSprite;
        private static Sprite _candyPillSprite;

        public static Sprite GetRoundedBoxSprite()
        {
            if (_roundedBoxSprite == null)
            {
                _roundedBoxSprite = CreateRoundedRectSprite(64, 64, 18, Color.white);
                _roundedBoxSprite.name = "Procedural_RoundedBox";
            }
            return _roundedBoxSprite;
        }

        public static Sprite GetCircleSprite()
        {
            if (_circleSprite == null)
            {
                _circleSprite = CreateCircleSprite(64, Color.white);
                _circleSprite.name = "Procedural_Circle";
            }
            return _circleSprite;
        }

        public static Sprite GetCandyPillSprite()
        {
            if (_candyPillSprite == null)
            {
                _candyPillSprite = CreateCandyPillSprite(96, 48, 24);
                _candyPillSprite.name = "Procedural_CandyPill";
            }
            return _candyPillSprite;
        }

        /// <summary>
        /// Returns true if the sprite was generated programmatically by the UI styling system.
        /// </summary>
        public static bool IsProceduralSprite(Sprite sprite)
        {
            if (sprite == null) return false;
            return sprite == _roundedBoxSprite ||
                   sprite == _circleSprite ||
                   sprite == _candyPillSprite ||
                   sprite.name == "Procedural_CandyPill" ||
                   sprite.name == "Procedural_RoundedBox" ||
                   sprite.name == "Procedural_Circle" ||
                   string.IsNullOrEmpty(sprite.name);
        }

        /// <summary>
        /// Returns true if the Image has an explicit user-assigned custom sprite from the Unity project.
        /// </summary>
        public static bool HasCustomSprite(Image img)
        {
            if (img == null || img.sprite == null) return false;
            return !IsProceduralSprite(img.sprite);
        }

        private static Sprite CreateCandyPillSprite(int width, int height, int radius)
        {
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            Color clear = new Color(0, 0, 0, 0);

            for (int y = 0; y < height; y++)
            {
                float normY = (float)y / (height - 1);
                for (int x = 0; x < width; x++)
                {
                    float dx = 0;
                    float dy = 0;
                    bool inCorner = false;

                    if (x < radius && y < radius) { dx = radius - x; dy = radius - y; inCorner = true; }
                    else if (x >= width - radius && y < radius) { dx = x - (width - radius - 1); dy = radius - y; inCorner = true; }
                    else if (x < radius && y >= height - radius) { dx = radius - x; dy = y - (height - radius - 1); inCorner = true; }
                    else if (x >= width - radius && y >= height - radius) { dx = x - (width - radius - 1); dy = y - (height - radius - 1); inCorner = true; }

                    float alpha = 1.0f;
                    if (inCorner)
                    {
                        float dist = Mathf.Sqrt(dx * dx + dy * dy);
                        if (dist > radius)
                        {
                            tex.SetPixel(x, y, clear);
                            continue;
                        }
                        alpha = Mathf.Clamp01(radius - dist + 0.5f);
                    }

                    // 3D Candy Bevel + Specular Highlight gradient:
                    // Top ~45% receives a glossy specular sheen; bottom ~20% receives slight bevel shading
                    float brightness = 1.0f;
                    if (normY > 0.55f)
                    {
                        // Upper glossy highlight
                        brightness = Mathf.Lerp(1.06f, 1.25f, (normY - 0.55f) / 0.45f);
                    }
                    else if (normY < 0.20f)
                    {
                        // Bottom bevel shadow
                        brightness = Mathf.Lerp(0.80f, 1.0f, normY / 0.20f);
                    }

                    Color c = new Color(brightness, brightness, brightness, alpha);
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
        }

        private static Sprite CreateRoundedRectSprite(int width, int height, int radius, Color fillColor)
        {
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            Color clear = new Color(0, 0, 0, 0);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // Check 4 corners
                    float dx = 0;
                    float dy = 0;
                    bool inCorner = false;

                    if (x < radius && y < radius) { dx = radius - x; dy = radius - y; inCorner = true; }
                    else if (x >= width - radius && y < radius) { dx = x - (width - radius - 1); dy = radius - y; inCorner = true; }
                    else if (x < radius && y >= height - radius) { dx = radius - x; dy = y - (height - radius - 1); inCorner = true; }
                    else if (x >= width - radius && y >= height - radius) { dx = x - (width - radius - 1); dy = y - (height - radius - 1); inCorner = true; }

                    if (inCorner)
                    {
                        float dist = Mathf.Sqrt(dx * dx + dy * dy);
                        if (dist > radius)
                        {
                            tex.SetPixel(x, y, clear);
                        }
                        else
                        {
                            float alpha = Mathf.Clamp01(radius - dist + 0.5f);
                            tex.SetPixel(x, y, new Color(fillColor.r, fillColor.g, fillColor.b, fillColor.a * alpha));
                        }
                    }
                    else
                    {
                        tex.SetPixel(x, y, fillColor);
                    }
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
        }

        private static Sprite CreateCircleSprite(int size, Color fillColor)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            float radius = (size - 1) * 0.5f;
            Vector2 center = new Vector2(radius, radius);
            Color clear = new Color(0, 0, 0, 0);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    if (dist > radius)
                    {
                        tex.SetPixel(x, y, clear);
                    }
                    else
                    {
                        float alpha = Mathf.Clamp01(radius - dist + 0.5f);
                        tex.SetPixel(x, y, new Color(fillColor.r, fillColor.g, fillColor.b, fillColor.a * alpha));
                    }
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        /// <summary>
        /// Applies consistent cyber button transition colors to a UnityEngine.UI.Button.
        /// </summary>
        public static void StyleButton(Button button, Color baseColor, Color pressedColor, Color highlightColor)
        {
            if (button == null) return;
            button.transition = Selectable.Transition.ColorTint;
            ColorBlock cb = button.colors;
            cb.normalColor = baseColor;
            cb.highlightedColor = highlightColor;
            cb.pressedColor = pressedColor;
            cb.selectedColor = highlightColor;
            cb.disabledColor = new Color(baseColor.r * 0.4f, baseColor.g * 0.4f, baseColor.b * 0.4f, 0.4f);
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            button.colors = cb;
        }

        /// <summary>
        /// Styles a Button as a tactile 3D candy-pill with high-contrast arcade colors and glossy highlights.
        /// Preserves custom sprites and artwork if manually assigned in the Inspector.
        /// </summary>
        public static void StyleCandyPillButton(Button button, Color baseColor)
        {
            if (button == null) return;
            Image img = button.GetComponent<Image>();
            bool hasCustom = HasCustomSprite(img);

            if (img != null && !hasCustom)
            {
                img.sprite = GetCandyPillSprite();
                img.type = Image.Type.Sliced;
                img.color = Color.white;
            }

            if (hasCustom)
            {
                // Preserve custom sprite colors, only apply subtle click feedback
                StyleButton(button, Color.white, new Color(0.85f, 0.85f, 0.85f, 1f), new Color(1.08f, 1.08f, 1.08f, 1f));
            }
            else
            {
                Color pressed = new Color(baseColor.r * 0.82f, baseColor.g * 0.82f, baseColor.b * 0.82f, 1f);
                Color highlight = new Color(Mathf.Min(1f, baseColor.r * 1.15f), Mathf.Min(1f, baseColor.g * 1.15f), Mathf.Min(1f, baseColor.b * 1.15f), 1f);
                StyleButton(button, baseColor, pressed, highlight);
            }
        }

        /// <summary>
        /// Styles an Image as a glassmorphic dark surface with a subtle colored neon border.
        /// Preserves custom sprites if manually assigned in the Inspector.
        /// </summary>
        public static void StyleSurfaceCard(Image img, Color borderColor)
        {
            if (img == null) return;
            if (!HasCustomSprite(img))
            {
                img.sprite = GetRoundedBoxSprite();
                img.type = Image.Type.Sliced;
                img.color = SurfaceDark;

                // Add or configure outline component for neon border
                Outline outline = img.GetComponent<Outline>();
                if (outline == null) outline = img.gameObject.AddComponent<Outline>();
                outline.effectColor = borderColor;
                outline.effectDistance = new Vector2(1.5f, -1.5f);
            }
        }
    }
}

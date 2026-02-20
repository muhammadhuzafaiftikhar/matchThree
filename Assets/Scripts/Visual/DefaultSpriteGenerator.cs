using UnityEngine;

namespace Match3.Visual
{
    public static class DefaultSpriteGenerator
    {
        private const int TextureSize = 128;
        private const int Padding = 8;

        public static Sprite GenerateCircleSprite(Color32 color)
        {
            var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            float center = TextureSize / 2f;
            float radius = center - Padding;

            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    if (dist < radius - 1f)
                    {
                        // Inner gradient for 3D effect
                        float normalizedDist = dist / radius;
                        float brightness = 1f - normalizedDist * 0.3f;
                        // Add highlight in upper-left
                        float highlightX = (x - center * 0.7f) / radius;
                        float highlightY = (y - center * 1.3f) / radius;
                        float highlight = Mathf.Max(0, 1f - (highlightX * highlightX + highlightY * highlightY) * 2f) * 0.3f;

                        Color c = new Color(
                            Mathf.Clamp01(color.r / 255f * brightness + highlight),
                            Mathf.Clamp01(color.g / 255f * brightness + highlight),
                            Mathf.Clamp01(color.b / 255f * brightness + highlight),
                            1f
                        );
                        texture.SetPixel(x, y, c);
                    }
                    else if (dist < radius)
                    {
                        float alpha = radius - dist;
                        Color c = new Color(color.r / 255f, color.g / 255f, color.b / 255f, alpha);
                        texture.SetPixel(x, y, c);
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, TextureSize, TextureSize),
                new Vector2(0.5f, 0.5f), TextureSize);
        }

        public static Sprite GenerateStripedSprite(Color32 color, bool horizontal)
        {
            var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            float center = TextureSize / 2f;
            float radius = center - Padding;

            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    if (dist < radius - 1f)
                    {
                        int stripeCoord = horizontal ? y : x;
                        bool isStripe = (stripeCoord / 8) % 2 == 0;
                        float brightness = isStripe ? 1.2f : 0.7f;

                        Color c = new Color(
                            Mathf.Clamp01(color.r / 255f * brightness),
                            Mathf.Clamp01(color.g / 255f * brightness),
                            Mathf.Clamp01(color.b / 255f * brightness),
                            1f
                        );
                        texture.SetPixel(x, y, c);
                    }
                    else if (dist < radius)
                    {
                        float alpha = radius - dist;
                        texture.SetPixel(x, y, new Color(color.r / 255f, color.g / 255f, color.b / 255f, alpha));
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, TextureSize, TextureSize),
                new Vector2(0.5f, 0.5f), TextureSize);
        }

        public static Sprite GenerateWrappedSprite(Color32 color)
        {
            var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            float center = TextureSize / 2f;
            float radius = center - Padding;

            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    if (dist < radius - 1f)
                    {
                        float innerRadius = radius * 0.6f;
                        bool isInner = dist < innerRadius;
                        float brightness = isInner ? 1.3f : 0.8f;

                        // Add cross pattern
                        bool onCross = Mathf.Abs(x - center) < 6 || Mathf.Abs(y - center) < 6;
                        if (onCross && !isInner) brightness = 1.1f;

                        Color c = new Color(
                            Mathf.Clamp01(color.r / 255f * brightness),
                            Mathf.Clamp01(color.g / 255f * brightness),
                            Mathf.Clamp01(color.b / 255f * brightness),
                            1f
                        );
                        texture.SetPixel(x, y, c);
                    }
                    else if (dist < radius)
                    {
                        float alpha = radius - dist;
                        texture.SetPixel(x, y, new Color(color.r / 255f, color.g / 255f, color.b / 255f, alpha));
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, TextureSize, TextureSize),
                new Vector2(0.5f, 0.5f), TextureSize);
        }

        public static Sprite GenerateColorBombSprite()
        {
            var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            float center = TextureSize / 2f;
            float radius = center - Padding;
            Color32[] rainbowColors = {
                new Color32(255, 0, 0, 255),
                new Color32(255, 165, 0, 255),
                new Color32(255, 255, 0, 255),
                new Color32(0, 255, 0, 255),
                new Color32(0, 0, 255, 255),
                new Color32(128, 0, 128, 255)
            };

            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    if (dist < radius - 1f)
                    {
                        float angle = Mathf.Atan2(y - center, x - center) * Mathf.Rad2Deg + 180f;
                        int colorIndex = Mathf.FloorToInt(angle / 60f) % rainbowColors.Length;
                        Color32 c = rainbowColors[colorIndex];

                        // Darken toward center for depth
                        float normalizedDist = dist / radius;
                        float brightness = 0.5f + normalizedDist * 0.5f;

                        texture.SetPixel(x, y, new Color(
                            c.r / 255f * brightness,
                            c.g / 255f * brightness,
                            c.b / 255f * brightness,
                            1f
                        ));
                    }
                    else if (dist < radius)
                    {
                        float alpha = radius - dist;
                        texture.SetPixel(x, y, new Color(0.2f, 0.2f, 0.2f, alpha));
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, TextureSize, TextureSize),
                new Vector2(0.5f, 0.5f), TextureSize);
        }

        public static Sprite GenerateSquareSprite(Color32 color)
        {
            var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    texture.SetPixel(x, y, new Color(color.r / 255f, color.g / 255f, color.b / 255f, 1f));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, TextureSize, TextureSize),
                new Vector2(0.5f, 0.5f), TextureSize);
        }
    }
}

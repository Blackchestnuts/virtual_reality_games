/// <summary>
/// 像素精灵自动生成器
/// 在编辑器中自动生成测试用的像素风精灵素材
/// 用于快速原型开发，无需等待美术素材
/// </summary>

using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace PixelAdventure.Editor
{
    public class PixelSpriteGenerator
    {
#if UNITY_EDITOR
        [MenuItem("Tools/Pixel Adventure/Generate Test Sprites")]
        public static void GenerateTestSprites()
        {
            string savePath = "Assets/Sprites/Generated/";
            if (!System.IO.Directory.Exists(savePath))
            {
                System.IO.Directory.CreateDirectory(savePath);
            }

            // 生成玩家待机精灵 (32x32)
            GeneratePlayerIdle(savePath);

            // 生成玩家跑动精灵 (32x32, 4帧)
            GeneratePlayerRun(savePath);

            // 生成地面瓦片 (16x16)
            GenerateGroundTile(savePath);

            // 生成金币精灵 (16x16)
            GenerateCoinSprite(savePath);

            // 生成检查点精灵 (16x32)
            GenerateCheckpointSprite(savePath);

            AssetDatabase.Refresh();
            Debug.Log("[PixelSpriteGenerator] 测试精灵已生成到: " + savePath);
        }

        private static void GeneratePlayerIdle(string savePath)
        {
            Texture2D texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            // 填充透明
            Color[] pixels = new Color[32 * 32];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

            // 绘制简单的像素角色 (森林暖阳配色)
            // 头部 - 暖棕 #C4A882
            Color headColor = HexToColor("C4A882");
            // 身体 - 绿色 #6B8F4A
            Color bodyColor = HexToColor("6B8F4A");
            // 腿部 - 深棕 #5C3D2E
            Color legColor = HexToColor("5C3D2E");
            // 眼睛 - 黑色
            Color eyeColor = Color.black;
            // 头发 - 深棕 #3D2B1F
            Color hairColor = HexToColor("3D2B1F");

            // 头发 (行 6-8)
            FillRect(pixels, 32, 13, 6, 6, 3, hairColor);
            FillRect(pixels, 32, 13, 7, 6, 3, hairColor);
            FillRect(pixels, 32, 12, 8, 8, 1, hairColor);

            // 头部 (行 9-13)
            FillRect(pixels, 32, 13, 9, 6, 5, headColor);
            FillRect(pixels, 32, 12, 9, 8, 1, headColor);
            FillRect(pixels, 32, 12, 13, 8, 1, headColor);

            // 眼睛
            SetPixel(pixels, 32, 14, 11, eyeColor);
            SetPixel(pixels, 32, 17, 11, eyeColor);

            // 身体 (行 14-20)
            FillRect(pixels, 32, 13, 14, 6, 5, bodyColor);
            FillRect(pixels, 32, 12, 14, 8, 1, bodyColor);
            FillRect(pixels, 32, 12, 15, 2, 2, bodyColor);
            FillRect(pixels, 32, 18, 15, 2, 2, bodyColor);
            FillRect(pixels, 32, 13, 19, 6, 2, bodyColor);

            // 腿部 (行 21-25)
            FillRect(pixels, 32, 13, 21, 3, 4, legColor);
            FillRect(pixels, 32, 17, 21, 3, 4, legColor);

            // 鞋子 (行 25-27)
            Color shoeColor = HexToColor("2D1B2E");
            FillRect(pixels, 32, 12, 25, 4, 2, shoeColor);
            FillRect(pixels, 32, 16, 25, 4, 2, shoeColor);

            texture.SetPixels(pixels);
            texture.Apply();

            SaveTexture(texture, savePath + "Player_Idle.png");
        }

        private static void GeneratePlayerRun(string savePath)
        {
            // 生成4帧跑动动画
            for (int frame = 0; frame < 4; frame++)
            {
                Texture2D texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
                texture.filterMode = FilterMode.Point;

                Color[] pixels = new Color[32 * 32];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

                Color headColor = HexToColor("C4A882");
                Color bodyColor = HexToColor("6B8F4A");
                Color legColor = HexToColor("5C3D2E");
                Color eyeColor = Color.black;
                Color hairColor = HexToColor("3D2B1F");
                Color shoeColor = HexToColor("2D1B2E");

                // 头部和身体与待机相同
                FillRect(pixels, 32, 13, 6, 6, 3, hairColor);
                FillRect(pixels, 32, 13, 7, 6, 3, hairColor);
                FillRect(pixels, 32, 13, 9, 6, 5, headColor);
                FillRect(pixels, 32, 12, 9, 8, 1, headColor);
                SetPixel(pixels, 32, 14, 11, eyeColor);
                SetPixel(pixels, 32, 17, 11, eyeColor);
                FillRect(pixels, 32, 13, 14, 6, 5, bodyColor);
                FillRect(pixels, 32, 12, 14, 8, 1, bodyColor);

                // 腿部 - 根据帧数偏移
                int legOffset1 = Mathf.RoundToInt(Mathf.Sin(frame * Mathf.PI / 2f) * 3f);
                int legOffset2 = Mathf.RoundToInt(Mathf.Sin((frame + 2) * Mathf.PI / 2f) * 3f);

                FillRect(pixels, 32, 13 + legOffset1, 21, 3, 4, legColor);
                FillRect(pixels, 32, 17 + legOffset2, 21, 3, 4, legColor);
                FillRect(pixels, 32, 12 + legOffset1, 25, 4, 2, shoeColor);
                FillRect(pixels, 32, 16 + legOffset2, 25, 4, 2, shoeColor);

                texture.SetPixels(pixels);
                texture.Apply();

                SaveTexture(texture, savePath + $"Player_Run_{frame}.png");
            }
        }

        private static void GenerateGroundTile(string savePath)
        {
            Texture2D texture = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[16 * 16];

            // 草地顶部 - 鲜绿 #5B8C3E
            Color grassTop = HexToColor("5B8C3E");
            // 泥土 - 深棕 #6B4226
            Color dirt = HexToColor("6B4226");
            // 泥土深色 #4A2E1B
            Color dirtDark = HexToColor("4A2E1B");

            // 顶部2行草地
            FillRect(pixels, 16, 0, 0, 16, 2, grassTop);

            // 中间泥土
            FillRect(pixels, 16, 0, 2, 16, 14, dirt);

            // 添加一些随机深色像素增加质感
            System.Random rng = new System.Random(42);
            for (int i = 0; i < 8; i++)
            {
                int x = rng.Next(0, 16);
                int y = rng.Next(3, 16);
                pixels[y * 16 + x] = dirtDark;
            }

            texture.SetPixels(pixels);
            texture.Apply();

            SaveTexture(texture, savePath + "GroundTile.png");
        }

        private static void GenerateCoinSprite(string savePath)
        {
            Texture2D texture = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[16 * 16];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

            // 金币 - 亮金 #F5D442
            Color gold = HexToColor("F5D442");
            // 金币边框 - 深金 #C4A020
            Color goldDark = HexToColor("C4A020");
            // 金币高光 - 白金 #FFF4A3
            Color goldLight = HexToColor("FFF4A3");

            // 圆形金币
            FillRect(pixels, 16, 5, 5, 6, 6, gold);
            FillRect(pixels, 16, 4, 6, 8, 4, gold);
            FillRect(pixels, 16, 5, 10, 6, 1, gold);

            // 边框
            for (int x = 4; x <= 11; x++) { SetPixel(pixels, 16, x, 5, goldDark); SetPixel(pixels, 16, x, 10, goldDark); }
            for (int y = 5; y <= 10; y++) { SetPixel(pixels, 16, 4, y, goldDark); SetPixel(pixels, 16, 11, y, goldDark); }

            // 高光
            SetPixel(pixels, 16, 6, 6, goldLight);
            SetPixel(pixels, 16, 7, 6, goldLight);

            texture.SetPixels(pixels);
            texture.Apply();

            SaveTexture(texture, savePath + "Coin.png");
        }

        private static void GenerateCheckpointSprite(string savePath)
        {
            Texture2D texture = new Texture2D(16, 32, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[16 * 32];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

            // 旗杆 - 灰色 #8B8B8B
            Color poleColor = HexToColor("8B8B8B");
            // 旗帜 - 红色 #E84040
            Color flagColor = HexToColor("E84040");
            // 旗帜深色 #B83030
            Color flagDark = HexToColor("B83030");

            // 旗杆
            FillRect(pixels, 16, 7, 4, 2, 24, poleColor);

            // 旗帜
            FillRect(pixels, 16, 9, 4, 6, 6, flagColor);
            FillRect(pixels, 16, 9, 10, 6, 1, flagDark);

            // 底座
            Color baseColor = HexToColor("6B6B6B");
            FillRect(pixels, 16, 5, 28, 6, 2, baseColor);

            texture.SetPixels(pixels);
            texture.Apply();

            SaveTexture(texture, savePath + "Checkpoint.png");
        }

        #region 辅助方法

        private static void FillRect(Color[] pixels, int width, int x, int y, int rectW, int rectH, Color color)
        {
            for (int dy = 0; dy < rectH; dy++)
            {
                for (int dx = 0; dx < rectW; dx++)
                {
                    int px = x + dx;
                    int py = y + dy;
                    if (px >= 0 && px < width && py >= 0 && py < pixels.Length / width)
                    {
                        pixels[py * width + px] = color;
                    }
                }
            }
        }

        private static void SetPixel(Color[] pixels, int width, int x, int y, Color color)
        {
            if (x >= 0 && x < width && y >= 0 && y < pixels.Length / width)
            {
                pixels[y * width + x] = color;
            }
        }

        private static Color HexToColor(string hex)
        {
            byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
            byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
            byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
            return new Color32(r, g, b, 255);
        }

        private static void SaveTexture(Texture2D texture, string path)
        {
            byte[] pngData = texture.EncodeToPNG();
            System.IO.File.WriteAllBytes(path, pngData);
        }

        #endregion
    }
#endif
}

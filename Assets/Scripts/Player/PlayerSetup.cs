/// <summary>
/// 玩家预制体配置器
/// 自动配置玩家游戏对象所需的所有组件
/// 在编辑器中右键 > Pixel Adventure > Setup Player 即可使用
/// </summary>

using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace PixelAdventure.Player
{
    public class PlayerSetup : MonoBehaviour
    {
#if UNITY_EDITOR
        [MenuItem("Tools/Pixel Adventure/Setup Player")]
        public static void SetupPlayerGameObject()
        {
            GameObject player = Selection.activeGameObject;
            if (player == null)
            {
                player = new GameObject("Player");
                Undo.RegisterCreatedObjectUndo(player, "Create Player");
            }

            // 添加必要组件
            if (player.GetComponent<Rigidbody2D>() == null)
            {
                Rigidbody2D rb = Undo.AddComponent<Rigidbody2D>(player);
                rb.gravityScale = 3f;
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                rb.interpolation = RigidbodyInterpolation2D.Interpolate;
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                rb.mass = 1f;
            }

            if (player.GetComponent<BoxCollider2D>() == null)
            {
                BoxCollider2D collider = Undo.AddComponent<BoxCollider2D>(player);
                collider.size = new Vector2(0.8f, 1.5f); // 适合32x32精灵的碰撞体
                collider.offset = new Vector2(0f, 0.75f);
            }

            if (player.GetComponent<PlayerController>() == null)
            {
                Undo.AddComponent<PlayerController>(player);
            }

            if (player.GetComponent<PlayerAnimationController>() == null)
            {
                Undo.AddComponent<PlayerAnimationController>(player);
            }

            if (player.GetComponent<PlayerInputHandler>() == null)
            {
                Undo.AddComponent<PlayerInputHandler>(player);
            }

            if (player.GetComponent<SpriteRenderer>() == null)
            {
                Undo.AddComponent<SpriteRenderer>(player);
            }

            if (player.GetComponent<Animator>() == null)
            {
                Undo.AddComponent<Animator>(player);
            }

            // 设置标签
            Undo.RecordObject(player, "Set Player Tag");
            player.tag = "Player";

            // 设置层级
            Undo.RecordObject(player, "Set Player Layer");
            player.layer = 9; // Player层

            Selection.activeGameObject = player;
            Debug.Log("[PlayerSetup] 玩家对象已配置完成！");
        }

        [MenuItem("Tools/Pixel Adventure/Setup Level")]
        public static void SetupLevel()
        {
            GameObject level = new GameObject("Level");
            Undo.RegisterCreatedObjectUndo(level, "Create Level");

            // 创建地面
            GameObject ground = new GameObject("Ground");
            Undo.RegisterCreatedObjectUndo(ground, "Create Ground");
            ground.transform.SetParent(level.transform);
            ground.layer = 8; // Ground层

            BoxCollider2D groundCollider = Undo.AddComponent<BoxCollider2D>(ground);
            groundCollider.size = new Vector2(40f, 1f);
            groundCollider.offset = new Vector2(0f, -0.5f);

            SpriteRenderer groundRenderer = Undo.AddComponent<SpriteRenderer>(ground);
            groundRenderer.sortingLayerName = "Platform";

            // 创建摄像机
            GameObject cameraObj = new GameObject("Main Camera");
            Undo.RegisterCreatedObjectUndo(cameraObj, "Create Camera");
            cameraObj.transform.SetParent(level.transform);

            UnityEngine.Camera cam = Undo.AddComponent<UnityEngine.Camera>(cameraObj);
            cam.orthographic = true;
            cam.orthographicSize = 5.625f; // 180px / (2 * 16 PPU)
            cam.backgroundColor = new Color(0.176f, 0.106f, 0.180f); // #2D1B2E

            PixelPerfectCamera pixelCam = Undo.AddComponent<PixelPerfectCamera>(cameraObj);
            cameraObj.tag = "MainCamera";

            // 创建GameManager
            GameObject gameManager = new GameObject("GameManager");
            Undo.RegisterCreatedObjectUndo(gameManager, "Create GameManager");
            Undo.AddComponent<GameManager>(gameManager);

            // 创建PixelPerfectSettings
            GameObject settings = new GameObject("PixelPerfectSettings");
            Undo.RegisterCreatedObjectUndo(settings, "Create Settings");
            settings.transform.SetParent(level.transform);
            Undo.AddComponent<Core.PixelPerfectSettings>(settings);

            Selection.activeGameObject = level;
            Debug.Log("[LevelSetup] 关卡基础结构已创建！");
        }
#endif
    }
}

using UnityEngine;
using UnityEngine.UI;
using Mirror;

/// <summary>
/// 简单的世界空间血条显示脚本：
/// 1. 将该脚本挂到玩家身上的血条 Canvas（或血条根物体）上
/// 2. 在 Inspector 里拖一个 Image（填充模式为 Fill）到 healthFill 字段
/// 3. 在 playerController 字段拖入同一玩家的 PlayerController 脚本
/// </summary>
// public class PlayerHealthBar : NetworkBehaviour
// {
//     public PlayerController playerController;
//     public Image healthFill;

//     void LateUpdate()
//     {
//         if (playerController == null || healthFill == null)
//             return;

//         if (playerController.maxHealth <= 0)
//             return;

//         float fill = (float)playerController.health / playerController.maxHealth;
//         healthFill.fillAmount = fill;
//     }
// }


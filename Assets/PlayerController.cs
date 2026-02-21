using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class PlayerController : NetworkBehaviour
{
    float moveX;
    float moveZ;

    void OnGUI()  // 每帧绘制 UI
    {
        // 根据 netId 错开显示位置，避免重叠
        float yPos = 10 + (netId * 25);  // netId=1 在 y=35，netId=2 在 y=60
    
        GUI.Label(new Rect(Screen.width - 400, yPos, 400, 20), 
            $"玩家 {netId}，isLocalPlayer={isLocalPlayer}， isOwned={isOwned}, moveX={moveX:F3}");
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        // 获取输入（不要在这里乘 Time.deltaTime，因为后面要传给服务器）
        float inputX = Input.GetAxis("Horizontal");
        float inputZ = Input.GetAxis("Vertical");

        // 只在有输入时调用 [Command]，减少网络流量
        if (inputX != 0 || inputZ != 0)
        {
            // 把输入和当前帧的 deltaTime 传给服务器
            CmdMove(inputX * 5f, inputZ * 5f, Time.deltaTime);
        }

        // 更新 UI 显示的值（只是为了显示，不用于移动）
        moveX = inputX;
        moveZ = inputZ;
    }

    [Command]
    void CmdMove(float speedX, float speedZ, float deltaTime)
    {
        // 这段代码在服务器上执行
        // 服务器移动物体，然后 Network Transform 会自动同步给所有客户端
        transform.Translate(speedX * deltaTime, 0, speedZ * deltaTime);
    }
}
using UnityEngine;
using Mirror;

// 该脚本需要network Transform搭配
public class PlayerInput : NetworkBehaviour
{
    float moveX, moveZ;

    void OnGUI()
    {
        float yPos = 10 + (netId * 25);
        GUI.Label(new Rect(Screen.width - 400, yPos, 400, 20),
            $"玩家 {netId}，local={isLocalPlayer}，moveX={moveX:F3}，moveZ={moveZ:F3}");
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        float inputX = Input.GetAxis("Horizontal");
        float inputZ = Input.GetAxis("Vertical");

        moveX = inputX;
        moveZ = inputZ;

        // 有输入时，告诉服务器我要移动
        if (inputX != 0 || inputZ != 0)
        {
            CmdMove(inputX, inputZ);
        }
    }

    [Command]
    void CmdMove(float x, float z)
    {
        // 服务器上移动（但 Network Transform 会自动处理位置同步）
        // 这里只需要移动，不需要再发 Rpc
        Debug.Log($"服务器移动玩家 {netId}，输入=({x}, {z})");
        Vector3 move = new Vector3(x, 0, z) * 5f * Time.deltaTime;
        transform.Translate(move, Space.World);
    }
}
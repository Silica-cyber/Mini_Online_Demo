using UnityEngine;
using Mirror;

public class PlayerController : NetworkBehaviour
{
    float moveX, moveZ;

    [SyncVar] private Vector3 serverPosition;  // 服务器上的权威位置

    void OnGUI()
    {
        float yPos = 10 + (netId * 25);
        GUI.Label(new Rect(Screen.width - 450, yPos, 450, 20),
            $"玩家 {netId}，local={isLocalPlayer}，moveX={moveX:F3}，moveZ={moveZ:F3}");
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        float inputX = Input.GetAxis("Horizontal");
        float inputZ = Input.GetAxis("Vertical");

        moveX = inputX;
        moveZ = inputZ;

        // ✅ 只发输入，不移动
        CmdSendInput(inputX, inputZ);
    }

    [Command]
    void CmdSendInput(float x, float z)
    {
        // 服务器上移动
        Vector3 move = new Vector3(x, 0, z) * 5f * Time.deltaTime;
        transform.Translate(move, Space.World);

        // 更新权威位置（自动同步给所有客户端）
        serverPosition = transform.position;
    }

    void LateUpdate()
    {
        // ✅ 所有客户端（包括自己）都用 serverPosition 来显示
        if (serverPosition != Vector3.zero)
        {
            // 如果是本地玩家，可以稍微预测（可选）
            if (isLocalPlayer)
            {
                // 如果想更跟手，可以加一点预测，但为了绝对一致，直接设位置也行
                // transform.position = serverPosition;  // 绝对一致
                
                // 或者平滑跟随（推荐）
                transform.position = Vector3.Lerp(transform.position, serverPosition, Time.deltaTime * 10f);
            }
            else
            {
                // 其他玩家平滑跟随
                transform.position = Vector3.Lerp(transform.position, serverPosition, Time.deltaTime * 10f);
            }
        }
    }
}
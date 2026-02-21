using UnityEngine;
using Mirror;
using System.Collections;

public class PlayerController : NetworkBehaviour
{
    float moveX, moveZ;
    float smoothTime = 0.01f;
    float lastInputTime;

    void OnGUI()
    {
        float yPos = 10 + (netId * 25);
        GUI.Label(new Rect(Screen.width - 400, yPos, 400, 20),
            $"玩家 {netId}，local={isLocalPlayer}，moveX={moveX:F3}");
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        float inputX = Input.GetAxis("Horizontal");
        float inputZ = Input.GetAxis("Vertical");

        moveX = inputX;
        moveZ = inputZ;

        Vector3 moveThisFrame = new Vector3(inputX, 0, inputZ) * 5f * Time.deltaTime;

        // 客户端直接移动
        transform.Translate(moveThisFrame, Space.World);

        // 每 0.05 秒告诉服务器我移动了多少
        if (Time.time - lastInputTime > 0.02f)
        {
            lastInputTime = Time.time;
            CmdSendMove(moveThisFrame, transform.position);
        }
    }

    [Command]
    void CmdSendMove(Vector3 moveThisFrame, Vector3 clientPos)
    {
        transform.Translate(moveThisFrame, Space.World);

        if (Vector3.Distance(transform.position, clientPos) > 2f)
            Debug.LogWarning($"玩家 {netId} 可能作弊");

        RpcSetPosition(transform.position);
    }

    [ClientRpc]
    void RpcSetPosition(Vector3 pos)
    {
        // ✅ 只对其他玩家生效，本地玩家不管
        if (!isLocalPlayer)
        {
            StopCoroutine(nameof(SmoothMove));
            StartCoroutine(SmoothMove(pos));
        }
    }

    IEnumerator SmoothMove(Vector3 targetPos)
    {
        Vector3 start = transform.position;
        float elapsed = 0f;
        while (elapsed < smoothTime)
        {
            transform.position = Vector3.Lerp(start, targetPos, elapsed / smoothTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPos;
    }

    // ✅ LateUpdate 可以整个删掉，或者留空
}
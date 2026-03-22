using UnityEngine;
using Mirror;

public class PlayerController : NetworkBehaviour
{
    [Header("移动设置")]
    public float moveSpeed = 5f;
    
    [Header("网络同步")]
    [SyncVar]
    public bool useSmoothing = false;
    public float sendThreshold = 0.05f;
    public float sendInterval = 0.2f;  // 配合 Send Rate = 5
    
    [Header("延迟模拟")]
    public float artificialLatency = 0f;
    
    [Header("平滑设置")]
    public float interpolationDuration = 0.2f;  // 固定插值时间 = 发送间隔
    
    private Vector3 lastSentPos;
    private float lastSendTime;
    
    // 远程玩家平滑相关
    private Vector3 smoothStartPos;
    private Vector3 smoothTargetPos;
    private float smoothStartTime;
    private bool isSmoothing = false;
    private float lastReceiveTime;
    
    void Update()
    {
        if (isLocalPlayer)
        {
            // 移动
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");
            
            if (x != 0 || z != 0)
            {
                Vector3 move = new Vector3(x, 0, z) * moveSpeed * Time.deltaTime;
                transform.Translate(move, Space.World);
            }
            
            // 发送位置
            if (Time.time - lastSendTime >= sendInterval &&
                Vector3.Distance(transform.position, lastSentPos) > sendThreshold)
            {
                lastSentPos = transform.position;
                lastSendTime = Time.time;
                CmdUpdatePosition(transform.position);
            }
            
            // 控制
            if (Input.GetKeyDown(KeyCode.F4))
                CmdToggleSmoothing(!useSmoothing);
            
            if (Input.GetKeyDown(KeyCode.F2))
            {
                artificialLatency = Mathf.Min(artificialLatency + 0.1f, 1.0f);
                Debug.Log($"延迟: {artificialLatency:F1}秒");
            }
            
            if (Input.GetKeyDown(KeyCode.F3))
            {
                artificialLatency = Mathf.Max(artificialLatency - 0.1f, 0f);
                Debug.Log($"延迟: {artificialLatency:F1}秒");
            }
        }
    }
    
    [Command]
    void CmdToggleSmoothing(bool enabled)
    {
        useSmoothing = enabled;
        Debug.Log($"平滑模式: {(enabled ? "开启" : "关闭")}");
    }
    
    [Command]
    void CmdUpdatePosition(Vector3 pos)
    {
        if (artificialLatency > 0)
            StartCoroutine(DelayedRpc(pos, artificialLatency));
        else
            RpcUpdatePosition(pos);
    }
    
    System.Collections.IEnumerator DelayedRpc(Vector3 pos, float delay)
    {
        yield return new WaitForSeconds(delay);
        RpcUpdatePosition(pos);
    }
    
    [ClientRpc]
    void RpcUpdatePosition(Vector3 pos)
    {
        if (isLocalPlayer) return;
        
        if (useSmoothing)
        {
            // 关键：固定时间插值，从当前位置开始
            smoothStartPos = transform.position;
            smoothTargetPos = pos;
            smoothStartTime = Time.time;
            isSmoothing = true;
            
            Debug.Log($"开始平滑: 从 {smoothStartPos} 到 {smoothTargetPos}, 时间: {interpolationDuration}秒");
        }
        else
        {
            float jumpDistance = Vector3.Distance(transform.position, pos);
            Debug.Log($"【跳变】距离: {jumpDistance:F2}米, 间隔: {Time.time - lastReceiveTime:F2}秒");
            transform.position = pos;
        }
        
        lastReceiveTime = Time.time;
    }
    
    void LateUpdate()
    {
        if (!isLocalPlayer && useSmoothing && isSmoothing)
        {
            float elapsed = Time.time - smoothStartTime;
            float t = Mathf.Clamp01(elapsed / interpolationDuration);
            
            // 线性插值，匀速移动
            transform.position = Vector3.Lerp(smoothStartPos, smoothTargetPos, t);
            
            // 插值完成后停止
            if (t >= 1f)
            {
                transform.position = smoothTargetPos;
                isSmoothing = false;
                Debug.Log("平滑完成");
            }
        }
    }
    
    void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 14;
        style.normal.textColor = Color.white;
        
        if (isLocalPlayer)
        {
            float yPos = 10;
            GUI.Label(new Rect(10, yPos, 300, 25), "=== 本地玩家 ===", style);
            yPos += 25;
            GUI.Label(new Rect(10, yPos, 300, 25), $"位置: {transform.position.ToString("F2")}", style);
            yPos += 25;
            GUI.Label(new Rect(10, yPos, 300, 25), $"模式: {(useSmoothing ? "平滑" : "跳变")}", style);
            yPos += 25;
            GUI.Label(new Rect(10, yPos, 300, 25), $"延迟: {artificialLatency:F1}秒", style);
            yPos += 25;
            GUI.Label(new Rect(10, yPos, 300, 25), $"发送间隔: {sendInterval * 1000:F0}ms", style);
            
            style.alignment = TextAnchor.UpperRight;
            float rightX = Screen.width - 10;
            float bottomY = Screen.height - 100;
            GUI.Label(new Rect(rightX - 300, bottomY, 300, 25), "F4: 切换模式", style);
            GUI.Label(new Rect(rightX - 300, bottomY + 25, 300, 25), "F2/F3: 增减延迟", style);
        }
        else
        {
            float yPos = 10;
            GUI.Label(new Rect(10, yPos, 300, 25), "=== 远程玩家 ===", style);
            yPos += 25;
            GUI.Label(new Rect(10, yPos, 300, 25), $"模式: {(useSmoothing ? "平滑中" : "跳变")}", style);
            if (isSmoothing)
            {
                float progress = (Time.time - smoothStartTime) / interpolationDuration;
                GUI.Label(new Rect(10, yPos + 25, 300, 25), $"进度: {progress * 100:F0}%", style);
            }
        }
    }
}
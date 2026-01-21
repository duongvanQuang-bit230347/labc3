using UnityEngine;

public class LifecycleDebugger : MonoBehaviour {
    void Awake() => Debug.Log("<color=cyan>Awake</color>: Khởi tạo đầu tiên.");
    void OnEnable() => Debug.Log("<color=green>OnEnable</color>: Được kích hoạt.");
    void Start() => Debug.Log("<color=yellow>Start</color>: Chạy trước frame đầu tiên.");
    void Update() => Debug.Log("<color=blue>Update</color>: Chạy mỗi frame.");
    void FixedUpdate() => Debug.Log("<color=purple>FixedUpdate</color>: Chạy theo chu kỳ vật lý.");
    void LateUpdate() => Debug.Log("<color=red>LateUpdate</color>: Chạy sau Update.");
    void OnDisable() => Debug.Log("<color=orange>OnDisable</color>: Bị vô hiệu hóa.");
    void OnDestroy() => Debug.Log("<color=red>OnDestroy</color>: Bị xóa.");
}
using Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;

// Cinemachine FreeLook chỉ nhận chuột khi đang giữ chuột trái (và cú bấm không bắt đầu trên UI).
public class CameraHoldToRotate : MonoBehaviour
{
    bool dragging;

    void OnEnable() => CinemachineCore.GetInputAxis = GetAxis;
    void OnDisable() => CinemachineCore.GetInputAxis = Input.GetAxis;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            dragging = EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject();
        if (Input.GetMouseButtonUp(0)) dragging = false;
    }

    float GetAxis(string axisName)
    {
        bool isMouse = axisName == "Mouse X" || axisName == "Mouse Y";
        if (isMouse && !dragging) return 0f;
        return Input.GetAxis(axisName);
    }
}

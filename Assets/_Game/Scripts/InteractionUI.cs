using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Một icon (Button) dùng chung, bám theo vật tương tác gần nhất trên màn hình.
public class InteractionUI : MonoBehaviour
{
    public static InteractionUI Instance { get; private set; }

    [SerializeField] Button icon;
    [SerializeField] TMP_Text label;
    [SerializeField] Vector2 screenOffset = new Vector2(0f, 60f);

    Interactable target;
    Camera cam;

    void Awake()
    {
        Instance = this;
        cam = Camera.main;
        icon.onClick.AddListener(() => { if (target) target.Interact(); });
        icon.gameObject.SetActive(false);
    }

    public void Show(Interactable t)
    {
        target = t;
        label.text = t.Label;
        icon.gameObject.SetActive(true);
    }

    public void Hide(Interactable t)
    {
        if (target != t) return;
        target = null;
        icon.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 p = cam.WorldToScreenPoint(target.IconPosition);
        icon.transform.position = (Vector2)p + screenOffset;
        icon.gameObject.SetActive(p.z > 0f); // ẩn khi vật ở sau camera
    }
}

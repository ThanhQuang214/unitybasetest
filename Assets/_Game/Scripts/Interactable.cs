using UnityEngine;
using UnityEngine.Events;

// Vật tương tác được (cửa, nút bấm). Cần 1 Collider "Is Trigger" làm vùng đứng sát.
// Khi Player đứng trong vùng -> hiện icon; click icon -> nhân vật chạy anim Interact rồi gọi onInteract.
[RequireComponent(typeof(Collider))]
public class Interactable : MonoBehaviour
{
    [SerializeField] string label = "Mở";
    [SerializeField] Transform iconAnchor;          // vị trí hiện icon (để trống = chính object này)
    [SerializeField] float actionDelay = 0.35f;     // chờ tay chạm vật (clip Interact x1.5) rồi mới mở
    [SerializeField] bool singleUse = true;
    public UnityEvent onInteract;

    PlayerController player;
    bool used;

    public string Label => label;
    public Vector3 IconPosition => (iconAnchor ? iconAnchor : transform).position;

    void OnTriggerEnter(Collider other)
    {
        if (used || !other.TryGetComponent(out player)) return;
        InteractionUI.Instance.Show(this);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent<PlayerController>(out _)) return;
        player = null;
        InteractionUI.Instance.Hide(this);
    }

    // Gọi khi click icon.
    public void Interact()
    {
        if (used || player == null || !player.CanAct) return;
        used = singleUse;
        if (used) InteractionUI.Instance.Hide(this);
        player.PlayInteract(IconPosition, actionDelay + 0.5f);
        Invoke(nameof(Fire), actionDelay);
    }

    void Fire() => onInteract.Invoke();
}

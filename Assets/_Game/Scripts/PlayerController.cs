using UnityEngine;
using UnityEngine.Events;

// Di chuyển WASD theo hướng camera, nhảy Space, chết khi chạm tag "Trap", thắng khi chạm tag "Finish".
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Move")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float turnSpeed = 720f;
    [SerializeField] float jumpHeight = 2.3f; // đủ leo bậc cao nhất 1.81 ở phòng 2
    [SerializeField] float gravity = -20f;

    [Header("Refs")]
    [SerializeField] Animator animator;
    [SerializeField] Transform cameraTransform;

    [Header("Events")]
    public UnityEvent onDeath;
    public UnityEvent onWin;

    static readonly int SpeedHash = Animator.StringToHash("Speed");
    static readonly int GroundedHash = Animator.StringToHash("Grounded");
    static readonly int JumpHash = Animator.StringToHash("Jump");
    static readonly int InteractHash = Animator.StringToHash("Interact");
    static readonly int DieHash = Animator.StringToHash("Die");

    CharacterController controller;
    float verticalVelocity;
    float lockedUntil; // khoá điều khiển trong lúc chạy anim Interact
    bool dead, won;

    bool Finished => dead || won;
    public bool CanAct => !Finished && Time.time >= lockedUntil && controller.isGrounded;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null) cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        if (won) return;

        bool canControl = !dead && Time.time >= lockedUntil; // chết vẫn rơi theo trọng lực
        bool grounded = controller.isGrounded;
        if (grounded && verticalVelocity < 0f) verticalVelocity = -2f; // giữ dính sàn

        Vector3 move = canControl ? ReadMoveInput() : Vector3.zero;
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        if (canControl && grounded && Input.GetButtonDown("Jump"))
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            animator.SetTrigger(JumpHash);
        }

        verticalVelocity += gravity * Time.deltaTime;
        controller.Move((move * moveSpeed + Vector3.up * verticalVelocity) * Time.deltaTime);

        animator.SetFloat(SpeedHash, move.magnitude, 0.1f, Time.deltaTime);
        animator.SetBool(GroundedHash, controller.isGrounded);
    }

    Vector3 ReadMoveInput()
    {
        Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        Vector3 move = forward * Input.GetAxisRaw("Vertical") + right * Input.GetAxisRaw("Horizontal");
        return Vector3.ClampMagnitude(move, 1f);
    }

    // Gọi từ Interactable: quay mặt về vật, chạy anim Interact và khoá di chuyển một lúc.
    public void PlayInteract(Vector3 lookAt, float duration)
    {
        Vector3 dir = Vector3.ProjectOnPlane(lookAt - transform.position, Vector3.up);
        if (dir.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(dir);
        animator.SetTrigger(InteractHash);
        lockedUntil = Time.time + duration;
    }

    public void Die()
    {
        if (Finished) return;
        dead = true;
        animator.SetFloat(SpeedHash, 0f);
        animator.SetTrigger(DieHash);
        onDeath.Invoke();
    }

    void Win()
    {
        if (Finished) return;
        won = true;
        animator.SetFloat(SpeedHash, 0f);
        onWin.Invoke();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Trap")) Die();
        else if (other.CompareTag("Finish")) Win();
    }
}

using UnityEngine;

public class Playermovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;      // 移動速度
    private Rigidbody2D _rb;
    private Vector2 movement;
    [SerializeField] private Animator Animator;
    private bool isAttacking = false;
    private bool isDodging = false;
    private Vector2 dodgeDirection;  // 🔑 紀錄閃避方向
    [SerializeField] private float dodgeSpeed = 10f; // 閃避速度

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        if (!isAttacking) // ⚡ 攻擊中就忽略輸入
        {
            movement.x = Input.GetAxisRaw("Horizontal");
            movement.y = Input.GetAxisRaw("Vertical");
        }

        RoleFlipFollowHorizontal();
        IsAttack();
        IsDodge();

    }
    void FixedUpdate()
    {
        if (isDodging)
        {
            // 閃避推動（照 dodgeDirection）
            _rb.MovePosition(_rb.position + dodgeDirection * dodgeSpeed * Time.fixedDeltaTime);
        }
        else
        {
            Move();
        }

    }

    void Move()
    {
        // 移動角色
        _rb.MovePosition(_rb.position + movement * moveSpeed * Time.fixedDeltaTime);
        // 設定動畫參數
        if (Animator == null)
        {
            Debug.LogError("Animator is not assigned!");
            return;
        }
        if (movement != Vector2.zero)
        {
            Animator.SetBool("isRunning", true);
        }
        else
        {
            Animator.SetBool("isRunning", false);
        }
    }
    void RoleFlipFollowHorizontal()
    {
        if (isDodging) return;
        Vector3 scale = transform.localScale;
        // 根據方向翻轉角色
        if (movement.x > 0)        // 往右
            scale.x = -1;
        else if (movement.x < 0)   // 往左
            scale.x = 1;
        transform.localScale = scale;
    }

    void IsAttack()
    {
        if (Input.GetMouseButtonDown(0) && !isAttacking)
        {
            isAttacking = true;
            Animator.SetTrigger("isAttack");
            movement = Vector2.zero; // 停止移動
        }
    }
    public void AttackEnd()
    {
        isAttacking = false;
    }

    void IsDodge()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isDodging)
        {
            isDodging = true;
            Animator.SetTrigger("isDodge");

            // 記錄閃避方向
            if (movement != Vector2.zero)
                dodgeDirection = movement.normalized;
            else
                dodgeDirection = transform.localScale.x > 0 ? Vector2.left : Vector2.right;
        }
    }

    public void DodgeEnd()
    {
        isDodging = false;
    }
}


using UnityEngine;

public class PlayerFight : MonoBehaviour
{
    [SerializeField] private BoxCollider2D _collider;  // ✅ 改成可以手動指定
    private void Awake()
    {
        _collider.enabled = false;
    }

    public void EnableHitbox()
    {
        _collider.enabled = true;
    }

    public void DisableHitbox()
    {
        _collider.enabled = false;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("我打到人了");
        }
    }
}

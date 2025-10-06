using UnityEngine;

public class enimyFight : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 偵測是不是玩家的武器或攻擊框
        string tag = "PlayerWeapon";
        if (other.CompareTag(tag))
        {
            Debug.Log("敵人被打到了！");
        }
    }
}

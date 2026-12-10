using UnityEngine;

public class Spear_Delete : MonoBehaviour
{
    public float bottomScreenY = -130f;
    private BossTimer bossTimer;

    private void Start()
    {
        // Find BossTimer script i scene
        bossTimer = FindFirstObjectByType<BossTimer>();
    }

    void Update()
    {
        if (transform.position.y < bottomScreenY)
        {
            Destroy(gameObject);
        }

        // Check bossTimer før den prøver at delete, yk.
        if (bossTimer != null && bossTimer.Boss_Dead)
        {
            Destroy(gameObject);
        }
    }
}
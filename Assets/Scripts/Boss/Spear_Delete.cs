using UnityEngine;
using UnityEngine.Rendering;

public class Spear_Delete : MonoBehaviour
{
    private void Start()
    {
        GetComponent<BossTimer>();
    }
    public float bottomScreenY = -130f;

    void Update()
    {
        if(gameObject.transform.position.y < bottomScreenY)
        {
            Destroy(gameObject);
        }
           

        if (GetComponent<BossTimer>().Boss_Dead == true)
        {
            Destroy(gameObject);
        }
    }
}

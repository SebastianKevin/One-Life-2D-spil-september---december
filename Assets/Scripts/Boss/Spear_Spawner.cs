using System.Collections;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject SpearPrefab;
    [SerializeField]
    int Wanted_Amount = 0;

    [SerializeField]
    float FallDelay = 0f;

    [SerializeField]
    float MinDelay = 0.5f;

    [SerializeField]
    float MaxDelay = 2f;



    private void Start()
    {

    }
     
void Update()
    {
        GameObject[] spears = GameObject.FindGameObjectsWithTag("Spear");

        if (spears.Length <= (Wanted_Amount)*2)
        {
            float randomX = Random.Range(-283f, -235f);
            Vector2 baseSpawnPos = new Vector2(randomX, -95f);

            GameObject newSpear = Instantiate(SpearPrefab, baseSpawnPos, Quaternion.identity);

            StartCoroutine(AddRigidbodyAfterDelay(newSpear));
        }
    }
    IEnumerator AddRigidbodyAfterDelay(GameObject spear)
    {
        // Rolls a unique random delay for each individual spear
        float randomDelay = Random.Range(MinDelay, MaxDelay);
        yield return new WaitForSeconds(randomDelay);

        if (spear != null)
        {
            Rigidbody2D rb = spear.AddComponent<Rigidbody2D>();
            rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        }
    }
}

using UnityEngine;
using TMPro;

public class Spear_Counter : MonoBehaviour
{
    private int spearAmount = 0;
    [SerializeField] private TMP_Text spearCounterText;

    void Update()
    {
        GameObject[] foundSpears = GameObject.FindGameObjectsWithTag("Spear");

        spearAmount = (foundSpears.Length - 1) / 2;

        if (spearCounterText != null)
        {
            spearCounterText.text = "Spears: " + (spearAmount).ToString();
        }
    }
}

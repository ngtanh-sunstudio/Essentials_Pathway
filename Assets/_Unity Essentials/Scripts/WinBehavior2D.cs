using UnityEngine;

public class WinBehavior2D : MonoBehaviour
{
    [SerializeField] private UpdateCollectibleCount collectibleScript;
    [SerializeField] private GameObject winEffect;
    private bool hasWon = false;

    // Update is called once per frame
    void Update()
    {
        if (!hasWon && collectibleScript.GetCollectibleCount() == 0)
        {
            TriggerWin();
            hasWon = true;
        }
    }

    private void TriggerWin()
    {
        Instantiate(winEffect, transform.position, transform.rotation, transform);
        Debug.Log("You win!");
    }
}

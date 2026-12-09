using UnityEngine;

public class WinZoneTrigger : MonoBehaviour
{
    [SerializeField] private GameObject winScreenPanel;
    [SerializeField] private bool pauseGameOnWin = true;

    private bool hasWon = false;

    // Use OnTriggerEnter(Collider other) for 3D games
    private void OnTriggerEnter(Collider other)
    {
        if (!hasWon && other.CompareTag("Player"))
        {
            TriggerWin();
        }
    }

    // Use OnTriggerEnter2D(Collider2D other) for 2D games
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasWon && other.CompareTag("Player"))
        {
            TriggerWin();
        }
    }

    private void TriggerWin()
    {
        hasWon = true;
        Debug.Log("Player reached the win zone!");

        if (winScreenPanel != null)
        {
            winScreenPanel.SetActive(true);
        }

        if (pauseGameOnWin)
        {
            Time.timeScale = 0f;
        }
    }
}
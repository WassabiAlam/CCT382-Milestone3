using UnityEngine;

public class GameLoopManager : MonoBehaviour
{
    public static GameLoopManager Instance { get; private set; }

    public bool HasWon { get; private set; }

    [Header("Win Pop-Up")]
    [SerializeField] private GameObject winPanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        HasWon = false;
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
    }

    public void TriggerWin()
    {
        if (HasWon) return;

        HasWon = true;
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }
}
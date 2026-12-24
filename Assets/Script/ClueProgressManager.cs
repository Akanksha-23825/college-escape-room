using UnityEngine;
using TMPro;

public class ClueProgressManager : MonoBehaviour
{
    public static ClueProgressManager Instance;

    [Header("Settings")]
    public int totalClues = 6;
    private int collectedCount = 0;

    [Header("UI References")]
    public TMP_Text progressText;
    public GameObject goToExitButton;

    [Header("Teleport Target")]
    public Transform player;
    public Transform exitRoomPoint;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (goToExitButton != null) goToExitButton.SetActive(false);
        UpdateHUD();
    }

    // Call this whenever a clue note is opened/collected
    public void CollectClue()
    {
        if (collectedCount < totalClues)
        {
            collectedCount++;
            UpdateHUD();
        }
    }

    private void UpdateHUD()
    {
        if (progressText != null)
            progressText.text = $"Hints Collected: {collectedCount} / {totalClues}";

        if (collectedCount >= totalClues && goToExitButton != null)
        {
            goToExitButton.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // Wired to the "Go to Final Exit" UI Button
    public void TeleportToFinalExit()
    {
        if (player == null || exitRoomPoint == null) return;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        player.position = exitRoomPoint.position;
        player.rotation = exitRoomPoint.rotation;

        if (cc != null) cc.enabled = true;

        if (goToExitButton != null) goToExitButton.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}

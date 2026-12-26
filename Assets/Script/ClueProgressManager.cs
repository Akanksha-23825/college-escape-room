using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ClueProgressManager : MonoBehaviour
{
    public static ClueProgressManager Instance;

    [Header("Settings")]
    public int totalClues = 6;
    private int collectedCount = 0;

    [Header("UI References")]
    public TMP_Text progressText;
    public Slider progressBar;
    public GameObject goToExitButton;

    [Header("Teleport Target")]
    public Transform player;
    public Transform exitRoomPoint;

    void Awake() => Instance = this;

    void Start()
    {
        if (goToExitButton != null) goToExitButton.SetActive(false);
        if (progressBar != null)
        {
            progressBar.minValue = 0;
            progressBar.maxValue = totalClues;
        }
        UpdateHUD();
    }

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
            progressText.text = $"HINTS: {collectedCount} / {totalClues}";

        if (progressBar != null)
            progressBar.value = collectedCount;

        if (collectedCount >= totalClues && goToExitButton != null)
        {
            goToExitButton.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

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

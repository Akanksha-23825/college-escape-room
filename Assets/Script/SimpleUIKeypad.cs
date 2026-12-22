using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class SimpleUIKeypad : MonoBehaviour
{
    [Header("Settings")]
    public string correctCode = "6";
    public KeyCode interactKey = KeyCode.E;

    [Header("UI References")]
    public GameObject keypadPanel;
    public TMP_Text displayText;

    [Header("Door Action")]
    public UnityEvent onUnlock;

    private string currentInput = "";
    private bool playerNearby = false;

    void Start()
    {
        if (keypadPanel != null) keypadPanel.SetActive(false);
        UpdateDisplay();
    }

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(interactKey))
        {
            ToggleKeypad(!keypadPanel.activeSelf);
        }
    }

    public void ToggleKeypad(bool open)
    {
        keypadPanel.SetActive(open);
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
    }

    public void PressDigit(string digit)
    {
        if (currentInput.Length < 6)
        {
            currentInput += digit;
            UpdateDisplay();
        }
    }

    public void ClearInput()
    {
        currentInput = "";
        UpdateDisplay();
    }

    public void SubmitCode()
    {
        if (currentInput == correctCode)
        {
            displayText.text = "GRANTED";
            onUnlock.Invoke();
            Invoke(nameof(CloseAfterSuccess), 0.7f);
        }
        else
        {
            displayText.text = "DENIED";
            currentInput = "";
            Invoke(nameof(UpdateDisplay), 0.8f);
        }
    }

    private void CloseAfterSuccess()
    {
        ToggleKeypad(false);
    }

    private void UpdateDisplay()
    {
        if (displayText != null)
            displayText.text = string.IsNullOrEmpty(currentInput) ? "ENTER CODE" : currentInput;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) playerNearby = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            ToggleKeypad(false);
        }
    }
}

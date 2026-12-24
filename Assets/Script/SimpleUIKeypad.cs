using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class SimpleUIKeypad : MonoBehaviour
{
    [Header("Settings")]
    public string correctCode = "6";
    public KeyCode interactKey = KeyCode.E;
    public Transform player;
    public float interactDistance = 3.5f;

    [Header("UI References")]
    public GameObject keypadPanel;
    public TMP_Text displayText;

    [Header("Door Action")]
    public UnityEvent onUnlock;

    private string currentInput = "";

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (keypadPanel != null) keypadPanel.SetActive(false);
        UpdateDisplay();
    }

    void Update()
    {
        if (player != null && keypadPanel != null)
        {
            float dist = Vector3.Distance(transform.position, player.position);
            if (dist <= interactDistance && Input.GetKeyDown(interactKey))
            {
                ToggleKeypad(!keypadPanel.activeSelf);
            }
            else if (dist > interactDistance && keypadPanel.activeSelf)
            {
                ToggleKeypad(false);
            }
        }

        if (keypadPanel != null && keypadPanel.activeSelf)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Keypad0)) PressDigit("0");
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) PressDigit("1");
            if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) PressDigit("2");
            if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) PressDigit("3");
            if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4)) PressDigit("4");
            if (Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5)) PressDigit("5");
            if (Input.GetKeyDown(KeyCode.Alpha6) || Input.GetKeyDown(KeyCode.Keypad6)) PressDigit("6");
            if (Input.GetKeyDown(KeyCode.Alpha7) || Input.GetKeyDown(KeyCode.Keypad7)) PressDigit("7");
            if (Input.GetKeyDown(KeyCode.Alpha8) || Input.GetKeyDown(KeyCode.Keypad8)) PressDigit("8");
            if (Input.GetKeyDown(KeyCode.Alpha9) || Input.GetKeyDown(KeyCode.Keypad9)) PressDigit("9");

            if (Input.GetKeyDown(KeyCode.Backspace) && currentInput.Length > 0)
            {
                currentInput = currentInput.Substring(0, currentInput.Length - 1);
                UpdateDisplay();
            }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                SubmitCode();
            }
        }
    }

    public void ToggleKeypad(bool open)
    {
        if (keypadPanel == null) return;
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
            if (displayText != null) displayText.text = "GRANTED";
            onUnlock.Invoke();
            Invoke(nameof(CloseAfterSuccess), 0.7f);
        }
        else
        {
            if (displayText != null) displayText.text = "DENIED";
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
}

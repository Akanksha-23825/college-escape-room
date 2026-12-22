using UnityEngine;

public class RoomMapTeleport : MonoBehaviour
{
    [Header("Map UI")]
    public GameObject mapPanel;
    public Transform player;

    [Header("Room Waypoints")]
    public Transform startRoomPoint;
    public Transform bedroomCluePoint;
    public Transform exitRoomPoint;

    void Start()
    {
        if (mapPanel != null) mapPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M) && mapPanel != null)
        {
            bool open = !mapPanel.activeSelf;
            mapPanel.SetActive(open);
            Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = open;
        }
    }

    public void GoToStartRoom() => TeleportTo(startRoomPoint);
    public void GoToBedroomClue() => TeleportTo(bedroomCluePoint);
    public void GoToExitRoom() => TeleportTo(exitRoomPoint);

    private void TeleportTo(Transform target)
    {
        if (player == null || target == null) return;

        // Temporarily disable CharacterController so Unity allows instant position change
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        player.position = target.position;
        player.rotation = target.rotation;

        if (cc != null) cc.enabled = true;

        // Close map and lock mouse back for walking
        mapPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}

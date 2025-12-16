using UnityEngine;
using UnityEngine.UI;

public class PathChoiceTrigger : MonoBehaviour
{
    private Room room;
    private bool isTeamInZone = false;

    public Room Room
    {
        get => room;
        set => room = value;
    }

    public bool IsActive => isTeamInZone;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isTeamInZone = true;
            RefreshButtons();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isTeamInZone = false;
            RefreshButtons();
        }
    }

    public void RefreshButtons()
    {
        if (room == null) return;

        foreach (Room targetRoom in room.ConnectedRoomsAndCorridors.Keys)
        {
            UpdateButton(targetRoom, isTeamInZone, isTeamInZone ? Color.cyan : Color.white);
        }

        foreach (Room targetRoom in room.ConnectedRoomsAndCorridorsReverse.Keys)
        {
            UpdateButton(targetRoom, isTeamInZone, isTeamInZone ? Color.yellow : Color.white);
        }
    }

    private void UpdateButton(Room room, bool interactable, Color color)
    {
        if (room?.MapIcon == null) return;

        Button button = room.MapIcon.GetComponent<Button>();
        if (button != null)
        {
            button.interactable = interactable;
            button.image.color = color;
        }
    }

    public Corridor GetCorridorTo(Room targetRoom, out bool isReverse)
    {
        isReverse = false;

        if (room.ConnectedRoomsAndCorridors.TryGetValue(targetRoom, out Corridor corridor))
        {
            return corridor;
        }

        if (room.ConnectedRoomsAndCorridorsReverse.TryGetValue(targetRoom, out corridor))
        {
            isReverse = true;
            return corridor;
        }

        return null;
    }
}
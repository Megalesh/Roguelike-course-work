using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapUI : MonoBehaviour
{
    [SerializeField] GameObject mapContent;
    [SerializeField] GameObject roomUIPrefab;
    [SerializeField] GameObject horizontalCorridorUIPrefab, verticalCorridorUIPrefab;
    [SerializeField] float distanceBetweenRooms;

    private void Update()
    {
        float wheelScroll = Input.GetAxis("Mouse ScrollWheel");
        if (wheelScroll != 0)
        {
            Vector3 currentScale = mapContent.transform.localScale;

            float delta = wheelScroll * 0.5f;
            float newScaleValue = currentScale.x + delta;

            newScaleValue = Mathf.Clamp(newScaleValue, 0.2f, 3.0f);

            mapContent.transform.localScale = new Vector3(newScaleValue, newScaleValue, 1f);
        }
    }

    public void CreateDungeonMapUI(Dungeon dungeon)
    {
        foreach (var room in dungeon.GetRooms())
        {
            CreateRoomUI(room);
        }

        foreach (var corridor in dungeon.GetCorridors())
        {
            CreateCorridorUI(corridor);
        }
        PathChoiceTrigger[] triggers = FindObjectsOfType<PathChoiceTrigger>();
        foreach (var trigger in triggers)
        {
            trigger.RefreshButtons();
        }
    }

    private void CreateRoomUI(Room room)
    {
        GameObject roomInstance = Instantiate(roomUIPrefab, mapContent.transform);
        var position = new Vector3(
            room.Coords.x / 306f * distanceBetweenRooms,
            room.Coords.y / 60f * distanceBetweenRooms,
            0
        );
        roomInstance.transform.localPosition = position;
        room.MapIcon = roomInstance;

        Button button = roomInstance.GetComponent<Button>();
        button.onClick.AddListener(() => OnMapRoomClicked(room));
        button.interactable = false;
        button.image.color = Color.white;
    }

    private void CreateCorridorUI(Corridor corridor)
    {
        GameObject corridorUIInstance;
        Vector2 centralPos;

        if (corridor.Orientation == CorridorOrientation.Horizontal)
        {
            float xPos = (corridor.Room1.Coords.x + corridor.Room2.Coords.x) / 2f / 306f * distanceBetweenRooms;
            float yPos = corridor.Room1.Coords.y / 60f * distanceBetweenRooms;
            centralPos = new Vector2(xPos, yPos);
            corridorUIInstance = Instantiate(horizontalCorridorUIPrefab, mapContent.transform);
        }
        else
        {
            float xPos = corridor.Room1.Coords.x / 306f * distanceBetweenRooms;
            float yPos = (corridor.Room1.Coords.y + corridor.Room2.Coords.y) / 2f / 60f * distanceBetweenRooms;
            centralPos = new Vector2(xPos, yPos);
            corridorUIInstance = Instantiate(verticalCorridorUIPrefab, mapContent.transform);
        }

        corridorUIInstance.transform.localPosition = centralPos;
    }

    private void OnMapRoomClicked(Room targetRoom)
    {
        PathChoiceTrigger[] triggers = FindObjectsOfType<PathChoiceTrigger>();
        PathChoiceTrigger activeTrigger = null;

        foreach (var trigger in triggers)
        {
            if (trigger.IsActive)
            {
                activeTrigger = trigger;
                break;
            }
        }

        if (activeTrigger == null)
        {
            Debug.LogWarning("Команда не находится ни в одной зоне выбора пути.");
            return;
        }

        Corridor corridor = activeTrigger.GetCorridorTo(targetRoom, out bool isReverse);
        if (corridor == null)
        {
            Debug.LogError($"Нет коридора между {activeTrigger.Room} и {targetRoom}");
            return;
        }

        Transform border = null;
        if (!isReverse)
        {
            corridor.IsTurned = false;
            corridor.CorridorInstance.transform.localScale = Vector3.one;
            border = corridor.CorridorInstance.transform.Find("LevelBorders/LeftBorder");
        }
        else
        {
            corridor.IsTurned = true;
            corridor.CorridorInstance.transform.localScale = new Vector3(-1, 1, 1);
            border = corridor.CorridorInstance.transform.Find("LevelBorders/RightBorder");
        }

        if (border == null)
        {
            Debug.LogError("Border not found in corridor!");
            return;
        }

        Vector3 teleportPos = border.position + Vector3.right * 11f + Vector3.down * 1.7f;

        GameObject team = GameObject.Find("Team");
        if (team != null)
        {
            Vector3 offset = new Vector3(-4.5f, 0f, 0f);
            foreach (Transform player in team.transform)
            {
                player.position = teleportPos + Vector3.down * 2f + offset;
                offset += new Vector3(3f, 0f, 0f);
            }
        }
    }
}
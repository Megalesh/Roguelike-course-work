using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public Dungeon dungeon;
    public ProgressManager progressManager;

    public DungeonSettings settings;
    [SerializeField] GameObject roomPrefab;
    [SerializeField] GameObject corridorPrefab;
    [SerializeField] GameObject travelTriggerPrefab;
    [SerializeField] GameObject pathChoiceTriggerPrefab;

    [Header("Event Generation")]
    [SerializeField][Range(0f, 1f)] float noEventChance;
    [SerializeField][Range(0f, 1f)] float lootEventChance;
    [SerializeField][Range(0f, 1f)] float specialEventChance;
    [SerializeField][Range(0f, 1f)] float trapEventChance;
    [SerializeField][Range(0f, 1f)] float obstacleEventChance;
    [SerializeField][Range(0f, 1f)] float enemyEventChance;

    [Header("Event Generation")]
    [SerializeField] GameObject lootEventPrefab;
    [SerializeField] GameObject trapEventPrefab;
    [SerializeField] GameObject obstacleEventPrefab;
    [SerializeField] GameObject enemyEventPrefab;


    private void Start()
    {
        dungeon = CreateDungeon(settings);
        FindObjectOfType<MapUI>().CreateDungeonMapUI(dungeon);
    }

    public Dungeon CreateDungeon(DungeonSettings settings)
    {
        DungeonStructure structure = new DungeonStructure();
        structure.rooms = CreateRooms();
        structure.roomToConnectedRooms = ConnectRooms(structure.rooms);
        structure.corridors = CreateCorridors(structure.roomToConnectedRooms);

        return new Dungeon(structure);
    }

    private List<Corridor> CreateCorridors(Dictionary<Room, List<Room>> roomToConnectedRooms)
    {
        List<Corridor> corridors = new List<Corridor>();
        HashSet<Room> processedRooms = new HashSet<Room>();

        foreach (var room in roomToConnectedRooms.Keys)
        {
            foreach (var connectedRoom in roomToConnectedRooms[room])
            {
                if (processedRooms.Contains(connectedRoom))
                {
                    if (connectedRoom.ConnectedRoomsAndCorridors.TryGetValue(room, out Corridor reverseCorridor))
                    {
                        room.ConnectedRoomsAndCorridorsReverse.Add(connectedRoom, reverseCorridor);
                    }
                    continue;
                }

                CorridorOrientation orientation = DetermineOrientation(room, connectedRoom);
                Vector3 corridorPosition = CalculateCorridorPosition(room, connectedRoom, orientation);

                GameObject corridorInstanceGO = Instantiate(corridorPrefab, corridorPosition, Quaternion.identity);

                InitializeCorridorEvents(corridorInstanceGO);

                var newCorridor = new Corridor(room, connectedRoom, corridorPrefab)
                {
                    CorridorInstance = corridorInstanceGO,
                    Orientation = orientation
                };

                room.ConnectedRoomsAndCorridors.Add(connectedRoom, newCorridor);
                corridors.Add(newCorridor);

                CreateTravelTriggersForCorridor(newCorridor);
            }
            processedRooms.Add(room);
        }
        return corridors;
    }

    private CorridorOrientation DetermineOrientation(Room roomA, Room roomB)
    {
        if (Mathf.Abs(roomA.Coords.y - roomB.Coords.y) < 0.1f)
            return CorridorOrientation.Horizontal;
        else
            return CorridorOrientation.Vertical;
    }

    private Vector3 CalculateCorridorPosition(Room roomA, Room roomB, CorridorOrientation orientation)
    {
        if (orientation == CorridorOrientation.Horizontal)
        {
            float x = (roomA.Coords.x + roomB.Coords.x) / 2f;
            float y = roomA.Coords.y;
            return new Vector3(x, y, 0);
        }
        else
        {
            float x = roomA.Coords.x;
            float y = (roomA.Coords.y + roomB.Coords.y) / 2f;
            return new Vector3(x, y, 0);
        }
    }

    private void CreateTravelTriggersForCorridor(Corridor corridor)
    {
        GameObject instance = corridor.CorridorInstance;
        if (instance == null) return;

        Transform rightBorderT = instance.transform.Find("LevelBorders/RightBorder");
        if (rightBorderT != null)
        {
            GameObject rightBorder = rightBorderT.gameObject;
            GameObject trigger = Instantiate(travelTriggerPrefab, rightBorder.transform.position + Vector3.left * 7f + Vector3.down * 2.5f, Quaternion.identity);
            var triggerComp = trigger.GetComponent<travelTrigger>();
            triggerComp.IsLeftDirection = false;
            triggerComp.Corridor = corridor;
        }

        Transform leftBorderT = instance.transform.Find("LevelBorders/LeftBorder");
        if (leftBorderT != null)
        {
            GameObject leftBorder = leftBorderT.gameObject;
            GameObject trigger = Instantiate(travelTriggerPrefab, leftBorder.transform.position + Vector3.right * 7f + Vector3.down * 2.5f, Quaternion.identity);
            var triggerComp = trigger.GetComponent<travelTrigger>();
            triggerComp.IsLeftDirection = true;
            triggerComp.Corridor = corridor;
        }
    }

    private void InitializeCorridorEvents(GameObject corridorInstance)
    {
        EventPoint[] points = corridorInstance.GetComponentsInChildren<EventPoint>();
        foreach (var eventPoint in points)
        {
            InitializeEventPoint(eventPoint);
        }
    }

    private void InitializeEventPoint(EventPoint eventPoint)
    {
        float sumEventChance = noEventChance + lootEventChance + enemyEventChance + 
                               trapEventChance + obstacleEventChance;
        float randomNumber = Random.Range(0, sumEventChance);
        if (randomNumber < lootEventChance) eventPoint.InitializeLootEvent(lootEventPrefab);
        else if (randomNumber < lootEventChance + enemyEventChance) eventPoint.InitializeEnemyEvent(enemyEventPrefab);
        else if (randomNumber < lootEventChance + enemyEventChance + obstacleEventChance) eventPoint.InitializeObstacleEvent(obstacleEventPrefab);
        else if (randomNumber < lootEventChance + enemyEventChance +
            obstacleEventChance + trapEventChance) eventPoint.InitializeTrapEvent(trapEventPrefab);
        else eventPoint.InitializeNoEvent();
    }

    private Dictionary<Room, List<Room>> ConnectRooms(List<Room> rooms)
    {
        Dictionary<Room, List<Room>> roomToConnectedRooms = new Dictionary<Room, List<Room>>();

        for (int i = 0; i < rooms.Count; i++)
        {
            List<Room> connectedRooms = new List<Room>();
            for (int j = 0; j < rooms.Count; j++)
            {
                float xDistance = Mathf.Abs(rooms[i].Coords.x - rooms[j].Coords.x);
                float yDistance = Mathf.Abs(rooms[i].Coords.y - rooms[j].Coords.y);
                if (xDistance + yDistance == 306 || xDistance + yDistance == 60)
                {
                    connectedRooms.Add(rooms[j]);
                }
            }
            roomToConnectedRooms[rooms[i]] = connectedRooms;
        }
        return roomToConnectedRooms;
    }

    private List<Room> CreateRooms()
    {
        List<Room> rooms = new List<Room>();
        Vector3 nextCoords = Vector3.zero;
        int roomsToCreate = Random.Range(settings.minNumberOfRooms, settings.maxNumberOfRooms);
        List<Vector3> usedCoords = new List<Vector3>();

        while (roomsToCreate > 0)
        {
            if (rooms.Count > 0) nextCoords = GetNextCoords(nextCoords);
            if (usedCoords.Contains(nextCoords)) continue;
            GameObject roomInstance = Instantiate(roomPrefab, nextCoords, Quaternion.identity);
            Room room = new Room(rooms.Count + 1, nextCoords, roomInstance);
            
            GameObject rightBorder = roomInstance.transform.Find("LevelBorders/RightBorder").gameObject;
            GameObject rightPathChoiceTrigger = Instantiate(pathChoiceTriggerPrefab, rightBorder.transform.position + new Vector3(-7, 0, 0), Quaternion.identity);
            rightPathChoiceTrigger.GetComponent<PathChoiceTrigger>().Room = room;

            GameObject leftBorder = roomInstance.transform.Find("LevelBorders/LeftBorder").gameObject;
            GameObject leftPathChoiceTrigger = Instantiate(pathChoiceTriggerPrefab, leftBorder.transform.position + new Vector3(7, 0, 0), Quaternion.identity);
            leftPathChoiceTrigger.GetComponent<PathChoiceTrigger>().Room = room;
            rooms.Add(room);
            usedCoords.Add(nextCoords);
            roomsToCreate--;
        }
        return rooms;
    }

    private Vector3 GetNextCoords(Vector3 nextCoords)
    {
        float randomNumber = Random.Range(0, 1f);
        if (randomNumber < 0.25f) return new Vector3(nextCoords.x - 306, nextCoords.y);
        if (randomNumber < 0.5f) return new Vector3(nextCoords.x + 306, nextCoords.y);
        if (randomNumber < 0.75f) return new Vector3(nextCoords.x, nextCoords.y - 60);
        return new Vector3(nextCoords.x, nextCoords.y + 60);
    }
}

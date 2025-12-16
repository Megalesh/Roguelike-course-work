using System.Collections.Generic;
using UnityEngine;

public class Room
{
    private int roomId;
    private Vector3 coords;
    private GameObject roomInstance;
    private GameObject mapIcon;
    public bool isVisited = false;

    private Dictionary<Room, Corridor> connectedRoomsAndCorridors = new Dictionary<Room, Corridor>();
    private Dictionary<Room, Corridor> connectedRoomsAndCorridorsReverse = new Dictionary<Room, Corridor>();

    public Room(int id, Vector3 roomCoords, GameObject instance)
    {
        roomId = id;
        coords = roomCoords;
        roomInstance = instance;
    }

    public Vector3 Coords { get => coords; }
    public GameObject RoomInstance { get => roomInstance; }
    public GameObject MapIcon { get => mapIcon; set => mapIcon = value; }

    public Dictionary<Room, Corridor> ConnectedRoomsAndCorridors
    {
        get
        {
            if (connectedRoomsAndCorridors == null)
            {
                connectedRoomsAndCorridors = new Dictionary<Room, Corridor>();
            }
            return connectedRoomsAndCorridors;
        }
        set => connectedRoomsAndCorridors = value ?? new Dictionary<Room, Corridor>();
    }

    public Dictionary<Room, Corridor> ConnectedRoomsAndCorridorsReverse
    {
        get
        {
            if (connectedRoomsAndCorridorsReverse == null)
            {
                connectedRoomsAndCorridorsReverse = new Dictionary<Room, Corridor>();
            }
            return connectedRoomsAndCorridorsReverse;
        }
        set => connectedRoomsAndCorridorsReverse = value ?? new Dictionary<Room, Corridor>();
    }
}
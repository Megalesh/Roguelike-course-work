using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Corridor 
{
    private Room room1;
    private Room room2;
    private CorridorOrientation orientation;
    private GameObject corridorInstance;
    private bool isTurned = false;

    public Corridor(Room room1, Room room2, GameObject instance)
    {
        this.room1 = room1;
        this.room2 = room2;

        if (room1.Coords.x != room2.Coords.x)
            orientation = CorridorOrientation.Horizontal;
        else orientation = CorridorOrientation.Vertical;

        corridorInstance = instance;
    }

    public Room Room1 { get => room1; }
    public Room Room2 { get => room2; }
    public CorridorOrientation Orientation { get => orientation; set => orientation = value; }
    public GameObject CorridorInstance { get => corridorInstance; set => corridorInstance = value; }
    public bool IsTurned { get => isTurned; set => isTurned = value; }
}

public enum CorridorOrientation
{
    Vertical,
    Horizontal
}

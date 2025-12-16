using UnityEngine;
using UnityEngine.UI;

public class travelTrigger : MonoBehaviour
{
    private Corridor corridor;
    [SerializeField] private bool isLeftDirection;
    private GameObject team;
    private bool isTeamInZone = false;

    public bool IsLeftDirection
    {
        get => isLeftDirection;
        set => isLeftDirection = value;
    }

    public Corridor Corridor
    {
        get => corridor;
        set => corridor = value;
    }

    private void Start()
    {
        team = GameObject.Find("Team");
    }

    private void Update()
    {
        if (isTeamInZone)
        {
            Transform border = null;
            Vector3 offsetDirection = Vector3.zero;
            Room targetRoom = null;

            if (!isLeftDirection)
            {
                corridor.Room2.MapIcon.GetComponent<Button>().image.color = Color.cyan;
                border = corridor.Room2.RoomInstance.transform.Find("LevelBorders/LeftBorder");
                targetRoom = corridor.Room2;
            }
            else
            {
                corridor.Room1.MapIcon.GetComponent<Button>().image.color = Color.yellow;
                border = corridor.Room1.RoomInstance.transform.Find("LevelBorders/LeftBorder");
                targetRoom = corridor.Room1;
            }

            Vector3 teleportPos = border.position + Vector3.right * 10f + Vector3.down * 1.7f;
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (team != null)
                {
                    Vector3 offset = new Vector3(-4.5f, 0f, 0f);
                    foreach (Transform player in team.transform)
                    {
                        player.position = teleportPos + offset;
                        offset+= new Vector3(3f, 0f, 0f);
                    }
                    if (!targetRoom.isVisited)
                    {
                        targetRoom.isVisited = true;
                        ProgressManager progressManager = FindObjectOfType<ProgressManager>();
                        progressManager.visitedRoomsCount++;
                        progressManager.CheckScoutingGoal();
                        Debug.Log($"Visited rooms: {progressManager.visitedRoomsCount}");
                    }
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isTeamInZone = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isTeamInZone = false;
        }
    }
}
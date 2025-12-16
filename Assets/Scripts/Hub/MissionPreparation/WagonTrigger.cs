using UnityEngine;
using UnityEngine.EventSystems;

public class WagonTrigger : MonoBehaviour
{
    private void OnMouseDown() 
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        OpenMissionSelection();
    }

    private void OpenMissionSelection()
    {
        MissionSelectionUI.Instance?.OpenSelection();
    }
}
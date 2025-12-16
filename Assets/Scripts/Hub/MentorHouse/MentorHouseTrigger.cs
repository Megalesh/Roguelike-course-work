using UnityEngine;
using UnityEngine.EventSystems;

public class MentorHouseTrigger : MonoBehaviour
{
    void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        OpenMentorWindow();
    }

    private void OpenMentorWindow()
    {
        MentorManager.Instance.OpenMentorWindow();
    }
}
using UnityEngine;
using UnityEngine.EventSystems;

public class TavernTrigger : MonoBehaviour
{
    void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        OpenTavernWindow();
    }

    private void OpenTavernWindow()
    {
        if (TavernUI.Instance != null && TavernUI.Instance.tavernWindow != null)
        {
            TavernUI.Instance.tavernWindow.SetActive(true);
        }
    }
}
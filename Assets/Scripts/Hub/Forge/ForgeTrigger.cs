using UnityEngine;
using UnityEngine.EventSystems;

public class BlacksmithTrigger : MonoBehaviour
{
    void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        OpenBlacksmithWindow();
    }

    private void OpenBlacksmithWindow()
    {
        ForgeManager.Instance.OpenForgeWindow();
    }
}
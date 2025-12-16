using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserGuideButton : MonoBehaviour
{
    public GameObject userGuidePanel;
    public void OnUserGuideButtonClicked()
    {
        userGuidePanel.SetActive(true);
    }
}

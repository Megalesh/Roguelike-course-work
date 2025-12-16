using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class UserGuidePanel : MonoBehaviour
{
    public GameObject contentPanel;
    public List<Sprite> guideImages;
    public GameObject userGuidePanel;

    private Image content;
    private int imageCount = 0;

    private void Start()
    {
        content = contentPanel.GetComponent<Image>();
        content.sprite = guideImages[0];
        userGuidePanel.SetActive(false);
    }

    public void OnNextButtonClicked()
    {
        if (imageCount < guideImages.Count - 1)
        {
            imageCount++;
            content.sprite = guideImages[imageCount];
        }
    }

    public void OnPreviousButtonClicked()
    {
        if (imageCount > 0)
        {
            imageCount--;
            content.sprite = guideImages[imageCount];
        }
    }

    public void OnCloseButtonClicked()
    {
        this.gameObject.SetActive(false);
    }
}

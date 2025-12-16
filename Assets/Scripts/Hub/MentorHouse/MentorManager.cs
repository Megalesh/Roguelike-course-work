using UnityEngine;
using Ares; 

public class MentorManager : MonoBehaviour
{
    public static MentorManager Instance { get; private set; }

    [Header("UI")]
    public GameObject mentorWindow; 

    [Header("Currently Mentoring")]
    public HiredHeroData currentMentorHero; 

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OpenMentorWindow()
    {
        if (mentorWindow != null)
        {
            mentorWindow.SetActive(true);
            UpdateMentorUI();
        }
    }

    public void CloseMentorWindow()
    {
        if (mentorWindow != null)
        {
            mentorWindow.SetActive(false);
        }
    }
    public void SetHeroForMentor(HiredHeroData hero)
    {
        if (mentorWindow.activeInHierarchy)
        {
            currentMentorHero = hero;
            UpdateMentorUI();
        }
    }

    private void UpdateMentorUI()
    {
        MentorUI.Instance?.UpdateMentorDisplay(currentMentorHero);
    }
}
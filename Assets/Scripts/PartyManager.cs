using UnityEngine;
using System;
using System.Collections.Generic;
using Ares;

public class PartyManager : MonoBehaviour
{
    public static PartyManager Instance { get; private set; }

    [SerializeField] private List<Actor> partyMembers;
    public Actor ActiveCharacter { get; private set; }

    public event Action<Actor> OnActiveCharacterChanged;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        LoadParty();
        if (partyMembers.Count > 0)
            SetActiveCharacter(partyMembers[0]);
    }

    private void LoadParty()
    {
        GameObject team = GameObject.Find("Team");
        if (team == null) return;

        for (int i = 0; i < team.transform.childCount; i++)
        {
            Actor actor = team.transform.GetChild(i).GetComponent<Actor>();
            if (actor != null)
                partyMembers.Add(actor);
        }
    }

    public void SetActiveCharacter(Actor newActiveCharacter)
    {
        if (newActiveCharacter == null || !partyMembers.Contains(newActiveCharacter))
            return;

        ActiveCharacter = newActiveCharacter;

        OnActiveCharacterChanged?.Invoke(ActiveCharacter);
    }

    public List<Actor> GetActors()
    {
        return partyMembers;
    }
}
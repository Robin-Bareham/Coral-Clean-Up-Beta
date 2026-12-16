using System.Collections.Generic;
using UnityEngine;

public class CoralManager : MonoBehaviour
{
    public static CoralManager CoralMang;
    private static int idCounter = 0; // zero is the fail value, but we count up before sending info so it should be fine.
    private List<CoralInteractableV2> registeredCorals = new List<CoralInteractableV2>();
    public static int GetNextID()
    { 
        idCounter++;
        return idCounter;
    } 

    private void Awake()
    {
        CoralMang = this;
    }

    public void RegisterCoral(CoralInteractableV2 coral)
    {
        if (!registeredCorals.Contains(coral))
        {
            registeredCorals.Add(coral);
        }
    }

    public void NotifyNewDay()
    {
        foreach (var coral in registeredCorals)
        {
            coral.OnNextDay();
        }

        //Debug.Log("CoralManager notified all registered corals of a new day.");
    }
}
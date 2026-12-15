using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using static CoralInteractable;

public class FishSpawner : MonoBehaviour
{
    [Header("Fish List")]
    public List<SpawnItem> spawnList = new List<SpawnItem>();


    [SerializeField]
    private areaState currentAreaState = areaState.unset;
    public enum areaState
    {
        not_spawning,
        spawning,
        unset
    }

    public areaState getAreaState() { return currentAreaState; }
    public void setAreaState(areaState state) { currentAreaState = state; }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        // Handle the "Unset" logic during initialization
        if (currentAreaState == areaState.unset)
        {
            currentAreaState = areaState.not_spawning;
        }
    }
}

[System.Serializable]
public class SpawnItem
{
    public GameObject fishAI;
    public int spawnCount;
}
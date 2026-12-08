using System.Collections.Generic;
using UnityEngine;

public enum SampleStatus 
{ 
    Collected_Dead, 
    Collected_Rejuvenated 
}

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Inventory;
    private Dictionary<string, SampleStatus> coralSamples = new Dictionary<string, SampleStatus>();

    [SerializeField]
    public int maxCoralSamples = 1;

    private void Awake()
    {
        if (Inventory == null)
        {
            Inventory = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public int GetCurrentSampleCount()
    {
        return coralSamples.Count;
    }

    public int GetMaxSampleCount()
    {
        return maxCoralSamples;
    }

    public void AddSample(int id, SampleStatus status)
    {
        coralSamples[id.ToString()] = status;
    }

    public bool HasRejuvenatedSample(int id)
    {
        return coralSamples.ContainsKey(id.ToString()) && coralSamples[id.ToString()] == SampleStatus.Collected_Rejuvenated;
    }

    public void RemoveFragment(int id)
    {
        coralSamples.Remove(id.ToString());
    }

    public void RejuvenateAll()
    {
        List<string> keys = new List<string>(coralSamples.Keys);
        foreach (string key in keys)
        {
            if (coralSamples[key] == SampleStatus.Collected_Dead)
            {
                coralSamples[key] = SampleStatus.Collected_Rejuvenated;
            }
        }
    }
}
using System.Runtime.CompilerServices;
using UnityEngine;

public class CoralInteractableV2 : MonoBehaviour, InteractableInterface
{
    private int coralID = 0;
    bool isCoral = true; // This is essential, should it be? absolutely not, and as soon as I rewrite interact.cs I will remove this.
    public bool fragmentRejuvinated;


    [SerializeField]
    coralState currentCoralState = coralState.unset;
    [SerializeField]
    private int daysToRejuvenate = 1;

    [SerializeField]
    Material deadMaterial;
    [SerializeField]
    Material aliveMaterial;
    [SerializeField]
    Material sampleDeadMaterial;
    [SerializeField]
    Material sampleAliveMaterial;
    [SerializeField]
    Material sampleTakenMaterial;

    [SerializeField]
    GameObject bodyObject;
    [SerializeField]
    GameObject fragmentObject;


    // here is have all the inputs on the editor side, so you put what you want for each different type of coral.

    public enum coralState
    {
        dead,
        dead_sample_removed,
        rejuvenating,
        alive,
        unset
    }
    /* 
    states explained: 
    dead means dead.
    dead_sample_removed means dead, but the player has taken a sample from it.
    rejuvenating means the player has returned a sample to it, and it is in the process of coming back to life.
    alive means the coral is alive and well.
    unset should never happen, if it does then you probably forgot to set it correctly in the prefab.
    */
    void Start()
    {
        if (currentCoralState == coralState.unset)
        {
            Debug.LogError("Coral state is unset for coral ID: " + coralID + ". Please set the initial state in the inspector.");
        }
        if (CoralManager.CoralMang != null)
        {
            CoralManager.CoralMang.RegisterCoral(this);
            //Debug.Log("Coral registered with CoralManager. Current ID: " + coralID);
        }
        if (coralID == 0)
        {
            coralID = CoralManager.GetNextID();
            //Debug.Log("Coral ID was unset, assigned new ID: " + coralID);
        }
        
        PlayerInventory inventory = Object.FindAnyObjectByType<PlayerInventory>();
        updateVisuals();

        // this is jank but kinda works, will redo later when doing saving
    }

    void Awake()
    {
        
        
    }

    public void OnInteract()
    {
        // This is the main bit, when the player interacts with the sample bit of the coral, we go thr every state and check what happens.
        if (currentCoralState == coralState.dead)
        {
            if (PlayerInventory.Inventory != null && PlayerInventory.Inventory.GetCurrentSampleCount() < PlayerInventory.Inventory.GetMaxSampleCount())
            {
                CollectSample();
            }
            else
            {
                Debug.Log("Cannot collect sample. Inventory is full.");
            }

        }
        else if (currentCoralState == coralState.dead_sample_removed)
        {
            if (PlayerInventory.Inventory != null && PlayerInventory.Inventory.HasRejuvenatedSample(coralID))
            {
                Debug.Log("Coral has being rejuvinated!");
                currentCoralState = coralState.rejuvenating;
                PlayerInventory.Inventory.RemoveFragment(coralID);
                updateVisuals();
            }
            else
            {
                Debug.Log("Coral sample has already been removed");

            }
        }
        else if (currentCoralState == coralState.rejuvenating )
        {
            Debug.Log("Coral is currently rejuvenating. Days left: " + daysToRejuvenate);
        }
        else if (currentCoralState == coralState.alive)
        {
            Debug.Log("Coral has already been rejuvinated.");
        }
        else
        {
            Debug.Log("ERROR: Coral in undefined state");
        }
    }
    private void CollectSample()
    {
        currentCoralState = coralState.dead_sample_removed;
        Debug.Log("Collecting sample from coral ID: " + coralID);
        if (PlayerInventory.Inventory != null)
        {
            PlayerInventory.Inventory.AddSample(coralID, SampleStatus.Collected_Dead);
        }
        updateVisuals();
    }

    public void OnNextDay()
    {   
        if (currentCoralState == coralState.rejuvenating)
        {
            if (daysToRejuvenate > 1)
            {
                daysToRejuvenate--;
                Debug.Log("Coral ID: " + coralID + " is rejuvenating. Days left: " + daysToRejuvenate);
            }
            else
            {
                Debug.Log("Coral has been rejuvinated!");
                currentCoralState = coralState.alive;
                updateVisuals();

            }
        }

        //Debug.Log("Coral ID: " + coralID + " is in state: " + currentCoralState);
    }

    private void updateVisuals()
    {
        if (currentCoralState == coralState.dead)
        {
            bodyObject.GetComponent<Renderer>().material = deadMaterial;
            fragmentObject.GetComponent<Renderer>().material = sampleDeadMaterial;
        }
        else if (currentCoralState == coralState.dead_sample_removed)
        {
            bodyObject.GetComponent<Renderer>().material = deadMaterial;
            fragmentObject.GetComponent<Renderer>().material = sampleTakenMaterial;
        }
        else if (currentCoralState == coralState.rejuvenating)
        {
            bodyObject.GetComponent<Renderer>().material = deadMaterial;
            fragmentObject.GetComponent<Renderer>().material = sampleAliveMaterial;
        }
        else if (currentCoralState == coralState.alive)
        {
            bodyObject.GetComponent<Renderer>().material = aliveMaterial;
            fragmentObject.GetComponent<Renderer>().material = sampleAliveMaterial;
        }
    }

    public coralState getCoralState()
    {
        return currentCoralState;
    }
}


    

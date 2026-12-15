using UnityEngine;

public class OxygenColumn : MonoBehaviour
{
    GameManager manager;
    [SerializeField] float oxygen = 30;

    private void Start()
    {
        manager = FindAnyObjectByType<GameManager>();

        if(manager == null )
        {
            Debug.Log("Manager not found");
        }
        else
        {
            Debug.Log(manager.gameObject.name);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
       // Debug.Log("entered");
        if(other.tag == "Player")
        {
            //Debug.Log("Player entered");
            manager.addOxygen(oxygen);
        }
    }
}

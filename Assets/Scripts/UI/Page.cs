using UnityEngine;


public class Page : MonoBehaviour
{
    private GameManager manager;

    private int spotted = 0;
    [Tooltip("Please make sure that there is a threshold for each blocker.")]
    [SerializeField] int[] thresholds = { };
    [Tooltip("Please be sensible with adding blockers.")]
    [SerializeField] GameObject[] blockers = { };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindAnyObjectByType<GameManager>();

        if (blockers.Length != thresholds.Length)
        {
            manager.error("Error 002: Thresholds and blockers are not equal.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void seen()
    {
        spotted++;
    }

    private void OnEnable()
    {
        for (int i = 0; i < thresholds.Length; i++)
        {
            if (spotted >= thresholds[i])
            {
                blockers[i].gameObject.SetActive(false);
            }
        }
    }
}

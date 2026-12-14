using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Oxygen : MonoBehaviour
{
    [SerializeField] GameManager manager;
    [SerializeField] Slider time_slider;
    [SerializeField] GameObject warning_text;

    [SerializeField] GameObject spawn;
    [SerializeField] GameObject player;

    [Tooltip("Entered in seconds")] //creates tooltip for when the variable is hovered over in-editor
    public int time_limit = 300;
    public float remaining_time = 0;
    float remaining_proportion = 1;

    public bool underwater = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        remaining_time = time_limit;
    }

    // Update is called once per frame
    void Update()
    {
        if (underwater)
        {
           setOxygen(remaining_time - Time.deltaTime);

            if (remaining_time <= 0.1 * time_limit)
            {
                Debug.Log(remaining_time);

                //return player to base, end day
                manager.BaseUI.GetComponent<Base>().activateSleep();
                player.transform.position = spawn.transform.position;
                manager.setEnterBase(true);
                warning_text.SetActive(false);
            }
            else if (remaining_time <= 0.3 * time_limit)
            {
                //show low oxygen warning
                warning_text.SetActive(true);
            }
        }
    }

    public void setOxygen(float ox_level)
    {
        remaining_time = ox_level;
        remaining_proportion = remaining_time / time_limit;
        time_slider.value = remaining_proportion;

        if(remaining_time > 0.3 * time_limit)
        {
            warning_text.SetActive(false);
        }
    }

    public void addOxygen(float ox_level)
    {
        if(remaining_time + ox_level > time_limit)
        {
            remaining_time = time_limit;
        }
        else
        {
            remaining_time += ox_level;
        }
        remaining_proportion = remaining_time / time_limit;
        time_slider.value = remaining_proportion;
    }
}

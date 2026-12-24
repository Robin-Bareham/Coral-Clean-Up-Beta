using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Journal : MonoBehaviour
{
    GameManager manager;

    private Dictionary<string, int> fish_tracker = new Dictionary<string, int>
    {
        //Add new fish types here, comma after every entry
        {"Cod", 0},
        {"Salmon", 0}
    };

    [SerializeField] GameObject[] contents_buttons = { };
    [SerializeField] Page[] pages = { };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindAnyObjectByType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    

    public void fishSeen(string fish_index)
    {
        if (fish_tracker.ContainsKey(fish_index))
        {
            //if fish_tracker[i] == 0, the page is locked. If fish_tracker[i] > 0, the page is unlocked. This line increments that value when the fish is photographed.
            fish_tracker[fish_index]++;
            journalUpdate();
        }
        else
        {
            //error: Fish not found
            manager.error("Error 001: Fish type " + fish_index + " not valid");
        }

    }

    void journalUpdate()
    {
       foreach(var pair in fish_tracker)
        {
            if(pair.Value >0)
            {
                //update contents button
                for (int i = 0; i < contents_buttons.Length; i++)
                {
                    if (contents_buttons[i].name == pair.Key)
                    {
                        contents_buttons[i].gameObject.SetActive(true);
                    }
                }
            }

            //Update page tracker
            for(int i = 0; i < pages.Length; i++)
            {
                if (pages[i].name == pair.Key)
                {
                    pages[i].seen();
                }
            }
        }
    }
}

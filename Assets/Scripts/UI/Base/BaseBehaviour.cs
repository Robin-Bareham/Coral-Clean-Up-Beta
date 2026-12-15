using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.IO;


public class Base : MonoBehaviour
{
    [SerializeField]
    private Texture tank_empty_texture;
    [SerializeField]
    private Texture tank_dead_texture;
    [SerializeField]
    private Texture tank_alive_texture;
    [SerializeField] GameManager manager;

    private GameObject sleep_UI;
    private GameObject log_UI;
    private GameObject coral_UI;
    private GameObject buttons_ui;
    private GameObject returnBaseBtn;
    private GameObject no_log_UI;
    private GameObject trash_emptied_txt;
    private GameObject add_coral_sampleBtn;
    private GameObject remove_coral_sampleBtn;

    private bool coral_tank_status = false; //False is empty, true is full (can only hold one coral)
    private int coral_placed_day = 0; //contains the day the coral was placed in the tank, to know when it should grow.
    private string previous_screen = "SleepBTN";


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        //Gets Children
        sleep_UI = this.gameObject.transform.Find("SleepUI").gameObject;
        log_UI = this.gameObject.transform.Find("LogUI").gameObject;
        no_log_UI = this.gameObject.transform.Find("NoLogUI").gameObject;
        coral_UI = this.gameObject.transform.Find("CoralTankUI").gameObject;
        buttons_ui = this.gameObject.transform.Find("Buttons").gameObject;
        returnBaseBtn = this.gameObject.transform.Find("BaseBtn").gameObject;
        trash_emptied_txt = this.gameObject.transform.Find("TrashGone").gameObject;
        add_coral_sampleBtn = this.gameObject.transform.Find("AddCoralSampleBTN").gameObject;
        remove_coral_sampleBtn = this.gameObject.transform.Find("RemoveCoralSampleBTN").gameObject;
        //activateBaseExplore();
        activateOutside();
    }

    // Update is called once per frame
    void Update()
    {
        //Would be used for managing what camera location it's looking at.
        if (manager.getEnterBase())
        {
            Debug.Log("ACTIVATED IN BASE BEHAVIOUR");
            activateBaseExplore();
            manager.setEnterBase(false);
        }
    }

    public void activateSleep() //What will happen when the player goes to sleep
    {
        changeSelectedBtn("return");//Highlight return button
        //Activate relevant UI
        sleep_UI.SetActive(true);
        log_UI.SetActive(false);
        coral_UI.SetActive(false);
        buttons_ui.SetActive(false);
        returnBaseBtn.SetActive(true);
        trash_emptied_txt.SetActive(false);
        add_coral_sampleBtn.SetActive(false);
        remove_coral_sampleBtn.SetActive(false);
        previous_screen = "SleepBTN";
        //Call game manager to set world for the next day
        manager.nextDay();
        
    }
    public void activateLog() //What happens when the player looks at the log book.
    {
        changeSelectedBtn("return"); //Highlight return button
        //Activate relevant UI
        sleep_UI.SetActive(false);
        coral_UI.SetActive(false);
        buttons_ui.SetActive(false);
        returnBaseBtn.SetActive(true);
        trash_emptied_txt.SetActive(false);
        add_coral_sampleBtn.SetActive(false);
        remove_coral_sampleBtn.SetActive(false);
        previous_screen = "LogBTN";

        //THIS WHOLE AREA IS WHERE WE'D NEED TO CALL THE LOG BOOK ACTIVATION,
        //From there a seperate script could hold the log book calling and changing the pages.

        //If a photo has been taken
        if (manager.getPhotoCount() > 0)
        {
            log_UI.GetComponent<RawImage>().texture = loadNewTexture(manager.getLogPath());
            log_UI.SetActive(true); //Page is shown
        }
        else
        {
            no_log_UI.SetActive(true); //Page is blank
        }
        
    }

    public void activateCoral() //What happens when the player looks at the coral tank.
    {
        changeSelectedBtn("return");//Highlight return button
        //Activate relevant UI
        sleep_UI.SetActive(false);
        log_UI.SetActive(false);
        coral_UI.SetActive(true);
        buttons_ui.SetActive(false);
        returnBaseBtn.SetActive(true);
        trash_emptied_txt.SetActive(false);
        add_coral_sampleBtn.SetActive(true);
        remove_coral_sampleBtn.SetActive(true);
        previous_screen = "CoralBTN";

        //If we collected coral and the tank is empty

        
        //If there's something in the tanks
        if (coral_tank_status)
        {
            //If the coral has been in there for over a day, its grown and alive.
            if (manager.getDay() > coral_placed_day)
            {
                //Set some value to make it available to pick up. Would require a choice to appear
                //Going 'Do you want to remove this alive coral?" though that's a later task.
                coral_UI.GetComponent<RawImage>().texture = tank_alive_texture;
            }
            else
            {
                //Still show the dead coral.
                coral_UI.GetComponent<RawImage>().texture = tank_dead_texture;
            }
            //An option to swap coral out if the player is carrying another piece of coral. (Beta addition)
        }
        //If there's nothing growing and the player doesn't have anything to put in there.
        else
        {
            coral_UI.GetComponent<RawImage>().texture = tank_empty_texture;
        }
    }

    public void onPressAddCoralSample() //What happens when the player adds a coral sample to the tank.
    {
        if (!coral_tank_status && PlayerInventory.Inventory.GetCurrentSampleCount() > 0)
        {
            //Place the coral in the tank, get what day it's been planted
            coral_UI.GetComponent<RawImage>().texture = tank_dead_texture;
            coral_placed_day = manager.getDay();
            coral_tank_status = true; //Tank labled as true to avoid multiple placing.
            //Also would need removal of coral from the inventory, that could go here.
        }



        Debug.Log("Add Coral Sample Button Pressed");
    }

    public void onPressRemoveCoralSample() //What happens when the player removes a coral sample from the tank.
    {
        if (coral_tank_status == true && manager.getDay() > coral_placed_day)
        {
            //Remove the coral from the tank, and add it to the player's inventory.
            coral_UI.GetComponent<RawImage>().texture = tank_empty_texture;
            coral_tank_status = false;

            PlayerInventory.Inventory.RejuvenateAll();
            //Also would need to add the coral to the inventory, that could go here.
        }

        Debug.Log("Remove Coral Sample Button Pressed");
    }







    public void activateOutside()
    {
        //What happens when you go back outside of the base
        this.gameObject.SetActive(false); //Hides BaseUI
        //Send camera back to player's camera.
        //Send something to gameManager to allow movement of player character again
        manager.setCanMove(true);
        //
    }

    public void activateBaseExplore()
    {
        //Going to the state of being able to choose what base action you want to do.
        changeSelectedBtn(previous_screen);
        sleep_UI.SetActive(false);
        log_UI.SetActive(false);
        no_log_UI.SetActive(false);
        coral_UI.SetActive(false);
        buttons_ui.SetActive(true);
        returnBaseBtn.SetActive(false);
        manager.setCanMove(false);
        add_coral_sampleBtn.SetActive(false);
        remove_coral_sampleBtn.SetActive(false);
    }

    public void changeSelectedBtn(string name) //Just to ensure the buttons for the Alpha base can be selected properly.
    {
        //TRUE means that we're in the main base selecting our options.
        if (name == "return")
        {
            returnBaseBtn.GetComponent<Button>().Select();
            
        }
        else 
        {
            buttons_ui.transform.Find(name).gameObject.GetComponent<Button>().Select();
        }
    }

    public Texture2D loadNewTexture(string path)
    {
        Texture2D newTex;
        byte[] FileData;
        //If a file exists
        if (File.Exists(path))
        {
            //Load image into a new texture.
            FileData = File.ReadAllBytes(path);
            newTex = new Texture2D(2,2);
            if (newTex.LoadImage(FileData)) 
            {
                return newTex;

            }
        }
        return null;
    }
}

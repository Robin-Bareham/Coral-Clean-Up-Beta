using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System;
using System.IO;
using TMPro;
using FMODUnity;
using UnityEditor;
using Unity.VisualScripting;



// Tutorial for screenshots: https://youtu.be/CM6GLD7VKJw?si=X26JtWQWk5CLUtQY 


public class PhotoCameraBehaviour : MonoBehaviour
{
    [SerializeField] GameManager manager;
    [SerializeField] private InputActionAsset PlayerControls;
    [SerializeField] private GameObject photocamera_ui;
    [SerializeField] private RawImage photo_showing_loc;
    [SerializeField] private PhotoDetector photoDetector;
    


    private GameObject camera_frame;
    private GameObject photo_obj;
    private TextMeshProUGUI fish_found_text;
    private string found_txt = "You took a picture of ";
    private TextMeshProUGUI action_text;

    private InputAction takePhotoAction;
    private InputAction openCameraAction;
    private InputAction discardPhotoAction;
    private InputAction keepPhotoAction;
    private bool photoCameraActive = false;

    //Photo data
    private byte[] photoByteToBeSaved;
    private string photoPathToBeSaved;


    private List<GameObject> UIObjects = new List<GameObject>(); //Which UI got hidden.

    private bool photoJustTaken = false;
    public float photoShownFor = 2.0f; //2 seconds
    private float photoTimer;
    private bool timerActive = false;
    private string current_fish_photo = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    { 
        InputActionMap map = PlayerControls.FindActionMap("Player");
        //Links up action to input actions map
        takePhotoAction = map.FindAction("TakePhoto");
        openCameraAction = map.FindAction("OpenCamera");
        //Just re-using inputs so I don't need to create new ones.
        discardPhotoAction = map.FindAction("Rise"); 
        keepPhotoAction = map.FindAction("Sink");

        //Link gameobjects in photocamera UI
        camera_frame = photocamera_ui.transform.Find("CameraFrame").gameObject;
        photo_obj = photocamera_ui.transform.Find("Picture").gameObject;
    
        fish_found_text = photo_obj.transform.Find("ResultText").gameObject.GetComponent<TextMeshProUGUI>();
        action_text = photo_obj.transform.Find("ActionText").gameObject.GetComponent<TextMeshProUGUI>();

        photo_obj.SetActive(false);
        camera_frame.SetActive(false);
    }

    private void OnEnable()
    {
        takePhotoAction.Enable();
        openCameraAction.Enable();
        discardPhotoAction.Enable();
        keepPhotoAction.Enable();
    }

    private void OnDisable()
    {
        takePhotoAction.Disable();
        openCameraAction.Disable();
        discardPhotoAction.Disable();
        keepPhotoAction.Disable();
    }
    // Update is called once per frame
    void Update()
    {
        //If the photo was just taken, show it for a bit then hide it
        if (photoJustTaken)
        {
            //To stop is continously going after the UI pops up again.
            if (timerActive) { photoTimer -= Time.deltaTime; }
            //If there was a fish in the photo.
            if (current_fish_photo != null)
            {
                //Give it a bit for the photo to be taken without the ui before the UI pops up again.
                if (photoTimer <= (photoShownFor - 0.1f))
                {
                    photo_obj.SetActive(true);
                    timerActive = false;
                }
                if (discardPhotoAction.WasPressedThisFrame())
                {
                    photoJustTaken = false;
                    Debug.Log("PHOTO DISCARDED");
                    //Discarded Audio
                }
                if (keepPhotoAction.WasPressedThisFrame())
                {
                    photoJustTaken = false;
                    //Saves photo to system.
                    System.IO.File.WriteAllBytes(photoPathToBeSaved, photoByteToBeSaved);
                    manager.setPhotoCount(1); // Increase photo count of fish (needs to be added)
                    manager.setLogPath(photoPathToBeSaved); //Temp to just show the latest photo you've made.
                    Debug.Log("Photo Kepts");
                }
                if (!photoJustTaken)
                {
                    photo_obj.SetActive(false);
                    showAllUI();
                    manager.setCanMove(true);
                }
            }
            //If it was a photograph of nothing, just close it after a few seconds.
            else
            {
                //Give it a bit for the photo to be taken without the ui before the UI pops up again.
                if (photoTimer <= (photoShownFor - 0.1f))
                {
                    photo_obj.SetActive(true);
   
                }
                if (photoTimer <= 0.0f) //Once that time's elapsed, show everything again and let the player move
                {
                    photoJustTaken = false;
                    timerActive = false;
                    photo_obj.SetActive(false);
                    showAllUI();
                    manager.setCanMove(true);
                }
            }
            
        }
        else //If not, you can continue taking photos.
        {
            //WasPressedThisFrame does a single activation for triggers. 
            if (takePhotoAction.WasPressedThisFrame() && photoCameraActive)
            {
                TakeAPhoto();
            }
            //Opens Camera (only when it's being held) + the player's in a position to be able to take a photo.
            if ((openCameraAction.WasPressedThisFrame() || openCameraAction.WasReleasedThisFrame()) && manager.getCanMove())
            {
                photoCameraActive = !photoCameraActive;
                //If the camera is active, the text will appear
                camera_frame.SetActive(photoCameraActive);
                if (photoCameraActive) 
                {
                    disableAllUI();
                }
                else
                {
                    showAllUI();
                }
            }
        }
    }

    private void TakeAPhoto()
    {
        //Hides UI
        camera_frame.gameObject.SetActive(false);
        //disableAllUI();

        // detect what the camera is pointing at and log it
        current_fish_photo = photoDetector.IdentifySubject();

        //Takes and displays the photo
        StartCoroutine(TakePhotoAndShow(current_fish_photo)); 
    
        //Plays 'CameraShoot' Event 
        AudioManager.instance.PlayOneShot(FMODEvents.instance.CameraShoot, this.transform.position);

        

        //Sets it to false to avoid multiple pictures at once + camera has been 'put down'
        manager.setCanMove(false); //Stops player from moving
        photoCameraActive = false;
        photoJustTaken = true;
        timerActive = true;
        photoTimer = photoShownFor; //Start timer before photo disappears.
       
    }


    private IEnumerator TakePhotoAndShow(string fishName)
    {
        yield return new WaitForEndOfFrame(); //Waits for all the rendering to be done before taking a photo.

        Texture2D photo = ScreenCapture.CaptureScreenshotAsTexture();
        //Makes a photo around the screenshots
        Texture2D newPhoto = new Texture2D(photo.width, photo.height, TextureFormat.RGB24, false);
        newPhoto.SetPixels(photo.GetPixels());
        newPhoto.Apply();

        //If the photo actually had something in it, Save it.
        if (fishName != null)
        {
            //Saves the photo as a PNG to the filename (Path)
            photoByteToBeSaved = newPhoto.EncodeToPNG();
            photoPathToBeSaved = screenshotName(fishName); //Gives it the name of the photographed target.
            
            fish_found_text.text = found_txt + fishName;
            action_text.text = "PRESS EAST TO SAVE PHOTO\nPRESS SOUTH TO TRASH PHOTO.";
        }
        else
        {
            fish_found_text.text = found_txt + "Nothing!";
            action_text.text = "Maybe take a \nphoto of a fish?";

        }
        photo_showing_loc.texture = newPhoto;
        Destroy(photo);

        //Displaying as a sprite
        
        //Sprite photoSprite = Sprite.Create(newPhoto, new Rect(0,0, newPhoto.width, newPhoto.height), new Vector2(0.5f,0.5f));
        //photo_showing_loc.sprite = photoSprite;
        
    }

    private void disableAllUI()
    {
        UIObjects.Clear();
        GameObject[] objects = GameObject.FindGameObjectsWithTag("UI");
        foreach (GameObject obj in objects)
        {
            UIObjects.Add(obj);
            obj.SetActive(false);
        }

    }

    private void showAllUI()
    {
        foreach (GameObject obj in UIObjects)
        {
            obj.SetActive(true);
        }
    }

    private static string screenshotName(string fish_name)
    {
        //If the name (The part after Screenshots/) is the same as one that exists it'll overwrite it.

        //This would be where we need to get what the fish name is. 
        string newPath = Application.dataPath + "/Screenshots/" + fish_name + "_" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".png";
        //Debug.Log(newPath);
        return newPath;
    }
}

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
    private bool photoCameraActive = false;
    

    private List<GameObject> UIObjects = new List<GameObject>(); //Which UI got hidden.

    private bool photoJustTaken = false;
    public float photoShownFor = 2.0f; //2 seconds
    private float photoTimer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    { 
        InputActionMap map = PlayerControls.FindActionMap("Player");
        //Links up action to input actions map
        takePhotoAction = map.FindAction("TakePhoto");
        openCameraAction = map.FindAction("OpenCamera");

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
    }

    private void OnDisable()
    {
        takePhotoAction.Disable();
        openCameraAction.Disable();
    }
    // Update is called once per frame
    void Update()
    {
        //If the photo was just taken, show it for a bit then hide it
        if (photoJustTaken)
        {
            photoTimer -= Time.deltaTime;
            if(photoTimer <= (photoShownFor - 0.1f))
            {
                photo_obj.SetActive(true);
            }
            if (photoTimer <= 0.0f) //Once that time's elapsed, show everything again and let the player move
            {
                photoJustTaken = false;
                photo_obj.SetActive(false);
                showAllUI();
                manager.setCanMove(true);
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
            }
        }
    }

    private void TakeAPhoto()
    {
        //Hides UI
        disableAllUI();

        // detect what the camera is pointing at and log it
        string fishTaken = photoDetector.IdentifySubject();

        //Takes and displays the photo
        StartCoroutine(TakePhotoAndShow(fishTaken)); 
    
        //Plays 'CameraShoot' Event 
        AudioManager.instance.PlayOneShot(FMODEvents.instance.CameraShoot, this.transform.position);

        

        //Sets it to false to avoid multiple pictures at once + camera has been 'put down'
        manager.setCanMove(false); //Stops player from moving
        photoCameraActive = false;
        photoJustTaken = true;
        photoTimer = photoShownFor; //Start timer before photo disappears.
        manager.setPhotoCount(1);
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
            byte[] bytes = newPhoto.EncodeToPNG();
            string path = screenshotName(fishName); //Gives it the name of the photographed target.
            System.IO.File.WriteAllBytes(path, bytes);
            fish_found_text.text = found_txt + fishName;
            action_text.text = "DOESN'T WORK YETR\nPRESS WEST TO SAVE PHOTO\nPRESS EAST TO TRASH PHOTO.";
        }
        else
        {
            fish_found_text.text = found_txt + "Nothing!";
            action_text.text = "PRESS BUTTON TO EXIT";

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
        camera_frame.gameObject.SetActive(false);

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

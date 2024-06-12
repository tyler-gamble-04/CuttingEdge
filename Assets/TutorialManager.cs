using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.Timeline;
using Unity.VisualScripting;

public class TutorialManager : MonoBehaviour
{
    public GameObject completed;
    public GameObject failed;
    public GameObject[] showButtons;
    public GameObject[] hideButtons;
    public GameObject menus;
    public GameObject rightGrabKnife;
    public GameObject leftGrabKnife;
    public GameObject rightThrow;
    public GameObject leftThrow;
    public GameObject dodge;
    public GameObject welldone;

    public bool starttutorial;
    public AudioClip[] tutorialClips;
    public GameObject target;
    public GameObject bullet;
    public List<Vector3> rightTargetLocations = new List<Vector3>();
    public List<Vector3> rightTargetLocationsBackup = new List<Vector3>();
    public List<Vector3> leftTargetLocations = new List<Vector3>();
    public List<Vector3> leftTargetLocationsBackup = new List<Vector3>();
    public List<Vector3> bulletLocations = new List<Vector3>();
    public List<Vector3> bulletLocationsBackup = new List<Vector3>();
    public List<Vector3> bulletLocations2 = new List<Vector3>();
    public List<Vector3> bulletLocationsBackup2 = new List<Vector3>();
    public List<Transform> targetsMade = new List<Transform>();
    public List<Transform> bulletsMade = new List<Transform>();
    public AudioSource tutorialMusic;
    public Transform frontOfTrack;
    public float currenttime;
    public bool isPlaying;
    private InputData inputData;
    public int partsDone = 0;
    private int partPlaying = 0;
    public float bulletOffset;
    private bool button3Down;
    private bool button4Down;
    private bool dontPlay;

    // Start is called before the first frame update
    void Start()
    {
        inputData = GetComponent<InputData>();
        rightTargetLocationsBackup = new List<Vector3>(rightTargetLocations);
        leftTargetLocationsBackup = new List<Vector3>(leftTargetLocations);
        bulletLocationsBackup = new List<Vector3>(bulletLocations);
        bulletLocationsBackup2 = new List<Vector3>(bulletLocations2);
    }

    // Update is called once per frame
    void Update()
    {
        inputData._rightController.TryGetFeatureValue(UnityEngine.XR.CommonUsages.secondaryButton, out bool menu2ButtonRight);
        inputData._leftController.TryGetFeatureValue(UnityEngine.XR.CommonUsages.secondaryButton, out bool menu2ButtonLeft);




        if (((menu2ButtonRight && !button3Down) || (menu2ButtonLeft && !button4Down)) && tutorialMusic.time > 0)
        {
            if (menus.activeSelf == false)
            {
                dontPlay = true;
                tutorialMusic.Pause();
                menus.SetActive(true);
                foreach (GameObject button in showButtons)
                {
                    button.SetActive(true);
                }
                foreach (GameObject button in hideButtons)
                {
                    button.SetActive(false);
                }
            }
            else
            {
                dontPlay = false;
                tutorialMusic.Play();
                menus.SetActive(false);
                foreach (GameObject button in showButtons)
                {
                    button.SetActive(false);
                }
                foreach (GameObject button in hideButtons)
                {
                    button.SetActive(true);
                }
            }
        }
        button3Down = menu2ButtonRight;
        button4Down = menu2ButtonLeft;

        if (starttutorial)
        {
            failed.SetActive(false);
            completed.SetActive(false);
            dontPlay = false;
            partsDone = 0;
            tutorialMusic.clip = tutorialClips[partsDone];
            tutorialMusic.Play();
            starttutorial = false;
            isPlaying = true;
            partPlaying = 0;
            rightGrabKnife.SetActive(true);
        }
        if (isPlaying)
        {
            if (partsDone == 8 && !tutorialMusic.isPlaying)
            {
                Restart();
            }
            else if (partsDone == 7)
            {

                welldone.SetActive(true);
                dodge.SetActive(false);
                partsDone += 1;
            }
            else
            { 
                
                if (!tutorialMusic.isPlaying && !dontPlay)
                {
                    partPlaying = partsDone;
                    ResetItems();
                    tutorialMusic.clip = tutorialClips[partsDone];
                    tutorialMusic.Play();
                    if (partPlaying == 0)
                    {
                        rightGrabKnife.SetActive(true);
                    }
                    else if (partPlaying == 1)
                    {
                        rightGrabKnife.SetActive(false);
                        rightThrow.SetActive(true);
                    }
                    else if (partPlaying == 2)
                    {
                        leftGrabKnife.SetActive(true);
                        rightThrow.SetActive(false);
                        rightGrabKnife.SetActive(false);
                    }
                    else if (partPlaying == 3)
                    {
                        rightThrow.SetActive(false);
                        rightGrabKnife.SetActive(false);
                        leftGrabKnife.SetActive(false);
                        leftThrow.SetActive(true);
                    }
                    else if (partPlaying == 4)
                    {
                        dodge.SetActive(true);
                        leftThrow.SetActive(false);
                        rightThrow.SetActive(false);
                        rightGrabKnife.SetActive(false);
                        leftGrabKnife.SetActive(false);
                        partsDone += 1;
                    }
                    else if (partPlaying == 5)
                    {
                        partsDone += 1;
                    }
                    else if (partPlaying == 6)
                    {
                        partsDone += 1;
                    }
                }
            }

            currenttime = tutorialMusic.time * 3;


            if (partPlaying == 1)
            {
                createItem(rightTargetLocations, targetsMade, target);
            }
            else if (partPlaying == 3)
            {
                createItem(leftTargetLocations, targetsMade, target);
            }
            else if (partPlaying == 4)
            {
                createItem(bulletLocations, bulletsMade, bullet);
              
            }
            else if (partPlaying == 5)
            {
                createItem(bulletLocations2, bulletsMade, bullet);
            }

            foreach (Transform target in targetsMade)
            {
                if (target != null)
                {
                    target.localPosition = new Vector3(target.localPosition.x, target.localPosition.y, target.GetComponent<TargetLoad>().offset + currenttime * target.GetComponent<TargetLoad>().speed);

                }
            }
            foreach (Transform bullet in bulletsMade)
            {
                if (bullet != null)
                {
                    bullet.localPosition = new Vector3(bullet.localPosition.x, bullet.localPosition.y, bullet.GetComponent<BulletLoad>().offset + currenttime * bullet.GetComponent<BulletLoad>().speed);

                }
            }
        }

    }
    public void ResetItems()
    {
        if (bulletsMade.Count > 0)
        {
            foreach (Transform bullet in bulletsMade)
            {
                if (bullet != null)
                {
                    Destroy(bullet.gameObject);
                }
            }
        }
        bulletsMade.Clear();
        if (targetsMade.Count > 0)
        {
            foreach (Transform target in targetsMade)
            {
                if (target != null)
                {
                    Destroy(target.gameObject);
                }
            }
        }
        targetsMade.Clear();
        rightTargetLocations = new List<Vector3>(rightTargetLocationsBackup);
        leftTargetLocations = new List<Vector3>(leftTargetLocationsBackup);
        bulletLocations = new List<Vector3>(bulletLocationsBackup);
        bulletLocations2 = new List<Vector3>(bulletLocationsBackup2);
    }
    public void Restart()
    {
        isPlaying = false;
        ResetItems();
        partsDone = 0;
        partPlaying = 0;
        tutorialMusic.time = 0;
        tutorialMusic.Stop();
        rightGrabKnife.SetActive(false);
        leftGrabKnife.SetActive(false);
        rightThrow.SetActive(false);
        leftThrow.SetActive(false);
        dodge.SetActive(false);
        welldone.SetActive(false);
        menus.SetActive(true);
    }
    public void createItem(List<Vector3> itemList, List<Transform> itemsMadeList, GameObject prefab)
    {
        if (itemList.Count > 0)
        {
            if (currenttime + 20 > -1 * itemList[0].z)
            {

                GameObject tempItem = Instantiate(prefab, frontOfTrack);
                itemsMadeList.Add(tempItem.transform);
                tempItem.transform.localPosition = itemList[0];
                tempItem.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
                if (tempItem.GetComponent<BulletLoad>() != null)
                {
                    tempItem.GetComponent<BulletLoad>().speed = 3;
                    tempItem.GetComponent<BulletLoad>().offset = (tempItem.transform.localPosition.z + 3) * tempItem.GetComponent<BulletLoad>().speed;
                }
                else if (tempItem.GetComponent<TargetLoad>() != null)
                {
                    tempItem.GetComponent<TargetLoad>().speed = 1;
                    tempItem.GetComponent<TargetLoad>().offset = tempItem.transform.localPosition.z * tempItem.GetComponent<TargetLoad>().speed;
                    if (itemList == leftTargetLocations)
                    {
                        tempItem.GetComponent<TargetLoad>().hand = "left";
                    }
                    else if (itemList == rightTargetLocations)
                    {
                        tempItem.GetComponent<TargetLoad>().hand = "right";
                    }
                }
                itemList.RemoveAt(0);
            }
        }
    }
}

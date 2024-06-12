using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class SpawnerManager : MonoBehaviour
{
    public bool song1On = true;
    public Renderer boarder1;
    public Renderer boarder2;
    public Renderer bar1;
    public Renderer bar2;
    public Material goldColour;
    public Material whiteColour;
    public GameObject completed;
    public GameObject failed;
    public GameObject[] showButtons;
    public GameObject[] hideButtons;
    public float pitchValue;
    public float optionMutiplier;
    public GameObject menus;
    public TutorialManager tutorialManager;
    public bool startSong;
    public bool canSpawnBullets = true;
    public bool canTakeDamage = true;
    public GameObject target;
    public GameObject bullet;
    public List<Vector3> rightTargetLocations = new List<Vector3>();
    public List<Vector3> rightTargetLocationsBackup = new List<Vector3>();
    public List<Vector3> leftTargetLocations = new List<Vector3>();
    public List<Vector3> leftTargetLocationsBackup = new List<Vector3>();
    public List<Vector3> bulletLocations = new List<Vector3>();
    public List<Vector3> bulletLocationsBackup = new List<Vector3>();
    public List<Transform> rightTargetsMade = new List<Transform>();
    public List<Transform> leftTargetsMade = new List<Transform>();
    public List<Transform> bulletsMade = new List<Transform>();

    public Crosshair leftCrosshiar;
    public Crosshair rightCrosshiar;
    public Transform comboProgress;
    public Transform healthProgress;
    public float health = 3;

    public Volume volume;
    private Vignette vignette;
    private ColorAdjustments colorAdjustments;
    private Coroutine currentCoroutine = null;

    public int score = 0;
    public int combo = 0;
    public int muliplier = 0;
    public TMP_Text scoreText;
    public TMP_Text scoreText2;
    public TMP_Text comboText;
    private InputData inputData;
    public InputActionProperty triggerLeft;
    public InputActionProperty triggerRight;
    private bool leftTriggerDown;
    private bool rightTriggerDown;
    private List<float> timesLeft = new List<float>();
    private List<float> timesRight = new List<float>();
    private List<float> timesBoth = new List<float>();
    public float[] trackTimes;
    public float[] speeds;
    private int speedIndex = 0;
    public float bulletSpeed;
    public AudioSource musicPlayer;
    public Transform[] tracks;
    public float[] trackOffsets;
    public float currenttime;
    public Transform frontOfTrack;
    public float bulletOffset;
    private bool button3Down;
    private bool button4Down;
    // Start is called before the first frame update
    void Start()
    {
        
        inputData = GetComponent<InputData>();
        rightTargetLocationsBackup = new List<Vector3>(rightTargetLocations);
        leftTargetLocationsBackup = new List<Vector3>(leftTargetLocations);
        bulletLocationsBackup = new List<Vector3>(bulletLocations);
       // getItems(frontOfTrack);
        if (volume.profile.TryGet(out vignette))
        {
            vignette.intensity.value = 0.2f;
        }

        if (volume.profile.TryGet(out colorAdjustments))
        {
            colorAdjustments.postExposure.value = 0f;
        }
        
        /*
                trackTimes[trackTimes.Length - 1] = 182.52f;
                trackOffsets = new float[tracks.Length];
                for (int i = 0; i < tracks.Length; i++)
                {
                    if(i <= 0)
                    {
                        tracks[i].localScale = new Vector3(tracks[i].localScale.x, tracks[i].localScale.y, (trackTimes[i] - 0) * speeds[i]);
                        trackOffsets[i] = ((-(trackTimes[i] - 0) / 2) * speeds[i] - 0 * speeds[i]);
                        tracks[i].localPosition = new Vector3(0, 0, trackOffsets[i]);
                    }
                    else
                    {
                        tracks[i].localScale = new Vector3(tracks[i].localScale.x, tracks[i].localScale.y, (trackTimes[i] - trackTimes[i - 1]) * speeds[i]);
                        trackOffsets[i] = (-(trackTimes[i] - trackTimes[i-1]) / 2) * speeds[i] - trackTimes[i - 1] * speeds[i];
                        tracks[i].localPosition = new Vector3(0, 0, trackOffsets[i]);
                    }

                }
                //NoteSpawner();
                //BulletSpawner();

                //multiple();
               // NoteSpawner();
                timesLeft.Clear();
                timesRight.Clear();
        */
    }
    
    // Update is called once per frame
    void Update()
    {
        
        inputData._rightController.TryGetFeatureValue(UnityEngine.XR.CommonUsages.secondaryButton, out bool menu2ButtonRight);
        inputData._leftController.TryGetFeatureValue(UnityEngine.XR.CommonUsages.secondaryButton, out bool menu2ButtonLeft);




        if (((menu2ButtonRight && !button3Down) || (menu2ButtonLeft && !button4Down)) && musicPlayer.time > 0)
        {
            if (menus.activeSelf == false)
            {
                musicPlayer.Pause();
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
                musicPlayer.Play();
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
        
        if (startSong)
        {
 
            failed.SetActive(false);
            completed.SetActive(false);
            musicPlayer.pitch = pitchValue;
            health = 3;
            combo = 0;
            muliplier = 1;
            score = 0;
            if (song1On)
            {
                musicPlayer.time = 92.01f;
            }
            else
            {
                musicPlayer.time = 0;
            }         
            musicPlayer.Play();
            startSong = false;
        }
        
                scoreText.text = score.ToString();
                scoreText2.text = score.ToString();

                comboProgress.localPosition = new Vector3(((float)-combo) / 10, comboProgress.localPosition.y, comboProgress.localPosition.z);
                comboProgress.localScale = new Vector3(((float)combo) / 5, comboProgress.localScale.y, comboProgress.localScale.z);
                healthProgress.localPosition = new Vector3(((float)-health) / 10, healthProgress.localPosition.y, healthProgress.localPosition.z);
                healthProgress.localScale = new Vector3(((float)health) / 5, healthProgress.localScale.y, healthProgress.localScale.z);


                if (combo > 5)
                {
                    combo = 5;
                }

                if (health > 5)
                {
                    health = 5;
                }
                if (health < 0)
                {
                    health = 0;
                }
                if (combo >= 5 && muliplier < 8)
                {
                    health += 0.5f;
                    muliplier += 1;
                    combo = 0;
                }
                if (muliplier >= 8)
                {
                    muliplier = 8;
                    boarder1.material = goldColour;
                    boarder2.material = goldColour;
                    bar1.material = goldColour;
                    bar2.material = goldColour;
                }
                else
                {
                    boarder1.material = whiteColour;
                    boarder2.material = whiteColour;
                    bar1.material = whiteColour;
                    bar2.material = whiteColour;
        }
                comboText.text = muliplier.ToString() + "x";

                //  NoteSetter();


                currenttime = musicPlayer.time * 3;


           //     for (int i = 0; i < tracks.Length; i++)
          //      {
           //         tracks[i].localPosition = new Vector3(0, 0, trackOffsets[i] + speeds[i] * musicPlayer.time);
           //     }
                createItem(rightTargetLocations, rightTargetsMade, target);
                createItem(leftTargetLocations, leftTargetsMade, target);
                if (canSpawnBullets)
                {
                    createItem(bulletLocations, bulletsMade, bullet);
                }
                foreach (Transform target in leftTargetsMade)
                {
                    if (target != null)
                    {
                        target.localPosition = new Vector3(target.localPosition.x, target.localPosition.y, target.GetComponent<TargetLoad>().offset + currenttime * target.GetComponent<TargetLoad>().speed);

                    }
                }
                foreach (Transform target in rightTargetsMade)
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
                if(rightTargetLocations.Count <= 0 && leftTargetLocations.Count <= 0 && rightTargetsMade.Count <= 0 && leftTargetsMade.Count <= 0 && !musicPlayer.isPlaying)
                {
                    completed.SetActive(true);
                    failed.SetActive(false);
                    score *= 2;
                    Restart();
                }
              
    }

    public void createItem(List<Vector3> itemList, List<Transform> itemsMadeList, GameObject prefab)
    {
        
        if (itemList.Count > 0)
        {
            if (currenttime + 20 > -1  *itemList[0].z && currenttime <= -1  * itemList[0].z)
            {
                if (currenttime + 20>= trackTimes[speedIndex] * 3)
                {
                    speedIndex++;
                }
                GameObject tempItem = Instantiate(prefab, frontOfTrack);
                itemsMadeList.Add(tempItem.transform);
                tempItem.transform.localPosition = itemList[0];
                tempItem.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
                if (tempItem.GetComponent<BulletLoad>() != null){
                    tempItem.GetComponent<BulletLoad>().speed = bulletSpeed;
                    tempItem.GetComponent<BulletLoad>().offset = (tempItem.transform.localPosition.z + bulletOffset) * tempItem.GetComponent<BulletLoad>().speed;
                }
                else if (tempItem.GetComponent<TargetLoad>() != null)
                {
                    tempItem.GetComponent<TargetLoad>().speed = speeds[speedIndex];
                    tempItem.GetComponent<TargetLoad>().offset = tempItem.transform.localPosition.z * tempItem.GetComponent<TargetLoad>().speed;
                    if(itemList == leftTargetLocations)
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
            else if(currenttime > -1 * itemList[0].z)
            {
                itemList.RemoveAt(0);
            }
        }
        
    }

    public void takeDamage()
    {
        
        if (!tutorialManager.isPlaying)
        {
            if (health > 0)
            {
                muliplier = 1;
                combo = 0;
                if (canTakeDamage)
                {
                    health -= 0.5f;
                }
                if (currentCoroutine != null)
                {
                    StopCoroutine(currentCoroutine);
                }
                vignette.color.value = Color.red;
                vignette.intensity.value = 1f - 0.16f * health;
                colorAdjustments.postExposure.value = (3f * health - 15f) / 3f;
                if (health > 0)
                {
                    currentCoroutine = StartCoroutine(ReduceDamage(vignette.intensity.value * 4));
                }
                else
                {
                    currentCoroutine = StartCoroutine(End(Color.red));
                }
            }
        }
        
    }
    public void Restart()
    {
        musicPlayer.time = 0f;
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
        if (leftTargetsMade.Count > 0)
        {
            foreach (Transform target in leftTargetsMade)
            {
                if (target != null)
                {
                    Destroy(target.gameObject);
                }
            }
        }
        leftTargetsMade.Clear();
        if (rightTargetsMade.Count > 0)
        {
            foreach (Transform target in rightTargetsMade)
            {
                if (target != null)
                {
                    Destroy(target.gameObject);
                }
            }
        }
        rightTargetsMade.Clear();
        musicPlayer.Stop();
        menus.SetActive(true);
        health = 3;
        musicPlayer.pitch = 1;
        rightTargetLocations = new List<Vector3>(rightTargetLocationsBackup);
        leftTargetLocations = new List<Vector3>(leftTargetLocationsBackup);
        bulletLocations = new List<Vector3>(bulletLocationsBackup);
        leftCrosshiar.canShoot = true;
        rightCrosshiar.canShoot = true;
    }


    private IEnumerator ReduceDamage( float duration)
    {
        
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, 0.2f, elapsedTime / duration);
            colorAdjustments.postExposure.value = Mathf.Lerp(colorAdjustments.postExposure.value, 0, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        vignette.intensity.value = 0.2f;
        colorAdjustments.postExposure.value = 0;
        currentCoroutine = null;
    }

    private IEnumerator End(Color color)
    {
        
        vignette.intensity.value = 0.2f;
        colorAdjustments.postExposure.value = 0;
        leftCrosshiar.canShoot = false;
        rightCrosshiar.canShoot = false;
        vignette.color.value = color;
        float elapsedTime = 0f;

        while (elapsedTime < 3f)
        {
            float t = Mathf.Pow(elapsedTime, 6);
            float easeOutT = t / Mathf.Pow(6, 2);

            musicPlayer.pitch = Mathf.Lerp(musicPlayer.pitch, 0f, easeOutT);
            vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, 1f, easeOutT);
            colorAdjustments.postExposure.value = Mathf.Lerp(colorAdjustments.postExposure.value, -4, easeOutT);
            elapsedTime += Time.deltaTime ;
            yield return null;
        }

        elapsedTime = 0f;

        while (elapsedTime < 1.5f)
        {
            colorAdjustments.postExposure.value = Mathf.Lerp(colorAdjustments.postExposure.value, -8, elapsedTime / 1.5f);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        elapsedTime = 0f;
        musicPlayer.time = 0f;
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
        if (leftTargetsMade.Count > 0)
        {
            foreach (Transform target in leftTargetsMade)
            {
                if (target != null)
                {
                    Destroy(target.gameObject);
                }
            }
        }
        leftTargetsMade.Clear();
        if (rightTargetsMade.Count > 0)
        {
            foreach (Transform target in rightTargetsMade)
            {
                if (target != null)
                {
                    Destroy(target.gameObject);
                }
            }
        }
        rightTargetsMade.Clear();
        musicPlayer.Stop();
        if (completed != true)
        {
            failed.SetActive(true);
        }
        menus.SetActive(true);
        while (elapsedTime < 1.5f)
        {
            vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, 0.2f, elapsedTime / 1.5f);
            colorAdjustments.postExposure.value = Mathf.Lerp(colorAdjustments.postExposure.value, 0, elapsedTime / 1.5f);
            elapsedTime += Time.deltaTime;
            yield return null;
        }


        health = 3;
        musicPlayer.pitch = 1;
        rightTargetLocations = new List<Vector3>(rightTargetLocationsBackup);
        leftTargetLocations = new List<Vector3>(leftTargetLocationsBackup);
        bulletLocations = new List<Vector3>(bulletLocationsBackup);
        vignette.intensity.value = 0.2f;
        colorAdjustments.postExposure.value = 0;
        leftCrosshiar.canShoot = true;
        rightCrosshiar.canShoot = true;
    }

    void multiple()
    {
        for (int i = 0; i < rightTargetLocations.Count; i++)
        {
            rightTargetLocations[i] = new Vector3 (rightTargetLocations[i].x, rightTargetLocations[i].y, rightTargetLocations[i].z / 3);
        }
        for (int i = 0; i < leftTargetLocations.Count; i++)
        {
            leftTargetLocations[i] = new Vector3(leftTargetLocations[i].x, leftTargetLocations[i].y, leftTargetLocations[i].z / 3);
        }
        for (int i = 0; i < bulletLocations.Count; i++)
        {
            bulletLocations[i] = new Vector3(bulletLocations[i].x, bulletLocations[i].y, bulletLocations[i].z / 3);
        }
    }

    void NoteSpawner()
    {
        foreach (float timeLeft in timesLeft)
        {
            GameObject tempTarget = Instantiate(target, frontOfTrack);
            tempTarget.transform.localPosition = new Vector3(Random.Range(0f, 1f), Random.Range(1f, 3f), timeLeft);


            tempTarget.transform.parent = tracks[0];
        }
        foreach (float timeRight in timesRight)
        {
            GameObject tempTarget = Instantiate(target, frontOfTrack);
            tempTarget.transform.localPosition = new Vector3(Random.Range(-1f, 0f), Random.Range(1f, 3f), timeRight);
            tempTarget.transform.parent = tracks[0];
        }
    }

    void BulletSpawner()
    {
        foreach (float timeLeft in timesLeft)
        {
            GameObject tempBullet = Instantiate(bullet, frontOfTrack);

                tempBullet.transform.localPosition = new Vector3(Random.Range(0f, 0.5f), Random.Range(1f, 2f), (-timeLeft) * speeds[0] +8.1f);
            


            tempBullet.transform.parent = tracks[0];
        }
        foreach (float timeRight in timesRight)
        {
            GameObject tempBullet = Instantiate(bullet, frontOfTrack);

                tempBullet.transform.localPosition = new Vector3(Random.Range(-0.5f, 0f), Random.Range(1f, 2f), (-timeRight) * speeds[0] + 8.1f );
            


            tempBullet.transform.parent = tracks[0];
        }
    }

    void getItems(Transform obj)
    {
        
        if(obj.gameObject.GetComponent<BulletLoad>() != null)
        {
            bulletLocations.Add(new Vector3(obj.localPosition.x, obj.localPosition.y, obj.localPosition.z));
        }
        

        if (obj.gameObject.GetComponent<TargetLoad>() != null)
        {
            if(obj.gameObject.GetComponent<TargetLoad>().hand == "left")
            {
                leftTargetLocations.Add(new Vector3(obj.localPosition.x, obj.localPosition.y, obj.localPosition.z));
            }
            else if(obj.gameObject.GetComponent<TargetLoad>().hand == "right")
            {
                rightTargetLocations.Add(new Vector3(obj.localPosition.x, obj.localPosition.y, obj.localPosition.z));
            }
        }
        

        foreach (Transform child in obj)
        {
            getItems(child);
        }
        SortByZ(rightTargetLocations);
        SortByZ(leftTargetLocations);
        SortByZ(bulletLocations);
        
    }

    List<Vector3> SortByZ(List<Vector3> vectorList)
    {
        vectorList.Sort((a, b) => b.z.CompareTo(a.z));
        return vectorList;
    }

}

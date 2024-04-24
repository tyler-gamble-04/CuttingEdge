using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using static UnityEditor.Experimental.GraphView.GraphView;
using static UnityEditor.Progress;
using static UnityEngine.GraphicsBuffer;

public class ButtonPush : MonoBehaviour
{
    public XRDirectInteractor controllerL;
    public XRDirectInteractor controllerR;
    public Transform pos;
    public List<int> whatToDo = new List<int>();
    public List<int> floorsToGoTo = new List<int>();
    public openDoor[] doors;
    public bool isClosed = true;  
    public bool isClosing = false;  
    public bool moving = false;
    float duration = 3;
    public Transform movingLight;
    private Vector3 lightStartPosition;
    public Vector3 lightTargetPosition;
    public int currentFloor = 1;
    public Renderer[] floorLights;
    public Material redLight;
    public Material blankLight;
    public GameObject player;
    public bool playerInRoom;
    public Transform[] floors;
    public Transform elevatorAndPlayerMovement;

    private List<Transform> spawns = new List<Transform>();
    public Transform spawn1;
    public Transform spawn12;
    public Transform spawn19;
    public Transform spawn25;
    private List<List<Transform>> listOfListOfItems = new List<List<Transform>>();
    private List<Transform> itemsInfloor1 = new List<Transform>();
    private List<Transform> itemsInfloor12 = new List<Transform>();
    private List<Transform> itemsInfloor19 = new List<Transform>();
    private List<Transform> itemsInfloor25 = new List<Transform>();
    private List<List<Transform>> listOfListOfItemsAdded = new List<List<Transform>>();
    public List<Transform> itemsAddedfloor1 = new List<Transform>();
    public List<Transform> itemsAddedfloor12 = new List<Transform>();
    public List<Transform> itemsAddedfloor19 = new List<Transform>();
    public List<Transform> itemsAddedfloor25 = new List<Transform>();
    public GameObject[] floorsCopys;
    public void Start()
    {
        lightStartPosition = movingLight.transform.localPosition;
        foreach (var door in doors)
        {
            door.controller = transform.GetComponent<ButtonPush>();
        }
        isClosing = false;
        SaveStartPos(floors[0], itemsInfloor1);
        SaveStartPos(floors[1], itemsInfloor12);
        SaveStartPos(floors[2], itemsInfloor19);
        SaveStartPos(floors[3], itemsInfloor25);
        listOfListOfItems.Add(itemsInfloor1);
        listOfListOfItems.Add(itemsInfloor12);
        listOfListOfItems.Add(itemsInfloor19);
        listOfListOfItems.Add(itemsInfloor25);
        listOfListOfItemsAdded.Add(itemsInfloor1);
        listOfListOfItemsAdded.Add(itemsInfloor12);
        listOfListOfItemsAdded.Add(itemsInfloor19);
        listOfListOfItemsAdded.Add(itemsInfloor25);
        spawns.Add(spawn1);
        spawns.Add(spawn12);
        spawns.Add(spawn19);
        spawns.Add(spawn25);
    }



    private void Update()
    {
        if((isClosing || isClosed) && !playerInRoom)
        {
            whatToDo.Add(-1);
        }

        if (whatToDo.Count > 0 && moving == false)
        {
            if (whatToDo[0] == -2)
            {
                isClosed = false;
                whatToDo.RemoveAt(0);
                foreach (var door in doors)
                {
                    door.Close();
                }

            }
            else if (whatToDo[0] == -1 && moving == false)
            {
                floorsToGoTo.Clear();
                isClosed = false;
                whatToDo.RemoveAt(0);
                foreach (var door in doors)
                {
                    door.Open();
                }
            }

            else if (floorsToGoTo.Count <= 0)
            {
                if (whatToDo[0] == 1)
                {
                    whatToDo.Add(-2);
                    whatToDo.RemoveAt(0);
                    floorsToGoTo.Add(1);
                }
                else if (whatToDo[0] == 12)
                {
                    whatToDo.Add(-2);
                    whatToDo.RemoveAt(0);
                    floorsToGoTo.Add(12);
                }
                else if (whatToDo[0] == 19)
                {
                    whatToDo.Add(-2);
                    whatToDo.RemoveAt(0);
                    floorsToGoTo.Add(19);
                }
                else if (whatToDo[0] == 25)
                {
                    whatToDo.Add(-2);
                    whatToDo.RemoveAt(0);
                    floorsToGoTo.Add(25);
                }
                else if (whatToDo[0] == -3)
                {
                    whatToDo.Add(-2);
                    whatToDo.RemoveAt(0);
                    floorsToGoTo.Add(-3 );
                }
            }
        }
        if (isClosed && floorsToGoTo.Count >= 1 && moving == false)
        {
            if (floorsToGoTo[0] == 1)
            {
                if (currentFloor > 1)
                {
                    moving = true;
                    StartCoroutine(move(1, lightTargetPosition, lightStartPosition));
                }
                else if (currentFloor < 1)
                {
                    moving = true;
                    StartCoroutine(move(1, lightStartPosition, lightTargetPosition));
                }
                else
                {
                    floorsToGoTo.RemoveAt(0);
                    whatToDo.Add(-1);
                }
            }
            else if (floorsToGoTo[0] == 12)
            {
                if (currentFloor > 12)
                {
                    moving = true;
                    StartCoroutine(move(12, lightTargetPosition, lightStartPosition));
                }
                else if (currentFloor < 12)
                {
                    moving = true;
                    StartCoroutine(move(12, lightStartPosition, lightTargetPosition));
                }
                else
                {
                    floorsToGoTo.RemoveAt(0);
                    whatToDo.Add(-1);
                }
            }
            else if (floorsToGoTo[0] == 19)
            {
                if (currentFloor > 19)
                {
                    moving = true;
                    StartCoroutine(move(19, lightTargetPosition, lightStartPosition));
                }
                else if (currentFloor < 19)
                {
                    moving = true;
                    StartCoroutine(move(19, lightStartPosition, lightTargetPosition));
                }
                else
                {
                    floorsToGoTo.RemoveAt(0);
                    whatToDo.Add(-1);
                }
            }
            else if (floorsToGoTo[0] == 25)
            {

                if (currentFloor > 25)
                {
                    moving = true;
                    StartCoroutine(move(25, lightTargetPosition, lightStartPosition));
                }
                else if (currentFloor < 25)
                {
                    moving = true;
                    StartCoroutine(move(25, lightStartPosition, lightTargetPosition));
                }
                else
                {
                    floorsToGoTo.RemoveAt(0);
                    whatToDo.Add(-1);
                }

            }
            else if (floorsToGoTo[0] == -3)
            {
                moving = true;
                StartCoroutine(replace(convertToIndex(currentFloor)));
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        
        if (other.gameObject == player )
        {
            playerInRoom = false;
        }
        if (other.GetComponent<Rigidbody>() && (other.tag == "Particel" || other.tag == "pickUpable"))
        {
                Debug.Log(convertToIndex(currentFloor));
                other.transform.parent = floors[convertToIndex(currentFloor)];
                listOfListOfItemsAdded[convertToIndex(currentFloor)].Add(other.transform);
        }
    } 
    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject == player )
        {
            playerInRoom = true;
        }
        if(other.GetComponent<Rigidbody>() && (other.tag == "Particel" || other.tag == "pickUpable")) 
        {
                other.transform.parent = elevatorAndPlayerMovement;
                if(listOfListOfItemsAdded[convertToIndex(currentFloor)].Contains(other.transform))
                {
                    listOfListOfItemsAdded[convertToIndex(currentFloor)].Remove(other.transform);
                }
        }
    }

    IEnumerator move(int floor, Vector3 Start, Vector3 target)
    {
        controllerL.SendHapticImpulse(0.5f, 3);
        controllerR.SendHapticImpulse(0.5f, 3);
        ZeroFloorLights();
        float elapsedTime = 0f;
        movingLight.localPosition = Start;
        Vector3 originalPosition = movingLight.localPosition;      
        while (elapsedTime < duration)
        {
            
            float t = elapsedTime / (duration);
            movingLight.localPosition = Vector3.Lerp(originalPosition, target, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        movingLight.localPosition = Start;
        floorsToGoTo.RemoveAt(0);
        moving = false;
        pos.position = new Vector3(pos.position.x, pos.position.y, floor);
        whatToDo.Add(-1);
        SetFloorLight(floor);
    }
    IEnumerator replace(int floor)
    {
        Vector3 tempPos = floors[floor].position;
        Quaternion tempRot = floors[floor].rotation;
        foreach (Transform item in listOfListOfItems[floor]) 
        {
         //   if(listOfListOfItemsAdded[floor].Contains(item) == false)
         //   {
                Destroy(item.gameObject);
          //  }
        }
        foreach (Transform item in listOfListOfItemsAdded[floor])
        {
            item.parent = null;
        }
        Destroy(floors[floor].gameObject);
        GameObject floorCopy = Instantiate(floorsCopys[floor], tempPos, tempRot);
        foreach (Transform item in listOfListOfItemsAdded[floor])
        {
            item.parent = floorCopy.transform;
           // item.position = spawns[floor].position;
        }
        floors[floor] = floorCopy.transform;
        yield return new WaitForSecondsRealtime(0.5f);
        moving = false;
        floorsToGoTo.RemoveAt(0);
        whatToDo.Add(-1);
        
    }


    void SetFloorLight(int floor)
    {
        currentFloor = floor;
        if (currentFloor == 1)
        {
            floorLights[0].material = blankLight;
            floorLights[1].material = blankLight;
            floorLights[2].material = blankLight;
            floorLights[3].material = blankLight;
            floorLights[4].material = blankLight;
            floorLights[5].material = blankLight;
            floorLights[6].material = blankLight;
            floorLights[7].material = blankLight;
            floorLights[8].material = blankLight;
            floorLights[9].material = blankLight;
            floorLights[10].material = redLight;
            floorLights[11].material = blankLight;
            floorLights[12].material = blankLight;
            floorLights[13].material = redLight;
        }
        else if (currentFloor == 12)
        {
            floorLights[0].material = blankLight;
            floorLights[1].material = redLight;
            floorLights[2].material = blankLight;
            floorLights[3].material = blankLight;
            floorLights[4].material = blankLight;
            floorLights[5].material = blankLight;
            floorLights[6].material = redLight;
            floorLights[7].material = redLight;
            floorLights[8].material = redLight;
            floorLights[9].material = redLight;
            floorLights[10].material = blankLight;
            floorLights[11].material = blankLight;
            floorLights[12].material = redLight;
            floorLights[13].material = redLight;
        }
        else if (currentFloor == 19)
        {
            floorLights[0].material = blankLight;
            floorLights[1].material = redLight;
            floorLights[2].material = blankLight;
            floorLights[3].material = blankLight;
            floorLights[4].material = blankLight;
            floorLights[5].material = blankLight;
            floorLights[6].material = redLight;
            floorLights[7].material = redLight;
            floorLights[8].material = blankLight;
            floorLights[9].material = blankLight;
            floorLights[10].material = redLight;
            floorLights[11].material = redLight;
            floorLights[12].material = redLight;
            floorLights[13].material = redLight;
        }
        else if (currentFloor == 25)
        {
            floorLights[0].material = redLight;
            floorLights[1].material = blankLight;
            floorLights[2].material = redLight;
            floorLights[3].material = redLight;
            floorLights[4].material = blankLight;
            floorLights[5].material = redLight;
            floorLights[6].material = redLight;
            floorLights[7].material = redLight;
            floorLights[8].material = blankLight;
            floorLights[9].material = redLight;
            floorLights[10].material = redLight;
            floorLights[11].material = redLight;
            floorLights[12].material = redLight;
            floorLights[13].material = blankLight;
        }
    }
    void ZeroFloorLights()
    {
        foreach(var floorlight in floorLights)
        {
            floorlight.material = redLight;
        }
    }
    private int convertToIndex(int floor)
    {
        if (floor == 1)
        {
            return (0);
        }
        else if (floor == 12)
        {
            return (1);
        }
        else if (floor == 19)
        {
            return (2);
        }
        else if (floor == 25)
        {
            return (3);
        }
        else
        {
            return (0);
        }
    }
    void SaveStartPos(Transform obj, List<Transform> objList)
    {
        foreach (Transform child in obj.transform)
        {
            SaveStartPos(child.transform, objList);
        }
        if (obj.GetComponent<Rigidbody>())
        {
            objList.Add(obj);
        }
        
    }

}

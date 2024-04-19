using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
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
    public bool moving = false;
    float duration = 3;
    public Transform movingLight;
    private Vector3 lightStartPosition;
    public Vector3 lightTargetPosition;
    public int currentFloor = 1;
    public Renderer[] floorLights;
    public Material redLight;
    public Material blankLight;
    public void Start()
    {
        lightStartPosition = movingLight.transform.localPosition;
        foreach (var door in doors)
        {
            door.controller = transform.GetComponent<ButtonPush>();
        }
    }



    private void Update()
    {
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
                    StartCoroutine(move(25, lightTargetPosition,lightStartPosition));
                }
                else if(currentFloor < 25) 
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

}

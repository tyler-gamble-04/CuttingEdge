using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shot : MonoBehaviour
{
    public GameObject Ball;
    public GameObject text;
    // Start is called before the first frame update

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == Ball)
        {
            StartCoroutine(WaitForRespawn());
        }
    }
    // Update is called once per frame

    IEnumerator WaitForRespawn()
    {
        text.SetActive(true);
        yield return new WaitForSecondsRealtime(1);
        text.SetActive(false);
    }
}

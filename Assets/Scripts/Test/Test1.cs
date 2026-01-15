using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;

public class Test1 : MonoBehaviour
{


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(PtintCoroutine());
        }
    }

    private IEnumerator PtintCoroutine()
    {
        yield return new WaitForSeconds(2f);

        Debug.Log("Hello Coroutine");

    }

}
using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test5 : MonoBehaviour
{
    private bool isReady = true;

    private void Start()
    {
        StartCoroutine(CoroutineWaitUntil());
        StartCoroutine(CoroutineWaitWhile());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            isReady = false;
        }
    }

    private IEnumerator CoroutineWaitUntil()
    {
        yield return new WaitUntil(() => isReady);
        Debug.Log("Ready!");
    }

    private IEnumerator CoroutineWaitWhile()
    {

        yield return new WaitWhile(() => isReady);
        Debug.Log("Not Ready!");
    }
}

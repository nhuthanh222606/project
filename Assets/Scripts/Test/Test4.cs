using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test4 : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(CoroutineA());
    }

    private IEnumerator CoroutineA()
    {
        Debug.Log("Start A");
        yield return CoroutineB();
        Debug.Log("End A");
    }

    private IEnumerator CoroutineB()
    {
        yield return new WaitForSeconds(1f);
        Debug.Log("Inside B");
    }
}

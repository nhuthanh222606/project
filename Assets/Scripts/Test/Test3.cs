using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test3 : MonoBehaviour
{
    private Coroutine coroutine;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (coroutine == null)
            {
                coroutine = StartCoroutine(PrintTick());
            }
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
                coroutine = null;
            }
        }
    }

    private IEnumerator PrintTick()
    {
        while (true)
        {
            Debug.Log("Tick");

            yield return new WaitForSeconds(1f);
        }
    }
}

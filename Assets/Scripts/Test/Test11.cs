using System;
using System.Collections;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test11 : MonoBehaviour
{
    private float delay = 2f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(CoroutineCallback((a, b, c, d) =>
            {
                Debug.Log(a);
                Debug.Log(b);
                Debug.Log(c);
                Debug.Log(d);
            }));
        }
    }

    private IEnumerator CoroutineCallback(Action<string, float, int, bool> callback)
    {
        yield return new WaitForSeconds(delay);

        callback?.Invoke("A", 0.5f, 1, true);
    }
}

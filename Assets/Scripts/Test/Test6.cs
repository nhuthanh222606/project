using System;
using System.Collections;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test6 : MonoBehaviour
{
    private void Start()
    {
        PrintAsyncDone();
        
        Debug.Log("Test time async wait");
    }

    private async void PrintAsyncDone()
    {
        await Task.Delay(1000);

        Debug.Log("Async Done");
    }

}

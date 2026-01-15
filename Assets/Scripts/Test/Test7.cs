using System;
using System.Collections;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test7 : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            RunTaskAsync();
        }
        
        Debug.Log("Test async without the computer freezing");
    }

    private async void RunTaskAsync()
    {
        Debug.Log("Start async");

        await Task.Delay(10000);

        Debug.Log("Task done");
    }
}

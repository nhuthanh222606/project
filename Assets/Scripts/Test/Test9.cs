using System;
using System.Collections;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test9 : MonoBehaviour
{

    private async void Start()
    {
        await ExceptionAsync();
    }

    private async Task ExceptionAsync()
    {
        try
        {
            Debug.Log("Currently performing the task");

            await Task.Delay(5000);

            throw new Exception("Task ERROR!");
        }
        catch (Exception e)
        {
            Debug.Log("Error caught: " + e.Message);
        }
        finally
        {
            Debug.Log("Check error done");
        }
    }
}

using System;
using System.Collections;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test8 : MonoBehaviour
{
    private async void Start()
    {
        Debug.Log("Wait one second");

        int result = await PrintResultNumber();

        Debug.Log($"resutl: {result}");
    }

    private async Task<int> PrintResultNumber()
    {
        Debug.Log("Calculating");

        await Task.Delay(1000);
        return 10;
    }

}

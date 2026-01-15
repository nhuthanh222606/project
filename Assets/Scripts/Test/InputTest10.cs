using UnityEngine;
using System;
using NUnit.Framework.Internal;

public class InputTest10 : MonoBehaviour
{
    [SerializeField] private Test10 test10;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            test10.StartTest();
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            test10.DestroyObject();
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            test10.DisableObject();
        }
    }
}

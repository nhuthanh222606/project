using System;
using System.Collections;
using UnityEngine;

public class Test2 : MonoBehaviour
{
    private float lastPositionX = 5f;
    private float timeMove = 1f;

    private void Start()
    {
        StartCoroutine(MoveCoroutine());
    }

    private IEnumerator MoveCoroutine()
    {
        Vector3 startPosition = transform.position;
        Vector3 lastPosition = startPosition + new Vector3(lastPositionX, 0f, 0f);
        float startTime = 0f;

        while (startTime < timeMove)
        {
            transform.position = Vector3.Lerp(startPosition, lastPosition, startTime / timeMove);
            startTime += Time.deltaTime;

            Debug.Log(startTime);

            yield return null;
        }

        transform.position = lastPosition;

    }
}

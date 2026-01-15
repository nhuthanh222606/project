using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class Test10 : MonoBehaviour
{
    public void StartTest()
    {
        StartCoroutine(TestCoroutine());
        TestAsyncTask();
        TestAsyncTaskMultiThread();
    }

    public void DestroyObject()
    {
        Destroy(gameObject);
    }

    public void DisableObject()
    {
        gameObject.SetActive(false);
    }

    private IEnumerator TestCoroutine()
    {
        yield return new WaitForSeconds(1f);

        Debug.Log("Coroutine done on thread: " + Thread.CurrentThread.ManagedThreadId);
    }

    private async void TestAsyncTask()
    {
        await Task.Delay(1000);

        Debug.Log("Async Task done on thread: " + Thread.CurrentThread.ManagedThreadId);
    }

    private async void TestAsyncTaskMultiThread()
    {
        await Task.Run(() =>
        {
            Debug.Log("Test Async Task MultiThread " + Thread.CurrentThread.ManagedThreadId);
        });

        Debug.Log("Test Async Thread: " + Thread.CurrentThread.ManagedThreadId);

    }

}

    // 1. Cách nào phụ thuộc vào Unity Engine? : Coroutine (vì nó được tạo ra và quản lý bởi Unity
    // nó là một phần của vòng đời MonoBehaviour, và nó phụ thuộc vào frame hoặc Time.timeScale của Unity)
    // 2. Cách nào không phụ thuộc frame? : async/await (async task thuộc C# và phụ thuộc vào thời gian thực
    // và ràng buộc với frame của Unity)
    // 3. Cách nào phù hợp cho gameplay? : Coroutine (Coroutine có cơ chế là nếu GameObject bị tắt hoặc phá huỷ thì nó sẽ chết theo
    // trong khi async thì nó không quan tâm GameObject mà chỉ theo thời gian thực mà hoạt động)

    // Coroutine phụ thuộc vào frame và timeScale của Unity, còn async phụ thuộc vào thời gian thực

// Time.timeScale của Unity là cách tính thời gian game chạy của Unity : thời gian game chạy = thời gian thực X Time.timeScale
// Time.deltaTime cũng phụ thuộc vào Time.timeScale


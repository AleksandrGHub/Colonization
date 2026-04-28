using System;
using System.Collections;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private float _delay;

    public event Action Completed;

    public void Activate()
    {
        StartCoroutine(Delay());
    }

    private IEnumerator Delay()
    {
        var delay = new WaitForSeconds(_delay);
        yield return delay;
        Completed?.Invoke();
    }
}
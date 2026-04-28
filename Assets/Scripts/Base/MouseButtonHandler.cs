using System;
using UnityEngine;

public class MouseButtonHandler : MonoBehaviour
{
    public event Action Pressed;

    private void Update()
    {
        TryCallEvent();
    }

    private void TryCallEvent()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Pressed?.Invoke();
        }
    }
}

using System;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class ScoreCounter : MonoBehaviour
{
    private int _score;

    public event Action<ScoreCounter> Changed;

    public int Score => _score;

    private void Awake()
    {
        _score = 0;
    }

    private void OnTriggerEnter(Collider collider)
    {
        TryIncreaseQuantity(collider);
        InvokeChangedEvent();
    }

    public void Decrease(int cost)
    {
        _score -= cost;
    }

    public void InvokeChangedEvent()
    {
        Changed?.Invoke(this);
    }

    private void TryIncreaseQuantity(Collider collider)
    {
        if (collider.TryGetComponent<Crystal>(out _))
        {
            _score++;
        }
    }
}
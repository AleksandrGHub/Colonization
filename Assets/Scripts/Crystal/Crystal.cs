using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider), typeof(Timer))]
[RequireComponent(typeof(MeshRenderer))]
public class Crystal : MonoBehaviour
{
    private Timer _timer;
    private Rigidbody _rigidbody;
    private BoxCollider _boxCollider;
    private MeshRenderer _meshRenderer;

    public event Action<Crystal> Discarded;

    public bool CanScan { get; private set; }

    private void OnEnable()
    {
        _timer.Completed += InvokeEventDiscarded;
    }

    private void OnDisable()
    {
        _timer.Completed -= InvokeEventDiscarded;
    }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _boxCollider = GetComponent<BoxCollider>();
        _meshRenderer = GetComponent<MeshRenderer>();
        _timer = GetComponent<Timer>();
    }

    public void ActivateTimer()
    {
        _timer.Activate();
    }

    public void Initialize()
    {
        EnableKinematic();
        transform.rotation = Quaternion.identity;
        SetCanScan(true);
    }

    public void InvokeEventDiscarded()
    {
        Discarded?.Invoke(this);
    }

    public void SetCanScan(bool value)
    {
        CanScan = value;
    }

    public void EnableKinematic()
    {
        _rigidbody.isKinematic = true;
    }

    public void DisableKinematic()
    {
        _rigidbody.isKinematic = false;
    }

    public void EnableBoxCollider()
    {
        _boxCollider.enabled = true;
    }

    public void DisableBoxCollider()
    {
        _boxCollider.enabled = false;
    }

    public void EnableMesh()
    {
        _meshRenderer.enabled = true;
    }

    public void DisableMesh()
    {
        _meshRenderer.enabled = false;
    }
}
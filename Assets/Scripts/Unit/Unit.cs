using System;
using System.Collections.Generic;
using UnityEngine;

public class Unit : MonoBehaviour
{
    [SerializeField] private Mover _mover;
    [SerializeField] private Rotator _rotator;
    [SerializeField] private UnitAnimator _unitAnimator;
    [SerializeField] private DistanceComparator _distanceComparator;
    [SerializeField] private PickerHub _pickerHub;
    [SerializeField] private Picker _picker;
    [SerializeField] private Thrower _thrower;
    [SerializeField] private Transform _slot;
    [SerializeField] private int _transferCapacity;

    private Vector3 _targetPosition;
    private Vector3 _currentTargetPosition;

    public event Action<Vector3> Reached;

    public bool IsFull { get; private set; }
    public bool IsBusy { get; private set; }
    public bool HasReachTarget { get; private set; }
    public bool HasFinishGatherAnimation { get; private set; }
    public bool CanGather { get; private set; }
    public bool CanBuild { get; private set; }

    private void Awake()
    {
        Initialize();
    }

    private void FixedUpdate()
    {
        TryCompareDistance();
    }

    public void Initialize()
    {
        DeactivateBusyState();
        DeactivateReachState();
        DeactivateFullState();
        ActivateGatherState();
        _distanceComparator.DisableCompareState();
        SetCanGather(true);
        SetCanBuild(false);
        Idle();
    }

    public void Move()
    {
        _unitAnimator.SetStateRun(true);
        _unitAnimator.SetStateIdle(false);
        _mover.Move(_currentTargetPosition);
        _rotator.Rotate(_currentTargetPosition);
    }

    public void Idle()
    {
        _unitAnimator.SetStateRun(false);
        _unitAnimator.SetStateIdle(true);
    }

    public void LaunchGatherAnimation()
    {
        DeactivateGatherState();
        _unitAnimator.SetStateRun(false);
        _unitAnimator.SetStateIdle(false);
        _unitAnimator.RunStateGather();
    }

    public void PickResource()
    {
        Crystal crystal = _pickerHub.GetTargetCrysta();
        _pickerHub.AddCrystal(crystal);
        _picker.Pick(crystal, _slot);
        crystal.DisableMesh();
        crystal.DisableBoxCollider();
        _pickerHub.SetTargetCrystal(null);
    }

    public void Throw()
    {
        DeactivateBusyState();
        DeactivateReachState();
        Idle();
        List<Crystal> crystals = _pickerHub.GetCrystals();
        Vector3 direction = transform.forward;

        foreach (Crystal crystal in crystals)
        {
            crystal.EnableMesh();
            crystal.EnableBoxCollider();
            _thrower.Throw(crystal, direction);
        }

        _pickerHub.Clean();
        DeactivateFullState();
    }

    public void SetTargetPosition(Vector3 target)
    {
        _targetPosition = target;
        _currentTargetPosition = _targetPosition;
        _distanceComparator.EnableCompareState();
    }

    public void SetTargetResource(Crystal crystal)
    {
        _pickerHub.SetTargetCrystal(crystal);
    }

    public void InvokeReachedEvent()
    {
        Reached?.Invoke(transform.position);
    }

    public void DeactivateBusyState()
    {
        IsBusy = false;
    }

    public void ActivateBusyState()
    {
        IsBusy = true;
    }

    public void DeactivateReachState()
    {
        HasReachTarget = false;
    }

    public void ActivateReachState()
    {
        HasReachTarget = true;
    }

    public void DeactivateGatherState()
    {
        HasFinishGatherAnimation = false;
    }

    public void ActivateGatherState()
    {
        HasFinishGatherAnimation = true;
    }

    public void DeactivateFullState()
    {
        IsFull = false;
    }

    public void ActivateFullState()
    {
        IsFull = true;
    }

    public void SetCanGather(bool value)
    {
        CanGather = value;
    }

    public void SetCanBuild(bool value)
    {
        CanBuild = value;
    }

    private void TryCompareDistance()
    {
        if (_distanceComparator.CanCompare == true)
        {
            if (_distanceComparator.TryCompare(_currentTargetPosition) == true)
            {
                Idle();
                ActivateReachState();
                _distanceComparator.DisableCompareState();
            }
        }
    }

    private void TryActivateFullState()
    {
        if (_pickerHub.GetCountCrystals() == _transferCapacity)
        {
            ActivateFullState();
        }
    }
}
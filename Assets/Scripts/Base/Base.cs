using System.Collections.Generic;
using UnityEngine;

public class Base : MonoBehaviour
{
    [SerializeField] private Scanner _scanner;
    [SerializeField] private BaseHub _baseHub;
    [SerializeField] private List<Unit> _units;
    [SerializeField] private Transform _unloadingPoint;
    [SerializeField] private float _startTime;
    [SerializeField] private float _repeatRate;
    [SerializeField] private ScoreCounter _scoreCounter;
    [SerializeField] private FlagInstaller _flagSeter;
    [SerializeField] private Buyer _buyer;
    [SerializeField] private UnitSpawner _unitSpawner;

    private Unit _buildingUnit;

    public bool CanAssignBuildingUnit { get; private set; }
    public bool CanBuildBase { get; private set; }
    public bool CanGoBuildBase { get; private set; }
    public bool CanBuyUnit { get; private set; }
    public FlagInstaller FlagSeter => _flagSeter;
    public Unit BuildingUnit => _buildingUnit;
    public ScoreCounter ScoreCounter => _scoreCounter;

    private void Awake()
    {
        SetCanBuildBase(false);
        SetCanGoBuildBase(false);
        SetCanAssignBuildingUnit(false);
        SetCanBuyUnit(true);
    }

    public void AddUnit(Unit unit)
    {
        _units.Add(unit);
    }

    public void DellBuildingUnit()
    {
        _buildingUnit = null;
    }

    public int GetCountUnits()
    {
        return _units.Count;
    }

    public void CollectResource()
    {
        foreach (var unit in _units)
        {
            TrySetCrystalPosition(unit);
            TrySetUnloadingTarget(unit);
            TryMove(unit);
            TryGather(unit);
            TryThrow(unit);
        }

        if (_scanner.HasScan == true)
        {
            _baseHub.Clean();
            _scanner.SetHasScan(false);
        }
    }

    public void SetCanAssignBuildingUnit(bool value)
    {
        CanAssignBuildingUnit = value;
    }

    public void SetCanGoBuildBase(bool value)
    {
        CanGoBuildBase = value;
    }

    public void SetCanBuildBase(bool value)
    {
        CanBuildBase = value;
    }

    public void SetCanBuyUnit(bool value)
    {
        CanBuyUnit = value;
    }

    public void ActivateFlagInstallation()
    {
        FlagSeter.SetActiveFlag(true);
        FlagSeter.SetCanInstall(true);
        FlagSeter.Flag.SetIsInstall(false);
    }

    public void DeactivateFlagInstallation()
    {
        FlagSeter.SetCanInstall(false);
        FlagSeter.Flag.SetIsInstall(true);
    }

    public void TryGoBuildBase()
    {
        if (CanGoBuildBase == true)
        {
            TryMove(_buildingUnit);
        }
    }

    public void TryBuyUnits()
    {
        if (CanBuyUnit == true)
        {
            int numberPurchases = 0;
            numberPurchases = _scoreCounter.Score / PriceList.UnitCost;

            for (int i = 0; i < numberPurchases; i++)
            {
                _buyer.Buy(PriceList.UnitCost);
                Unit unit = _unitSpawner.Spawn(transform.position);
                unit.Initialize();
                AddUnit(unit);
            }
        }
    }

    public void TryAssignBuildingUnit()
    {
        if (CanAssignBuildingUnit == true)
        {
            int score = _scoreCounter.Score;

            if (score >= PriceList.BaseCost)
            {
                List<Unit> units = new();

                foreach (Unit unit in _units)
                {
                    units.Add(unit);
                }

                foreach (var unit in units)
                {
                    if (unit.IsFull == false && unit.IsBusy == false)
                    {
                        _buildingUnit = unit;
                        _units.Remove(_buildingUnit);
                        SetCanAssignBuildingUnit(false);
                        Vector3 newBasePosition = FlagSeter.Flag.transform.position;
                        _buildingUnit.SetTargetPosition(newBasePosition);
                        SetCanGoBuildBase(true);
                        _buildingUnit.ActivateBusyState();
                        _buyer.Buy(PriceList.BaseCost);
                        SetCanBuildBase(true);
                        SetCanBuyUnit(true);
                        return;
                    }
                }
            }
        }
    }

    private void TrySetCrystalPosition(Unit unit)
    {
        if (unit.IsFull == false && unit.IsBusy == false && unit.CanGather == true)
        {
            if (_scanner.HasScan == false)
            {
                _scanner.Scan();
                _scanner.SetHasScan(true);
                _baseHub.AddCrystals(_scanner.GetScannCrystals());
            }

            if (_baseHub.GetCountCrystals() > 0)
            {
                var crystal = _baseHub.GetNearCrystal(unit.transform.position);
                _baseHub.DeleteCrystal(crystal);
                unit.SetTargetPosition(crystal.transform.position);
                unit.SetTargetResource(crystal);
                unit.ActivateBusyState();
            }
        }
    }

    private void TrySetUnloadingTarget(Unit unit)
    {
        if (unit.IsFull == true && unit.IsBusy == false)
        {
            unit.SetTargetPosition(_unloadingPoint.position);
            unit.ActivateBusyState();
        }
    }

    private static void TryMove(Unit unit)
    {
        if (unit.IsBusy == true && unit.HasReachTarget == false)
        {
            unit.Move();
        }
    }

    private static void TryGather(Unit unit)
    {
        if (unit.IsFull == false && unit.IsBusy == true && unit.HasReachTarget == true)
        {
            if (unit.HasFinishGatherAnimation == true)
            {
                unit.LaunchGatherAnimation();
            }
        }
    }

    private static void TryThrow(Unit unit)
    {
        if (unit.IsFull == true && unit.IsBusy == true && unit.HasReachTarget == true)
        {
            unit.Throw();
        }
    }
}
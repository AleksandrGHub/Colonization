using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private MouseButtonHandler _mouseButtonHandler;
    [SerializeField] private Raycaster _raycaster;
    [SerializeField] private RayDrawer _rayDrawer;
    [SerializeField] private LayerMask _baseLayerMask;
    [SerializeField] private LayerMask _terrainLayerMask;
    [SerializeField] private BaseSpawner _baseSpawner;
    [SerializeField] private List<Base> _bases;
    [SerializeField] private int _minCountUnits;
    [SerializeField] private Viewer _viewer;

    private Base _hitBase;

    private void OnEnable()
    {
        _mouseButtonHandler.Pressed += TryInstallFlag;
    }

    private void OnDisable()
    {
        _mouseButtonHandler.Pressed -= TryInstallFlag;
    }

    private void Awake()
    {
        _hitBase = null;
    }

    private void FixedUpdate()
    {
        for (int i = 0; i < _bases.Count; i++)
        {
            _bases[i].TryAssignBuildingUnit();
            _bases[i].CollectResource();
            _bases[i].TryGoBuildBase();
            TryBuildBase(_bases[i]);
            _bases[i].TryBuyUnits();
        }
    }

    private void TryInstallFlag()
    {
        Ray ray = _rayDrawer.GetRay();

        if (_hitBase == null)
        {
            bool hitBaseCollider = _raycaster.TryIntersectCollider(ray, _baseLayerMask);

            if (hitBaseCollider == true)
            {
                bool isBaseComponent = _raycaster.Hit.transform.gameObject.TryGetComponent(out Base hitBase);
                int countUnits = hitBase.GetCountUnits();

                if (isBaseComponent == true && countUnits > _minCountUnits)
                {
                    _hitBase = hitBase;
                    _hitBase.ActivateFlagInstallation();
                    _hitBase.SetCanBuyUnit(false);
                }
            }
        }
        else
        {
            bool hitTerrainCollider = _raycaster.TryIntersectCollider(ray, _terrainLayerMask);

            if (hitTerrainCollider == true)
            {
                _hitBase.DeactivateFlagInstallation();

                if (_hitBase.BuildingUnit == null)
                {
                    _hitBase.SetCanAssignBuildingUnit(true);
                }
                else
                {
                    Vector3 newBasePosition = _hitBase.FlagSeter.Flag.transform.position;
                    _hitBase.BuildingUnit.SetTargetPosition(newBasePosition);
                    _hitBase.BuildingUnit.DeactivateReachState();
                    Debug.Log(_hitBase.CanBuildBase);
                }

                _hitBase = null;
            }
        }
    }

    private void TryBuildBase(Base @base)
    {
        if (@base.CanBuildBase == true)
        {
            if (@base.FlagSeter.Flag.IsInstall == true && @base.BuildingUnit.HasReachTarget == true)
            {
                Unit buildingUnit = @base.BuildingUnit;
                buildingUnit.Initialize();
                @base.DellBuildingUnit();
                @base.SetCanBuildBase(false);
                @base.SetCanGoBuildBase(false);
                @base.FlagSeter.SetActiveFlag(false);
                Vector3 newBasePosition = @base.FlagSeter.Flag.transform.position;
                Base newBase = _baseSpawner.Spawn(newBasePosition);
                newBase.gameObject.SetActive(true);
                _bases.Add(newBase);
                newBase.AddUnit(buildingUnit);
                _viewer.CreateUIText();
                ScoreCounter scoreCounter = newBase.ScoreCounter;
                _viewer.AddScoreCounter(scoreCounter);
                _viewer.SubscribeEvent(scoreCounter);
            }
        }
    }
}
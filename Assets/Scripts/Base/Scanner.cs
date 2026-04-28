using System.Collections.Generic;
using UnityEngine;

public class Scanner : MonoBehaviour
{
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private float _radius;

    private List<Crystal> _crystals = new();

    public bool HasScan { get; private set; }

    private void Awake()
    {
        SetHasScan(false);
    }

    public List<Crystal> GetScannCrystals()
    {
        return _crystals;
    }

    public int GetCountCrystals()
    {
        return _crystals.Count;
    }

    public void Scan()
    {
        _crystals.Clear();
        Collider[] colliders = Physics.OverlapSphere(transform.position, _radius, _layerMask);

        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent(out Crystal crystal) && crystal.CanScan == true)
            {
                crystal.SetCanScan(false);
                _crystals.Add(crystal);
            }
        }
    }

    public void SetHasScan(bool value)
    {
        HasScan = value;
    }
}
using System.Collections.Generic;
using UnityEngine;

public class BaseHub : Hub
{
    public void AddCrystals(List<Crystal> crystals)
    {
        foreach (Crystal crystal in crystals)
        {
            _crystals.Add(crystal);
        }
    }

    public Crystal GetNearCrystal(Vector3 unitPosition)
    {
        float minDistance = Mathf.Infinity;
        float sqrLength;
        Vector3 minPosition = Vector3.zero;
        Crystal nearCrystal = null;

        foreach (Crystal crystal in _crystals)
        {
            Vector3 direction = crystal.transform.position - unitPosition;
            sqrLength = direction.sqrMagnitude;

            if (sqrLength < minDistance)
            {
                minDistance = sqrLength;
                minPosition = crystal.transform.position;
                nearCrystal = crystal;
            }
        }

        return nearCrystal;
    }

    public void DeleteCrystal(Crystal crystal)
    {
        _crystals.Remove(crystal);
    }

    public override void Clean()
    {
        foreach (Crystal crystal in _crystals)
        {
            crystal.SetCanScan(true);
        }

        base.Clean();
    }
}
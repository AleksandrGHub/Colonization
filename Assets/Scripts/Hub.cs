using System.Collections.Generic;
using UnityEngine;

public class Hub : MonoBehaviour
{
    protected List<Crystal> _crystals = new();

    public List<Crystal> GetCrystals()
    {
        return _crystals;
    }

    public int GetCountCrystals()
    {
        return _crystals.Count;
    }

    public virtual void Clean()
    {
        _crystals.Clear();
    }
}
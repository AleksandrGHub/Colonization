using UnityEngine;

public class DistanceComparator : MonoBehaviour
{
    [SerializeField] float _minDistance;

    private float _power = 2f;

    public bool CanCompare { get; private set; }

    public void EnableCompareState()
    {
        CanCompare = true;
    }

    public void DisableCompareState()
    {
        CanCompare = false;
    }

    public bool TryCompare(Vector3 currentTarget)
    {
        bool isApproximate;
        Vector3 direction = currentTarget - transform.position;
        float sqrLength = direction.sqrMagnitude;
        float sqrMinDistance = Mathf.Pow(_minDistance, _power);

        if (sqrLength < sqrMinDistance)
        {
            isApproximate = true;
        }
        else
        {
            isApproximate = false;
        }

        return isApproximate;
    }
}
using UnityEngine;

public class PlaceIntersector : MonoBehaviour
{
    [SerializeField] private LayerMask _layerMask;

    private float _rayOriginPointHeight = 70f;
    private Ray _ray;

    public Vector3 IntersectionPoin { get; private set; }

    public void AssignIntersectionPointPosition(Vector3 originPoint)
    {
        DrawRay(originPoint);

        if (Physics.Raycast(_ray.origin, _ray.direction, out RaycastHit hitInfo, Mathf.Infinity, _layerMask, QueryTriggerInteraction.Ignore))
        {
            IntersectionPoin = hitInfo.point;
        }
    }

    private void DrawRay(Vector3 originPoint)
    {
        originPoint.y = _rayOriginPointHeight;
        _ray = new Ray(originPoint, Vector3.down);
    }
}
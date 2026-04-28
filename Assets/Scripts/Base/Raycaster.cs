using UnityEngine;

public class Raycaster : MonoBehaviour
{
    [SerializeField] protected float LengthRay;

    private RaycastHit _hit;

    public RaycastHit Hit => _hit;

    public bool TryIntersectCollider(Ray ray, LayerMask LayerMask)
    {
        return Physics.Raycast(ray, out _hit, LengthRay, LayerMask);
    }
}
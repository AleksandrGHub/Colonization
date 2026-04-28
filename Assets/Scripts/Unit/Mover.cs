using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SurfaceSlider))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private SurfaceSlider _surfaceSlider;
    [SerializeField] private Rigidbody _rigidbody;

    public void Move(Vector3 target)
    {
        Vector3 direction = target - transform.position;
        Vector3 directionAlongSurface = _surfaceSlider.GetProject(direction.normalized);
        Vector3 offset = directionAlongSurface * (_speed * Time.deltaTime);
        _rigidbody.MovePosition(_rigidbody.position + offset);
    }
}
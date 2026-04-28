using UnityEngine;

public class RayDrawer : MonoBehaviour
{
    [SerializeField] private Camera _camera;

    public Ray GetRay()
    {
        return _camera.ScreenPointToRay(Input.mousePosition);
    }
}
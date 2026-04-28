using UnityEngine;

public class FlagInstaller : MonoBehaviour
{
    [SerializeField] private Flag _flag;
    [SerializeField] private RayDrawer _rayDrawer;
    [SerializeField] private Raycaster _raycaster;
    [SerializeField] private LayerMask _terrainLayerMask;

    public bool CanInstall { get; private set; }

    public Flag Flag => _flag;

    private void Awake()
    {
        SetCanInstall(false);
        SetActiveFlag(false);
    }

    private void FixedUpdate()
    {
        TryAssignNewFlagPosition();
    }

    public void SetFlagPosition(Vector3 flagPosition)
    {
        _flag.transform.position = flagPosition;
    }

    public void SetActiveFlag(bool value)
    {
        _flag.gameObject.SetActive(value);
    }

    public void SetCanInstall(bool value)
    {
        CanInstall = value;
    }

    private void TryAssignNewFlagPosition()
    {
        if (CanInstall == true)
        {
            Ray ray = _rayDrawer.GetRay();

            if (_raycaster.TryIntersectCollider(ray, _terrainLayerMask))
            {
                Vector3 hitPoint = _raycaster.Hit.point;
                SetFlagPosition(hitPoint);
            }
        }
    }
}
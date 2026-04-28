using UnityEngine;

public class Thrower : MonoBehaviour
{
    [SerializeField] private float _force;

    public void Throw(Crystal crystal, Vector3 direction)
    {
        crystal.DisableKinematic();
        crystal.transform.SetParent(null);
        TryAddForce(crystal);
        crystal.ActivateTimer();
    }

    public void TryAddForce(Crystal crystal)
    {
        if (crystal.TryGetComponent(out Rigidbody rigidbody))
        {
            rigidbody.AddForce(transform.forward * _force, ForceMode.Impulse);
        }
    }
}